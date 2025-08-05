using DALs;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BULs
{
    public class studentBUL
    {
        private studentDAL studentDAL = new studentDAL();

        public studentDTO GetStudentByUserId(int UserID)
        {
            return studentDAL.GetStudentByUserId(UserID);
        }

        public List<examDTO> GetExamsForStudent(int classId)
        {
            return studentDAL.GetExamsByClassId(classId);
        }

    }
}
