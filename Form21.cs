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
    public partial class Form21 : Form
    {

       
        public Form21()
        {
            InitializeComponent();
        }
                 
           
            private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text ==("أدخل هنا ما تريد البحث عنه."))

              textBox1.Text=("");
            textBox1.ForeColor = Color.Black;
              
              
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.Refresh();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false) dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            else
                dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;

        
                
         }

        
        private void Form21_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (20);
            if (dataGridView1.RowCount < 30) vScrollBar1.Enabled = false;
            else
                vScrollBar1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            
              Column5.Visible = false;
              hScrollBar1.Enabled = false;
              }

       

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            
            if (checkBox2.Checked == true)
                Column5.Visible = true;
            if (checkBox2.Checked == true)
            Column3.MinimumWidth = (425);
            if (checkBox2.Checked == true)
                Column1.Width = (135);
            if (checkBox2.Checked == true)
            Column2.Width = (135);
            if (checkBox2.Checked == true)
                Column8.Width = (80);

            if (checkBox2.Checked == true)
                hScrollBar1.Enabled = true;
 

            
           

            if (checkBox2.Checked == false)
            Column5.Visible = false;
            if (checkBox2.Checked == false)
            Column3.MinimumWidth = (275);
            if (checkBox2.Checked == false)
            Column8.Width = (50);
            if (checkBox2.Checked == false)
                Column1.Width = (125);
            if (checkBox2.Checked == false)
                Column2.Width = (125);

            if (checkBox2.Checked == false)
                hScrollBar1.Enabled = false;

                  
            
              
        }

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;

        }

        private void Form21_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dataGridView1.Focus();
            
        }

        private void Form21_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length== 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;

            
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

       
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        private void hScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingColumnIndex = hScrollBar1.Value;
        }
               
    }
}
