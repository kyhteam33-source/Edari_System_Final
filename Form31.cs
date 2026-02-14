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
    public partial class Form31 : Form
    {
        public Form31()
        {
            InitializeComponent();
        }

        
        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void Form31_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void Form31_Load(object sender, EventArgs e)
        {
            hScrollBar1.Enabled = false;
            dataGridView2.RowCount = (4);
            dataGridView1.RowCount = (25);
            if (dataGridView1.RowCount < 26) vScrollBar1.Enabled = false;
            else
                vScrollBar1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            dataGridView1.Focus();
            
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked == false) dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            else
                dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true) hScrollBar1.Enabled = true;

            if (checkBox2.Checked ==true)
                Column1.MinimumWidth = (85);
            if (checkBox2.Checked == true)
                Column2.MinimumWidth = (85);
            if (checkBox2.Checked == true)
                Column3.MinimumWidth = (220);
            if (checkBox2.Checked == true)
                Column4.MinimumWidth = (210);
            if (checkBox2.Checked == true)
                Column5.MinimumWidth = (130);
            if (checkBox2.Checked == true)
                Column6.MinimumWidth = (130);
            if (checkBox2.Checked == true)
                Column7.MinimumWidth = (75);
            if (checkBox2.Checked == true)
                Column8.MinimumWidth = (100);
            if (checkBox2.Checked == true)
                Column9.MinimumWidth = (85);
            if (checkBox2.Checked == true)
                Column10.MinimumWidth = (90);
            if (checkBox2.Checked == true)
                Column11.MinimumWidth = (75);
            if (checkBox2.Checked == true)
                Column12.MinimumWidth = (90);
            
                
            
              if (checkBox2.Checked == false)
               Column1.MinimumWidth = (65);
            if (checkBox2.Checked == false)
                Column2.MinimumWidth = (72);
            if (checkBox2.Checked == false)
                Column3.MinimumWidth = (172);
            if (checkBox2.Checked == false)
                Column4.MinimumWidth = (165);
            if (checkBox2.Checked == false)
                Column5.MinimumWidth = (100);
            if (checkBox2.Checked == false)
                Column6.MinimumWidth = (100);
            if (checkBox2.Checked == false)
                Column7.MinimumWidth = (50);
            if (checkBox2.Checked == false)
                Column8.MinimumWidth = (71);
            if (checkBox2.Checked == false)
                Column9.MinimumWidth = (60);
            if (checkBox2.Checked == false)
                Column10.MinimumWidth = (75);
            if (checkBox2.Checked == false)
                Column11.MinimumWidth = (50);
            if (checkBox2.Checked == false)
                Column12.MinimumWidth = (44);
            if (checkBox2.Checked == false) hScrollBar1.Enabled = false;
        }

       

        private void hScrollBar1_ValueChanged_1(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingColumnIndex = hScrollBar1.Value;
        }

        private void Form31_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        
    }
}
