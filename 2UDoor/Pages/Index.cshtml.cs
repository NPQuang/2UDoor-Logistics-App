using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace _2UDoor.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            // 1. Kiểm tra: Nếu chưa đăng nhập -> Về Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserID")))
            {
                return RedirectToPage("/Login");
            }

            // 2. Nếu là Admin -> Về trang Admin
            if (HttpContext.Session.GetString("Role") == "Admin")
            {
                return RedirectToPage("/Admin/UserManagement");
            }

            // 3. Nếu là Khách -> Chuyển sang trang Đặt Món
            return RedirectToPage("/Order/Index");
        }
    }
}