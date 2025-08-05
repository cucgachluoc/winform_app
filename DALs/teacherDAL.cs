using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
namespace DALs
{
    public class teacherDAL
    {
        private string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";

        public List<int> GetAllTeacherIds()
        {
            List<int> teacherIds = new List<int>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TeacherId FROM Teachers";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    teacherIds.Add((int)reader["TeacherId"]);
                }
            }
            return teacherIds;
        }
    }
}
