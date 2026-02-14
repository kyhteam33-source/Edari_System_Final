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
    public partial class Form24 : Form
    {
        public Form24()
        {
            InitializeComponent();
        }

        private void Form24_Load(object sender, EventArgs e)
        {
            
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dataGridView1.RowCount = (56);
            if (dataGridView1.RowCount < 27) vScrollBar1.Enabled = false;
            else
                vScrollBar1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            hScrollBar1.Enabled = false;
            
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

        private void button4_Click(object sender, EventArgs e)
        {
           
            dataGridView1.Refresh();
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

        private void Form24_Click(object sender, EventArgs e)
        {
           if (textBox1.Text.Length== 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
           if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
               textBox1.ForeColor = Color.DarkGray;
        }

        private void Form24_Shown(object sender, EventArgs e)
        {
            dataGridView1.Focus();
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked == false) dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            else
                dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox2.Checked == true)
                Column11.MinimumWidth = (85);
            if (checkBox2.Checked == true)
                Column1.MinimumWidth = (80);
            if (checkBox2.Checked == true)
                Column2.MinimumWidth = (110);
            if (checkBox2.Checked == true)
                Column3.MinimumWidth = (110);
            if (checkBox2.Checked == true)
                Column4.MinimumWidth = (225);
            if (checkBox2.Checked == true)
                Column9.MinimumWidth = (220);
            if (checkBox2.Checked == true)
                Column10.MinimumWidth = (115);
            if (checkBox2.Checked == true)
                Column5.MinimumWidth = (60);
            if (checkBox2.Checked == true)
                Column6.MinimumWidth = (65);
            if (checkBox2.Checked == true)
                Column7.MinimumWidth = (80);
            if (checkBox2.Checked == true)
                Column8.MinimumWidth = (85);
            if (checkBox2.Checked == true)
                Column12.MinimumWidth = (30);

            if (checkBox2.Checked == true)
              hScrollBar1.Enabled = true;

           if (checkBox2.Checked == false)
               Column11.MinimumWidth = (64);
           if (checkBox2.Checked == false)
               Column1.MinimumWidth = (65);
           if (checkBox2.Checked == false)
               Column2.MinimumWidth = (90);
           if (checkBox2.Checked == false)
               Column3.MinimumWidth = (90);
        if (checkBox2.Checked == false)
            Column4.MinimumWidth = (185);
        if (checkBox2.Checked == false)
            Column9.MinimumWidth = (180);
        if (checkBox2.Checked == false)
            Column10.MinimumWidth = (80);
        if (checkBox2.Checked == false)
            Column5.MinimumWidth = (50);
        if (checkBox2.Checked == false)
            Column6.MinimumWidth = (50);
        if (checkBox2.Checked == false)
            Column7.MinimumWidth = (70);
        if (checkBox2.Checked == false)
            Column8.MinimumWidth = (75);
        if (checkBox2.Checked == false)
            Column12.MinimumWidth = (25);

       if (checkBox2.Checked == false)
           hScrollBar1.Enabled = false;
      

        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
          vScrollBar1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
            hScrollBar1.Value = dataGridView1.FirstDisplayedScrollingColumnIndex;
        }

      

        private void hScrollBar1_ValueChanged_1(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingColumnIndex = hScrollBar1.Value;     
        }
    }
}
