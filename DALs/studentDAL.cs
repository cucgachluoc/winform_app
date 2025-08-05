using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using WindowsFormsApp3;
using DTOs;
using System.Windows.Forms;



namespace DALs
{
    public class studentDAL
    {
        private SqlConnection connection;
        public studentDAL()
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";
            connection = new SqlConnection(connectionString);
        }
        private string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True"
        ;

        public studentDTO GetStudentByUserId(int UserID)
        {
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                
                using (SqlCommand command = new SqlCommand("SELECT * FROM Students WHERE UserID = @UserID", connection))
                {
                    connection.Open();
            command.Parameters.AddWithValue("@UserID", UserID);
            using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())

                    {
                        return new studentDTO

                        {
                            StudentID = (int)reader["StudentID"],
                            FullName = (string)reader["FullName"],
                            ClassID = (int)reader["ClassId"]
                        };
                    }
                }
            }
            }
            connection.Close();
            return null; 
        }

        public List<examDTO> GetExamsByClassId(int ClassID)
        {

            List<examDTO> exams = new List<examDTO>();
            connection.Open();
            using (SqlCommand command = new SqlCommand("SELECT * FROM Exams WHERE Classid = @ClassID", connection))
            {
                command.Parameters.AddWithValue("@ClassID", ClassID);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        examDTO exam = new examDTO
                        {
                            ExamID = (int)reader["ExamID"],
                            ExamName = (string)reader["ExamName"],
                            ClassID = (int)reader["ClassId"],
                            TeacherID = (int)reader["TeacherID"]
                        };
                        exams.Add(exam);
                    }
                }
            }
            connection.Close();
            return exams;
        }

    }
}
