using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _2UDoor.Pages.Admin
{
    public class OrderManagementModel : PageModel
    {
        private readonly AppDbContext _dal;
        public OrderManagementModel(AppDbContext dal) { _dal = dal; }

        public DataTable AllOrders { get; set; }
        public string Message { get; set; }

        public IActionResult OnGet()
        {
            // Bảo mật: Chỉ Admin mới được vào
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToPage("/Login");

            // --- QUERY ĐƯỢC CẬP NHẬT (SỬ DỤNG LEFT JOIN) ---
            // Mục đích: Lấy tất cả đơn hàng kể cả khi thiếu thông tin Merchant hoặc Giá
            string sql = @"
                SELECT 
                    O.Order_ID, 
                    O.Created_Time, 
                    O.Status, 
                    C.Customer_Name, 
                    ISNULL(M.Merchant_Name, N'Chưa xác định') AS Merchant_Name, 
                    ISNULL(F.Final_Amount, 0) AS Final_Amount
                FROM [Order] O
                LEFT JOIN Customer C ON O.Customer_ID = C.Customer_ID
                LEFT JOIN Merchant M ON O.Merchant_ID = M.Merchant_ID
                LEFT JOIN Final_Fare_Amount F ON O.Order_ID = F.Order_ID
                ORDER BY O.Created_Time DESC"; // Đơn mới nhất lên đầu

            AllOrders = _dal.ExecuteQuery(sql);
            return Page();
        }

        // HÀM UPDATE TRẠNG THÁI (ADMIN QUYỀN LỰC)
        public IActionResult OnPostUpdateStatus(string orderId, string newStatus)
        {
            try
            {
                // Gọi Procedure Admin update (đã tạo ở bước trước)
                string sql = "EXEC sp_AdminUpdateOrderStatus @Oid, @Status";
                _dal.ExecuteNonQuery(sql, new SqlParameter[] {
                    new SqlParameter("@Oid", orderId),
                    new SqlParameter("@Status", newStatus)
                });

                Message = $"Cập nhật đơn {orderId} sang trạng thái {newStatus} thành công!";
            }
            catch (Exception ex)
            {
                Message = "Lỗi cập nhật: " + ex.Message;
            }

            return OnGet(); // Load lại trang để thấy thay đổi
        }
    }
}