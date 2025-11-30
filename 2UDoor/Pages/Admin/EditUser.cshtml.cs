using _2UDoor.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _2UDoor.Pages.Admin
{
    public class EditUserModel : PageModel
    {
        private readonly AppDbContext _dal;
        public EditUserModel(AppDbContext dal) { _dal = dal; }

        [BindProperty]
        public string Customer_ID { get; set; } // Khóa chính (Không cho sửa)

        [BindProperty]
        public string Customer_Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Phone_Number { get; set; }

        [BindProperty]
        public string CCCD { get; set; }

        [BindProperty]
        public decimal Balance { get; set; } // Admin có quyền chỉnh số dư

        public string Message { get; set; }
        public string ErrorMsg { get; set; }

        // 1. LOAD DỮ LIỆU CŨ LÊN FORM
        public IActionResult OnGet(string id)
        {
            // Bảo mật: Chỉ Admin mới được vào
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToPage("/Login");

            if (string.IsNullOrEmpty(id)) return RedirectToPage("./UserManagement");

            // Lấy thông tin user từ DB
            string sql = "SELECT * FROM Customer WHERE Customer_ID = @ID";
            DataTable dt = _dal.ExecuteQuery(sql, new SqlParameter[] { new SqlParameter("@ID", id) });

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                Customer_ID = row["Customer_ID"].ToString();
                Customer_Name = row["Customer_Name"].ToString();
                Email = row["Email"].ToString();
                Phone_Number = row["Phone_Number"].ToString();
                CCCD = row["CCCD"].ToString();
                Balance = Convert.ToDecimal(row["Balance"]);
            }
            else
            {
                return RedirectToPage("./UserManagement");
            }

            return Page();
        }

        // 2. CẬP NHẬT DỮ LIỆU (UPDATE)
        public IActionResult OnPost()
        {
            try
            {
                string sql = @"UPDATE Customer 
                               SET Customer_Name = @Name, 
                                   Email = @Email, 
                                   Phone_Number = @Phone, 
                                   CCCD = @CCCD, 
                                   Balance = @Balance
                               WHERE Customer_ID = @ID";

                SqlParameter[] parameters = {
                    new SqlParameter("@Name", Customer_Name),
                    new SqlParameter("@Email", Email),
                    new SqlParameter("@Phone", Phone_Number),
                    new SqlParameter("@CCCD", CCCD),
                    new SqlParameter("@Balance", Balance),
                    new SqlParameter("@ID", Customer_ID)
                };

                _dal.ExecuteNonQuery(sql, parameters);

                // Update thành công -> Quay về trang danh sách
                return RedirectToPage("./UserManagement");
            }
            catch (SqlException ex)
            {
                // Bắt lỗi trùng Email/CCCD/SĐT
                if (ex.Number == 2627 || ex.Number == 2601)
                    ErrorMsg = "Email, SĐT hoặc CCCD này đã tồn tại ở tài khoản khác!";
                else
                    ErrorMsg = "Lỗi SQL: " + ex.Message;

                return Page(); // Ở lại trang để sửa lỗi
            }
        }
    }
}