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
using DALs;
namespace WindowsFormsApp3
{
    public partial class chonbaithi : Form
    {
        private studentBUL studentBUL = new studentBUL();
        private int UserID;
        private List<examBUL> exams = new List<examBUL>();
        public chonbaithi(int UserID)
        {
            InitializeComponent();
            this.UserID = UserID;
            
            LoadStudentByUserId();
            LoadExams();
            InitializeDataGridView();
        }
        private void LoadStudentByUserId()
        {
            var student = studentBUL.GetStudentByUserId(UserID);
            label3.Text = student.FullName;
            
        }
        private void LoadExams()
        {
            var student = studentBUL.GetStudentByUserId(UserID);
            var exams = studentBUL.GetExamsForStudent(student.ClassID);
            comboBox1.DataSource = exams;
            comboBox1.DisplayMember = "ExamName";
            comboBox1.ValueMember = "ExamID";

        }

        private void chonbaithi_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void InitializeDataGridView()
        {
            var student = studentBUL.GetStudentByUserId(UserID);
            var exams = studentBUL.GetExamsForStudent(student.ClassID);
           
            
            dataGridView1.DataSource = exams;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                if (int.TryParse(comboBox1.SelectedValue.ToString(), out int selectedExamID))
                {
                    
                    lambai detailForm = new lambai(selectedExamID);
                    detailForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Đăng nhập thành công");
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }
    }
}
