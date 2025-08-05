using DTOs;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALs
{
    public class questionDAL
    { 
        private string connectionString = "Data Source=zenbookoled;Initial Catalog=thitracnghiemtest2;Integrated Security=True";
        

        public List<questionDTO> GetQuestionsByExamId(int examId)
        {
            List<questionDTO> questions = new List<questionDTO>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Questions WHERE examid = @examid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@examid", examId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    questionDTO question = new questionDTO
                    {
                        QuestionID = (int)reader["questionid"],
                        ExamID = (int)reader["examid"],
                        QuestionText = (string)reader["questiontext"],
                        OptionA = (string)reader["optiona"],
                        OptionB = (string)reader["optionb"],
                        OptionC = (string)reader["optionc"],
                        OptionD = (string)reader["optiond"],
                        CorrectOption = (string)reader["correctoption"]
                    };
                    questions.Add(question);
                }
            }
            return questions;
        }

        public List<questionDTO> GetAllQuestions()
        {
            List<questionDTO> questions = new List<questionDTO>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Questions";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    questionDTO question = new questionDTO
                    {
                        QuestionID = (int)reader["QuestionId"],
                        ExamID = (int)reader["ExamId"],
                        QuestionText = reader["QuestionText"].ToString(),
                        OptionA = reader["OptionA"].ToString(),
                        OptionB = reader["OptionB"].ToString(),
                        OptionC = reader["OptionC"].ToString(),
                        OptionD = reader["OptionD"].ToString(),
                        CorrectOption = reader["CorrectOption"].ToString()
                    };
                    questions.Add(question);
                }
            }
            return questions;
        }
            public void AddQuestion(questionDTO question)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Questions (ExamId, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption,QuestionID) VALUES (@ExamId, @QuestionText, @OptionA, @OptionB, @OptionC, @OptionD, @CorrectOption,@QuestionID)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ExamId", question.ExamID);
                    cmd.Parameters.AddWithValue("@QuestionText", question.QuestionText);
                    cmd.Parameters.AddWithValue("@OptionA", question.OptionA);
                    cmd.Parameters.AddWithValue("@OptionB", question.OptionB);
                    cmd.Parameters.AddWithValue("@OptionC", question.OptionC);
                    cmd.Parameters.AddWithValue("@OptionD", question.OptionD);
                    cmd.Parameters.AddWithValue("@CorrectOption", question.CorrectOption);
                cmd.Parameters.AddWithValue("@QuestionId", question.QuestionID);
                conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        public void UpdateQuestion(questionDTO question)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Questions SET ExamId = @ExamId, QuestionText = @QuestionText, OptionA = @OptionA, OptionB = @OptionB, OptionC = @OptionC, OptionD = @OptionD, CorrectOption = @CorrectOption WHERE QuestionId = @QuestionId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ExamId", question.ExamID);
                cmd.Parameters.AddWithValue("@QuestionText", question.QuestionText);
                cmd.Parameters.AddWithValue("@OptionA", question.OptionA);
                cmd.Parameters.AddWithValue("@OptionB", question.OptionB);
                cmd.Parameters.AddWithValue("@OptionC", question.OptionC);
                cmd.Parameters.AddWithValue("@OptionD", question.OptionD);
                cmd.Parameters.AddWithValue("@CorrectOption", question.CorrectOption);
                cmd.Parameters.AddWithValue("@QuestionId", question.QuestionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteQuestion(int questionId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Questions WHERE QuestionId = @QuestionId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@QuestionId", questionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

}




