using System;
using System.Data;
using System.Data.SqlClient; // Nếu dòng này bị gạch đỏ, báo lại tôi nhé!
using System.Windows.Forms;

namespace GymManagementSystem.Core
{
    public class DatabaseHelper
    {
        // Chuỗi kết nối (Dựa vào thông tin máy chủ localhost\SQLEXPRESS của bạn)
        private static string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=GymManagement;Integrated Security=True";

        // Hàm tạo và trả về một kết nối đến SQL Server
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Hàm dùng chung để chạy các lệnh Thêm, Sửa, Xóa (INSERT, UPDATE, DELETE)
        public static bool ExecuteNonQuery(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    return true; // Thành công
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thực thi dữ liệu: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false; // Thất bại
                }
            }
        }

        // Hàm dùng chung để lấy dữ liệu lên (SELECT) và trả về DataTable (để nhét vào DataGridView)
        public static DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lấy dữ liệu: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }
    }
}