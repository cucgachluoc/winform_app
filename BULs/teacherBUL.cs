using DALs;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BULs
{
    public class teacherBUL
    {
        private teacherDAL teacherDAL = new teacherDAL();
        public List<int> GetAllTeacherIds()
        {
            return teacherDAL.GetAllTeacherIds();
        }
    }
}
