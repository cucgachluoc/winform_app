using BULs;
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
    public partial class danhsachcauhoi : Form
    {
        private questionBUL questionBLL = new questionBUL();

        public danhsachcauhoi()
        {
            InitializeComponent();
            LoadQuestions();
        }
        private void LoadQuestions()
        {
            var questions = questionBLL.GetAllQuestions();
            dataGridView1.DataSource = questions;
        }

        private void danhsachcauhoi_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            chinhsuacauhoi formAddEdit = new chinhsuacauhoi();
            formAddEdit.ShowDialog();
            LoadQuestions();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int questionId = (int)dataGridView1.SelectedRows[0].Cells["QuestionId"].Value;
                chinhsuacauhoi formAddEdit = new chinhsuacauhoi(questionId);
                formAddEdit.ShowDialog();
                LoadQuestions();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int questionId = (int)dataGridView1.SelectedRows[0].Cells["QuestionId"].Value;
                questionBLL.DeleteQuestion(questionId);
                LoadQuestions();
            }

        }
    }
}
