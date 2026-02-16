using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectiIdeaLogger
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

      

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtIdeaID.Text == "" || txtIdeaTitle.Text == "");
            {
                MessageBox.Show("กรุณากรอก IdeaID และ IdeaTitle.");
                return;
            }
            string msg = "IdeaID: " + txtIdeaID.Text +
                         "\nIdeaTitle: " + txtIdeaTitle.Text +
                         "\nCategory: " + cmbCategory.Text +
                         "\nStatus: " + cmbStatus.Text;
            MessegeBox.Show(msg, "สรุปข้อมูลไอเดีย");       
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtIdeaID.Clear();
            txtIdeaTitle.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
