using DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BULs;
using DALs;
namespace WindowsFormsApp3
{
    public partial class lambai : Form
    {
        private int selectedExamID;
        //private Timer examTimer;
       // private int timeLeft;
        private questionBUL questionBUL = new questionBUL();
        private List<questionDTO> questions;
        private int currentQuestionIndex = 0;
        private List<string> studentAnswers = new List<string>();

        public lambai(int selectedExamID)
        {
            InitializeComponent();
            this.selectedExamID = selectedExamID;
            radioButtonA.Checked = false;
            radioButtonB.Checked = false;
            radioButtonC.Checked = false;
            radioButtonD.Checked = false;
            LoadQuestions(selectedExamID);
            DisplayQuestion();
        }
        private void LoadQuestions(int selsectedExamID)
        {
            questions = questionBUL.GetQuestionsByExamId(selectedExamID);
        }
        private void DisplayQuestion()
        {
            radioButtonA.Checked = false;
            radioButtonB.Checked = false;
            radioButtonC.Checked = false;
            radioButtonD.Checked = false;
            if (currentQuestionIndex < questions.Count)
             {
            var question = questions[currentQuestionIndex];
                radioButtonA.Checked = false;
                radioButtonB.Checked = false;
                radioButtonC.Checked = false;
                radioButtonD.Checked = false;
                lblQuestionText.Text = question.QuestionText;
            radioButtonA.Text = question.OptionA;
            radioButtonB.Text = question.OptionB;
            radioButtonC.Text = question.OptionC;
            radioButtonD.Text = question.OptionD;


            }
            else
            {
                CalculateScore();
            }




        }

        private void button1_Click(object sender, EventArgs e)
        {
            var selectedOption = GetSelectedOption();
            studentAnswers.Add(selectedOption);
            currentQuestionIndex++;
            DisplayQuestion();

        }
        private string GetSelectedOption()
        {
            if (radioButtonA.Checked) return "a";
            if (radioButtonB.Checked) return "b";
            if (radioButtonC.Checked) return "c";
            if (radioButtonD.Checked) return "d";
            return string.Empty;
        }
        private void CalculateScore()
        {
            int score = 0;
            for (int i = 0; i < questions.Count; i++)
            {
                if (studentAnswers[i] == questions[i].CorrectOption)
                {
                    score++;
                }
            }
            MessageBox.Show($"Bạn đã hoàn thành bài thi. Điểm của bạn là: {score}/{questions.Count}");
            this.Close();
        }

        private void lambai_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
