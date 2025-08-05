using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
namespace DALs
{
    public class classDAL
    {
        private string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";

        public List<int> GetAllClassIds()
        {
            List<int> classIds = new List<int>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ClassID FROM Class";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    classIds.Add((int)reader["ClassId"]);
                }
            }
            return classIds;
        }
    }
}
