using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DTOs;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DALs
{
    public class userDAL
    {
        private string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";
        public userDTO GetUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new userDTO
                    {
                        UserID = (int)reader["UserID"],
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Role = (int)reader["Role"]
                    };
                }
                return null;
            }
        }
    }
}
