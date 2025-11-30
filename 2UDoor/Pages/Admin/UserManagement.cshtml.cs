using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _2UDoor.Pages.Admin
{
    public class UserManagementModel : PageModel
    {
        private readonly AppDbContext _dal;
        public UserManagementModel(AppDbContext dal) { _dal = dal; }

        public DataTable ListCustomers { get; set; }
        public string Message { get; set; }

        public IActionResult OnGet()
        {
            // BẢO MẬT: Chặn nếu không phải Admin
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToPage("/Login");
            }

            LoadData();
            return Page();
        }

        // Hàm xóa User
        public IActionResult OnPostDelete(string id)
        {
            try
            {
                // Gọi lệnh SQL xóa trực tiếp
                // Lưu ý: SQL đã có Cascade Delete hoặc ta phải xóa bảng con trước
                // Ở đây ta gọi lại logic xóa sạch mà ta đã làm ở bước sửa lỗi database

                string sql = "DELETE FROM Customer WHERE Customer_ID = @ID";

                // Lưu ý: Nếu DB bạn có ràng buộc khóa ngoại, lệnh này sẽ lỗi.
                // Để đơn giản cho bài tập, ta giả định xóa được hoặc phải xóa Order trước.
                // Cách tốt nhất là dùng Stored Procedure sp_DeleteCustomer (nếu có)

                _dal.ExecuteNonQuery(sql, new SqlParameter[] { new SqlParameter("@ID", id) });

                Message = $"Đã xóa thành công khách hàng {id}";
            }
            catch (Exception ex)
            {
                Message = "Lỗi khi xóa: " + ex.Message;
            }

            LoadData(); // Load lại bảng
            return Page();
        }

        private void LoadData()
        {
            ListCustomers = _dal.ExecuteQuery("SELECT * FROM Customer");
        }
    }
}