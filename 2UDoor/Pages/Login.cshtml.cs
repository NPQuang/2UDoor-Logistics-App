using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace _2UDoor.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _dal;
        public LoginModel(AppDbContext dal) { _dal = dal; }

        [BindProperty] public string Email { get; set; }
        [BindProperty] public string Password { get; set; }
        public string ErrorMsg { get; set; }

        public void OnGet()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserID")))
            {
                RedirectLoggedInUser();
            }
        }

        public IActionResult OnGetLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login");
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMsg = "Vui lòng nhập đầy đủ thông tin!";
                return Page();
            }

            try
            {
                // 1. Kiểm tra Khách hàng
                string sqlCus = "SELECT dbo.fn_CheckLoginCustomer(@Email, @Password)";
                SqlParameter[] paramCus = { new SqlParameter("@Email", Email), new SqlParameter("@Password", Password) };
                var resCus = _dal.ExecuteScalar(sqlCus, paramCus);

                if (resCus != null && resCus != DBNull.Value)
                {
                    HttpContext.Session.SetString("UserID", resCus.ToString());
                    HttpContext.Session.SetString("Role", "Customer");
                    return RedirectToPage("/Order/Index"); // [QUAN TRỌNG] Khách vào thẳng trang đặt món
                }

                // 2. Kiểm tra Admin
                string sqlAdmin = "SELECT dbo.fn_CheckLoginAdmin(@Email, @Password)";
                SqlParameter[] paramAdmin = { new SqlParameter("@Email", Email), new SqlParameter("@Password", Password) };
                var resAdmin = _dal.ExecuteScalar(sqlAdmin, paramAdmin);

                if (resAdmin != null && resAdmin != DBNull.Value)
                {
                    HttpContext.Session.SetString("UserID", resAdmin.ToString());
                    HttpContext.Session.SetString("Role", "Admin");
                    return RedirectToPage("/Admin/UserManagement"); // Admin vào trang quản lý
                }

                ErrorMsg = "Email hoặc Mật khẩu không đúng!";
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMsg = "Lỗi hệ thống: " + ex.Message;
                return Page();
            }
        }

        private IActionResult RedirectLoggedInUser()
        {
            if (HttpContext.Session.GetString("Role") == "Admin")
                return RedirectToPage("/Admin/UserManagement");
            else
                return RedirectToPage("/Order/Index");
        }
    }
}