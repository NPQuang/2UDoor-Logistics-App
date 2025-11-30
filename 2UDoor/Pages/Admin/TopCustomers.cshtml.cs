using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _2UDoor.Pages.Admin
{
    public class TopCustomersModel : PageModel
    {
        private readonly AppDbContext _dal;
        public TopCustomersModel(AppDbContext dal) { _dal = dal; }

        // Bộ lọc báo cáo
        [BindProperty(SupportsGet = true)] public int Month { get; set; } = DateTime.Now.Month;
        [BindProperty(SupportsGet = true)] public int Year { get; set; } = DateTime.Now.Year;
        [BindProperty(SupportsGet = true)] public decimal MinSpend { get; set; } = 50000;

        public DataTable ReportData { get; set; }

        public IActionResult OnGet()
        {
            // BẢO MẬT: Chỉ Admin mới được xem
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToPage("/Login");

            // Gọi Function Report: fn_GetTopCustomers_BySpending
            string sql = "SELECT * FROM dbo.fn_GetTopCustomers_BySpending(@M, @Y, @Min)";

            SqlParameter[] parameters = {
                new SqlParameter("@M", Month),
                new SqlParameter("@Y", Year),
                new SqlParameter("@Min", MinSpend)
            };

            ReportData = _dal.ExecuteQuery(sql, parameters);

            return Page();
        }
    }
}