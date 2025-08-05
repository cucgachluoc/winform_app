using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BULs;
using DTOs;

namespace WindowsFormsApp3
{
    public partial class chinhsuacauhoi : Form
    {
        private examBUL examBLL = new examBUL();
        private questionBUL questionBLL = new questionBUL();
        private int? questionId;

        public chinhsuacauhoi(int? questionId = null)
        {
            InitializeComponent();
            this.questionId = questionId;
            LoadExamIds();
            if (questionId.HasValue)
            {
               
                LoadQuestionDetails(questionId.Value);
            }
            
        }
        private void LoadExamIds()
        {
            var examIds = examBLL.GetAllExamIds();
            comboBox1.DataSource = examIds;
        }
        private void LoadQuestionDetails(int questionId)
        {
            var question = questionBLL.GetAllQuestions().FirstOrDefault(q => q.QuestionID == questionId);
            if (question != null)
            {
                textBox2.Text = question.QuestionText;
                textBox3.Text = question.OptionA;
                textBox4.Text = question.OptionB;
                textBox5.Text = question.OptionC;
                textBox6.Text = question.OptionD;
                comboBox2.SelectedItem = question.CorrectOption;
                comboBox1.SelectedItem = question.ExamID;
            }
        }

        private void chinhsuacauhoi_Load(object sender, EventArgs e)
        {
            comboBox2.Items.AddRange(new string[] { "a", "b", "c", "d"});
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var question = new questionDTO
            {
                QuestionID = questionId ?? 0,
                ExamID = (int)comboBox1.SelectedItem,
                QuestionText = textBox2.Text,
                OptionA = textBox3.Text,
                OptionB = textBox4.Text,
                OptionC = textBox5.Text,
                OptionD = textBox6.Text,
                CorrectOption = comboBox2.SelectedItem.ToString()
            };

            if (questionId.HasValue)
            {
                questionBLL.UpdateQuestion(question);
            }
            else
            {
                questionBLL.AddQuestion(question);
            }

            this.Close();
        }
    }
 }
