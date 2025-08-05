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
    public partial class radethi : Form
    {
        public radethi()
        {
            InitializeComponent();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void baiThiToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void bàiTậpToolStripMenuItem_Click(object sender, EventArgs e)
        {

           

        }

        private void danhSáchKỳToolStripMenuItem_Click(object sender, EventArgs e)
        {
            danhsachkythi form2 = new danhsachkythi();
            form2.ShowDialog();
        }

        private void chỉnhSửaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            chinhsuakythi form1 = new chinhsuakythi();
            form1.ShowDialog();
        }

        private void danhSáchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            danhsachcauhoi form3 = new danhsachcauhoi();
            form3.ShowDialog();
        }

        private void chỉnhSửaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            chinhsuacauhoi form4 = new chinhsuacauhoi();
            form4.ShowDialog();
        }
    }
}
