using System.Data;
using Microsoft.Data.SqlClient;

namespace _2UDoor.DAL  // <--- Namespace đúng theo tên Project của bạn
{
    public class AppDbContext
    {
        private readonly string _connStr;

        public AppDbContext(IConfiguration configuration)
        {
            // Lấy chuỗi kết nối từ appsettings.json
            _connStr = configuration.GetConnectionString("DevConnection");
        }

        // 1. Hàm SELECT (Lấy dữ liệu dạng bảng)
        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 2. Hàm INSERT/UPDATE/DELETE/PROCEDURE (Thực thi lệnh)
        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null, bool isProc = false)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (isProc) cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // 3. Hàm SCALAR (Lấy 1 giá trị đơn, dùng cho Login/Tổng tiền)
        public object ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}