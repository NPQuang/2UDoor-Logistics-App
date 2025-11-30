using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace _2UDoor.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _dal;

        public RegisterModel(AppDbContext dal)
        {
            _dal = dal;
        }

        [BindProperty]
        public string FullName { get; set; }
        [BindProperty]
        public string Email { get; set; }
        [BindProperty]
        public string Phone { get; set; }

        [BindProperty]
        public string CCCD { get; set; } // Mới thêm

        [BindProperty]
        public string Password { get; set; } // Mới thêm

        public string Message { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            try
            {
                // Cập nhật câu lệnh INSERT
                string sql = @"INSERT INTO Customer (Customer_Name, Email, Phone_Number, Balance, CCCD, Password) 
                               VALUES (@Name, @Email, @Phone, 0, @CCCD, @Pass)";

                SqlParameter[] parameters = {
                    new SqlParameter("@Name", FullName),
                    new SqlParameter("@Email", Email),
                    new SqlParameter("@Phone", Phone),
                    new SqlParameter("@CCCD", CCCD),       // Tham số mới
                    new SqlParameter("@Pass", Password)    // Tham số mới
                };

                int rowsAffected = _dal.ExecuteNonQuery(sql, parameters);

                if (rowsAffected > 0)
                {
                    return RedirectToPage("/Login");
                }
                else
                {
                    Message = "Không thể tạo tài khoản. Vui lòng thử lại.";
                    return Page();
                }
            }
            catch (SqlException ex)
            {
                // Mã lỗi 2627 là vi phạm ràng buộc Unique (Trùng Email hoặc CCCD)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    Message = "Email, SĐT hoặc số CCCD này đã tồn tại trong hệ thống!";
                }
                else
                {
                    Message = "Lỗi SQL: " + ex.Message;
                }
                return Page();
            }
        }
    }
}