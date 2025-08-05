using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class questionDTO
    {
        public int QuestionID { get; set; }
        public int ExamID {  get; set; }
        public string QuestionText { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }


        public questionDTO() { }
        public questionDTO(int questionId, string questionText, string optionA, string optionB, string optionC, string optionD, string correctOption)
        {
            this.QuestionID = questionId;
            this.QuestionText = questionText;
            this.OptionA = optionA;
            this.OptionB = optionB;
            this.OptionC = optionC;
            this.OptionD = optionD;
            this.CorrectOption = correctOption;
        }

    }
}
