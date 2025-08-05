using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DALs;
using BULs;
using DTOs;
namespace WindowsFormsApp3
{
    public partial class dangnhap : Form
    {
        public dangnhap()
        {
            InitializeComponent();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            userBUL userBUL = new userBUL();
            userDTO user = userBUL.Login(textBox1.Text, textBox2.Text);

            if (user != null)
            {
                if (user.Role == 1)
                {
                     
                    radethi teacherForm = new radethi();
                    teacherForm.Show();
                    this.Hide();
                }
                else if (user.Role == 0)
                {
                    
                    chonbaithi chonbaithi = new chonbaithi(user.UserID);
                    chonbaithi.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Mat khau hoac tai khoan khong dung");
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
        }

        private void dangnhap_Load(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
        }
    }
}
