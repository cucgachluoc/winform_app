using DALs;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BULs
{
    public class questionBUL
    {
        private questionDAL questionDAL = new questionDAL();

        public List<questionDTO> GetQuestionsByExamId(int examId)
        {
            return questionDAL.GetQuestionsByExamId(examId);
        }
        public List<questionDTO> GetAllQuestions()
        {
            return questionDAL.GetAllQuestions();
        }

        public void AddQuestion(questionDTO question)
        {
            if (questionDAL.GetAllQuestions().Any(q => q.QuestionID == question.QuestionID))
            {
                throw new Exception("Question ID already exists.");
            }
            questionDAL.AddQuestion(question);
        }

        public void UpdateQuestion(questionDTO question)
        {
            questionDAL.UpdateQuestion(question);
        }

        public void DeleteQuestion(int questionId)
        {
            questionDAL.DeleteQuestion(questionId);
        }
    }
}

