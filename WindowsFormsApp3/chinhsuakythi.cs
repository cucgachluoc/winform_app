using BULs;
using DALs;
using DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class chinhsuakythi : Form
    {
        private examBUL examBLL = new examBUL();
        private int? examId;
        private teacherBUL teacherBLL = new teacherBUL();
        private classBUL classBLL = new classBUL();
        public chinhsuakythi(int? examId = null)
        {
            InitializeComponent();
            this.examId = examId;
            if (examId.HasValue)
            {
                LoadExamDetails(examId.Value);
            }
        }
        private void LoadTeacherIds()
        {
            var teacherIds = teacherBLL.GetAllTeacherIds();
            comboBox1.DataSource = teacherIds;
            comboBox1.ValueMember = "TeacherId"; 
            comboBox1.DisplayMember = "TeacherName"; 
        }

        private void LoadClassIds()
        {
            var classIds = classBLL.GetAllClassIds();
            comboBox2.DataSource = classIds;
            comboBox2.ValueMember = "ClassId";
            comboBox2.DisplayMember = "ClassName"; 
        }
        private void LoadExamDetails(int examId)
        {
            LoadTeacherIds(); // Gọi phương thức để load dữ liệu vào comboBox1
            LoadClassIds(); // Gọi phương thức để load dữ liệu vào comboBox2

            var examBLL = new examBUL();
            examDTO exam = examBLL.GetAllExams().FirstOrDefault(e => e.ExamID == examId);
            if (exam != null)
            {
                textBox1.Text = exam.ExamID.ToString();
               
               textBox2.Text = exam.ExamName;
                textBox3.Text = exam.Subject;
                comboBox1.SelectedValue = exam.TeacherID;
                comboBox2.SelectedValue = exam.TeacherID;
            }
            
        }

        private void chinhsuakythi_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int newExamId = int.Parse(textBox1.Text);
            if (examBLL.GetAllExams().Any(v => v.ExamID== newExamId && !examId.HasValue))
            {
                MessageBox.Show("Mã kỳ thi đã tồn tại. Vui lòng nhập mã khác.");
                return;
            }

            examDTO exam = new examDTO
            {
                ExamID = newExamId,
                ExamName = textBox2.Text,
                Subject = textBox3.Text,
                TeacherID = (int)comboBox1.SelectedValue,
                ClassID = (int)comboBox2.SelectedValue,
            };

            if (examId.HasValue)
            {
                examBLL.UpdateExam(exam);
            }
            else
            {
                examBLL.AddExam(exam);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
