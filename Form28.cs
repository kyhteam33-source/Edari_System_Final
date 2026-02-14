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
    public partial class Form28 : Form
    {
        public Form28()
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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked == false) dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            else
                dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void Form28_Click(object sender, EventArgs e)
        {  

            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void Form28_Load(object sender, EventArgs e)
        {
            
            dataGridView1.RowCount = (25);
            if (dataGridView1.RowCount < 31) vScrollBar3.Enabled = false;
            else
                vScrollBar3.Enabled = true;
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

        private void vScrollBar3_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar3.Value;
        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form28_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar3.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }
    }
}
