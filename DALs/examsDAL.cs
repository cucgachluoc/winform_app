using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;

namespace DALs
{
    public class examsDAL
    {
        private SqlConnection connection;
        public examsDAL()
        {
            string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";
            connection = new SqlConnection(connectionString);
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
        private string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";

        public List<examDTO> GetAllExams()
        {
            List<examDTO> exams = new List<examDTO>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Exams";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    exams.Add(new examDTO
                    {
                        ExamID = (int)reader["examid"],
                        ExamName = reader["examname"].ToString(),
                        Subject = reader["subject"].ToString(),
                        TeacherID = (int)reader["teacherid"],
                        ClassID = (int)reader["classid"]
                    });
                }
            }
            return exams;
        }
        public void AddExam(examDTO exam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Exams (examid,examname, subject, teacherid, classid) VALUES (@ExamID,@ExamName, @Subject, @TeacherId, @ClassId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ExamID", exam.ExamID);
                cmd.Parameters.AddWithValue("@ExamName", exam.ExamName);
                cmd.Parameters.AddWithValue("@Subject", exam.Subject);
                cmd.Parameters.AddWithValue("@TeacherId", exam.TeacherID);
                cmd.Parameters.AddWithValue("@ClassId", exam.ClassID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateExam(examDTO exam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Exams SET examname = @ExamName, subject = @Subject, teacherid = @TeacherId, classid = @ClassId WHERE examid = @ExamId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ExamName", exam.ExamName);
                cmd.Parameters.AddWithValue("@Subject", exam.Subject);
                cmd.Parameters.AddWithValue("@TeacherId", exam.TeacherID);
                cmd.Parameters.AddWithValue("@ClassId", exam.ClassID);
                cmd.Parameters.AddWithValue("@ExamId", exam.ExamID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteExam(int examId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Exams WHERE examid = @ExamId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ExamId", examId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<int> GetAllExamIds()
        {
            List<int> examIds = new List<int>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ExamId FROM Exams";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    examIds.Add((int)reader["ExamId"]);
                }
            }
            return examIds;
        }
    }
}
