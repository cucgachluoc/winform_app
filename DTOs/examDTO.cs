using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class examDTO
    {
        public int ExamID { get; set; }
        public string ExamName { get; set; }
        public string Subject { get; set; }
        public int TeacherID {  get; set; }
        public int ClassID {  get; set; }
    }
}
