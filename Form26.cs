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
    public partial class Form26 : Form
    {
        public Form26()
        {
            InitializeComponent();
        }

        private void Form26_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dataGridView1.RowCount = (30);
            if (dataGridView1.RowCount < 30) vScrollBar2.Enabled = false;
            else
                vScrollBar2.Enabled = true;

            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            dataGridView1.Focus();
            hScrollBar1.Enabled = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked == false) dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            else
                dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void vScrollBar2_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar2.Value;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
           printPreviewDialog1.ShowDialog();
          

        }

        private void Form26_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
            dataGridView1.RowTemplate.DefaultCellStyle.BackColor = Color.Gainsboro;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
           
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                
                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
                hScrollBar1.Enabled = true;
           
            if (checkBox2.Checked == true)
             Column11.MinimumWidth = (320);
            if (checkBox2.Checked == true)
            Column2.MinimumWidth = (130);
            if (checkBox2.Checked == true)
                Column3.MinimumWidth = (130);
            if (checkBox2.Checked == true)
                Column4.MinimumWidth = (255);
            if (checkBox2.Checked == true)
                Column9.MinimumWidth = (130);
            if (checkBox2.Checked == true)
                Column1.MinimumWidth = (130);
            if (checkBox2.Checked == true)
                Column10.MinimumWidth = (130);
            if (checkBox2.Checked == true)
                Column5.MinimumWidth = (130);

            if (checkBox2.Checked == false)
                hScrollBar1.Enabled = false;

            if (checkBox2.Checked == false)
                Column11.MinimumWidth = (285);
            if (checkBox2.Checked == false)
                Column2.MinimumWidth = (100);
            if (checkBox2.Checked == false)
                Column3.MinimumWidth = (100);
            if (checkBox2.Checked == false)
                Column4.MinimumWidth = (185);
            if (checkBox2.Checked == false)

                Column9.MinimumWidth = (97);
            if (checkBox2.Checked == false)
                Column1.MinimumWidth = (80);
            if (checkBox2.Checked == false)

                Column10.MinimumWidth = (97);
            if (checkBox2.Checked == false)
                Column5.MinimumWidth = (80);           

        }

        private void Form26_Shown(object sender, EventArgs e)
        {
            
                dataGridView1.RowTemplate.DefaultCellStyle.BackColor = Color.Moccasin;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar2.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        private void hScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingColumnIndex = hScrollBar1.Value;
        }

      

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            
        }
    }
}
