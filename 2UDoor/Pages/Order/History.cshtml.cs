using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _2UDoor.Pages.Order
{
    public class HistoryModel : PageModel
    {
        private readonly AppDbContext _dal;
        public HistoryModel(AppDbContext dal) { _dal = dal; }

        public DataTable MyOrders { get; set; }
        public string Message { get; set; }

        public IActionResult OnGet()
        {
            string userId = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userId)) return RedirectToPage("/Login");

            // --- QUERY TRỰC TIẾP (FIX LỖI KHÔNG HIỆN ĐƠN) ---
            // Lấy tất cả đơn hàng của khách, sắp xếp mới nhất lên đầu
            string sql = @"
                SELECT 
                    O.Order_ID,
                    O.Created_Time,
                    M.Merchant_Name,
                    ISNULL(F.Final_Amount, 0) AS Total_Amount,
                    O.Status
                FROM [Order] O
                LEFT JOIN Merchant M ON O.Merchant_ID = M.Merchant_ID
                LEFT JOIN Final_Fare_Amount F ON O.Order_ID = F.Order_ID
                WHERE O.Customer_ID = @ID
                ORDER BY O.Created_Time DESC";

            MyOrders = _dal.ExecuteQuery(sql, new SqlParameter[] { new SqlParameter("@ID", userId) });

            return Page();
        }

        public IActionResult OnPostConfirm(string orderId)
        {
            string userId = HttpContext.Session.GetString("UserID");
            try
            {
                // Gọi Procedure xác nhận đơn hàng
                string sql = "EXEC sp_CustomerConfirmOrder @Oid, @Cid";
                _dal.ExecuteNonQuery(sql, new SqlParameter[] {
                    new SqlParameter("@Oid", orderId),
                    new SqlParameter("@Cid", userId)
                });
                Message = "Đã xác nhận nhận hàng thành công!";
            }
            catch (Exception ex)
            {
                Message = "Lỗi: " + ex.Message;
            }
            return OnGet(); // Load lại trang
        }
    }
}