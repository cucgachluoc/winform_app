using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;

namespace DALs
{
    public class resultDAL
    {
        private string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";
        public void SaveResult(resultDTO result)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Results (StudentID, Score, ExamID) VALUES (@StudentID, @Score, @ExamID)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StudentID", result.StudentID);
                cmd.Parameters.AddWithValue("@Score", result.Score);
                cmd.Parameters.AddWithValue("@ExamDate", result.ExamID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
