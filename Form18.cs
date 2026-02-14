using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form18 : Form
    {
        public Form18()
        {
            InitializeComponent();
        }

      
        private void Form18_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
           //button3.Enabled = false;
           //button9.Enabled = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "") errorProvider1.SetError(textBox3, "الحقل فارغ يرجى إدخال اسم المادة");
     
            else
                errorProvider1.SetError(textBox3, "");
            if (textBox4.Text == "") errorProvider2.SetError(textBox4, "الحقل فارغ يرجى إدخال اسم المجموعة");
            else
            errorProvider2.SetError(textBox4, "");

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            errorProvider2.Clear();
        }

       

        private void button10_Click(object sender, EventArgs e)
        {
            button3.Enabled = true;
            button9.Enabled = true;
        }



        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.file.Text))
            {

            }
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                this.file.Text = ofd.FileName;
                pictureBox1.Select();
            }
            
        }

       

        private void button7_Click(object sender, EventArgs e)
        {
            Form78 f78 = new Form78();
            f78.ShowDialog();
        }

        private void Form18_KeyDown(object sender, KeyEventArgs e)
        {

        }
        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            if ((m.Msg == 0x100) && (k == Keys.Return))
            {
                SendKeys.Send("\t");
                return true;
            }
            return base.ProcessCmdKey(ref m, k);
        }

        private void Form18_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];

        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form49 f49 = new Form49();
            f49.ShowDialog();
                 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form61 f61 = new Form61();
            f61.ShowDialog();

        }
    }
}
