using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALs;

using System.Windows.Forms;
namespace BULs
{
    public class examBUL
    {
        private examsDAL examDAL = new examsDAL();
        public List<examDTO> GetExamsForStudent(int ClassID)
        {
            return examDAL.GetExamsByClassId(ClassID);
        }
        public List<examDTO> GetAllExams()
        {
            return examDAL.GetAllExams();
        }

        public void AddExam(examDTO exam)
        {
            examDAL.AddExam(exam);
        }

        public void UpdateExam(examDTO exam)
        {
            examDAL.UpdateExam(exam);
        }

        public void DeleteExam(int examId)
        {
            examDAL.DeleteExam(examId);
        }
        public List<int> GetAllExamIds()
        {
            return examDAL.GetAllExamIds();
        }
    }
}
