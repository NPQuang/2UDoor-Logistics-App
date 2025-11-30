using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace _2UDoor.Pages.Order
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _dal;
        public IndexModel(AppDbContext dal) { _dal = dal; }

        // Dữ liệu hiển thị
        public DataTable Merchants { get; set; }
        public DataRow BillResult { get; set; }
        public string ErrorMsg { get; set; }
        public decimal CurrentBalance { get; set; }

        // Input Form
        [BindProperty] public int DeliveryID { get; set; } = 1;
        [BindProperty] public string CouponCode { get; set; }
        [BindProperty] public string JsonCart { get; set; }

        public IActionResult OnGet()
        {
            string userId = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userId)) return RedirectToPage("/Login");

            // 1. Tải danh sách nhà hàng
            Merchants = _dal.ExecuteQuery("SELECT * FROM Merchant WHERE Operating_Status = 'Active'");

            // 2. Lấy số dư ví hiện tại
            try
            {
                string sqlBalance = "SELECT Balance FROM Customer WHERE Customer_ID = @ID";
                object balanceObj = _dal.ExecuteScalar(sqlBalance, new SqlParameter[] { new SqlParameter("@ID", userId) });

                if (balanceObj != null && balanceObj != DBNull.Value)
                {
                    CurrentBalance = Convert.ToDecimal(balanceObj);
                }
            }
            catch
            {
                CurrentBalance = 0;
            }

            return Page();
        }

        // --- API: Lấy Menu của quán ---
        public JsonResult OnGetMenu(string merchantId)
        {
            string sql = "SELECT * FROM dbo.fn_GetMerchantMenu(@Mid)";
            DataTable dt = _dal.ExecuteQuery(sql, new SqlParameter[] { new SqlParameter("@Mid", merchantId) });

            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns) dict[col.ColumnName] = row[col];
                list.Add(dict);
            }
            return new JsonResult(list);
        }

        // --- API: Tính tiền (Preview) ---
        public JsonResult OnPostPreview(int deliveryId, string couponCode, string jsonCart)
        {
            try
            {
                if (string.IsNullOrEmpty(jsonCart) || jsonCart == "[]")
                    return new JsonResult(new { success = false, message = "Giỏ hàng trống! Vui lòng chọn món." });

                string sql = "SELECT * FROM dbo.fn_PreviewOrderBill(@Did, @Code, @Json)";
                SqlParameter[] parameters = {
                    new SqlParameter("@Did", deliveryId),
                    new SqlParameter("@Code", (object)couponCode ?? DBNull.Value),
                    new SqlParameter("@Json", jsonCart)
                };

                DataTable dt = _dal.ExecuteQuery(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    return new JsonResult(new
                    {
                        success = true,
                        subTotal = r["SubTotal_Amount"],
                        shippingFee = r["Shipping_Fee"],
                        discount = r["Discount_Amount"],
                        finalTotal = r["Final_Total"]
                    });
                }
                return new JsonResult(new { success = false, message = "Lỗi tính toán từ Database" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // --- API: Đặt hàng thật (Transaction) ---
        public JsonResult OnPostPlaceOrder(int deliveryId, string couponCode, string jsonCart, decimal itemTotal, string merchantId)
        {
            try
            {
                string userId = HttpContext.Session.GetString("UserID");
                if (string.IsNullOrEmpty(userId)) return new JsonResult(new { success = false, message = "Bạn chưa đăng nhập!" });

                if (string.IsNullOrEmpty(merchantId))
                    return new JsonResult(new { success = false, message = "Lỗi: Chưa xác định được cửa hàng!" });

                string sql = "EXEC sp_CreateOrder_Transaction @CusID, NULL, @MerchID, @Did, @Total, @Code";

                SqlParameter[] parameters = {
                    new SqlParameter("@CusID", userId),
                    new SqlParameter("@MerchID", merchantId),
                    new SqlParameter("@Did", deliveryId),
                    new SqlParameter("@Total", itemTotal),
                    new SqlParameter("@Code", (object)couponCode ?? DBNull.Value)
                };

                DataTable dt = _dal.ExecuteQuery(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    string status = dt.Rows[0]["Status"].ToString();
                    if (status == "Success")
                    {
                        return new JsonResult(new { success = true, orderId = dt.Rows[0]["OrderID"] });
                    }
                    else
                    {
                        return new JsonResult(new { success = false, message = dt.Rows[0]["Message"] });
                    }
                }
                else
                {
                    return new JsonResult(new { success = false, message = "Lỗi không xác định từ Database." });
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "Lỗi Server: " + ex.Message });
            }
        }
    }
}