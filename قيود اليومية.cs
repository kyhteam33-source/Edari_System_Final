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
      
        
        private void Form21_Load(object sender, EventArgs e)
        {
            dataGridViewX1.RowCount = (35);
            if (dataGridViewX1.RowCount < 30) vScrollBarAdv1.Enabled = false;

            else
                vScrollBarAdv1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;

            Column5.Visible = false;
            hScrollBarAdv1.Enabled = false;
              
              }
      

        private void Form21_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dataGridViewX1.Focus();
            
        }



        private void textBox1_Enter_1(object sender, EventArgs e)
        {
             if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
              
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
             textBox1.ForeColor = Color.Black;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            
        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            

        }

        private void checkBox2_CheckedChanged_1(object sender, EventArgs e)
        {
            
            
            //    if (checkBox2.Checked == false)
         //           Column3.Width = (100);
           //     if (checkBox2.Checked == false)
             //       Column4.Width = (100);
               // if (checkBox2.Checked == false)
          //          Column5.Width = (220);
            //    if (checkBox2.Checked == false)
              //      Column6.Width = (185);
          //      if (checkBox2.Checked == false)
            //        Column7.Width = (80);
          //      if (checkBox2.Checked == false)
           //         Column8.Width = (35);


             //   if (checkBox2.Checked == false)
               //     hScrollBarAdv1.Enabled = false;



//            }  
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void dataGridViewX1_Click(object sender, EventArgs e)
        {
             if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
               textBox1.ForeColor = Color.DarkGray;
        }


        private void dataGridViewX1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        
        }

        private void hScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
             dataGridViewX1.FirstDisplayedScrollingColumnIndex = hScrollBarAdv1.Value;
        }

        private void panelEx1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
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

        private void panel1_Click(object sender, EventArgs e)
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

        private void خطوطالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridViewX1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void توسيعالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hScrollBarAdv1.Enabled = true;

            Column1.Width = (125);
            Column2.Width = (125);
            Column3.Width = (200);
            Column4.Width = (80);
            Column5.Width = (100);
            Column6.Width = (100);
            Column7.Width = (200);
            Column8.Width = (200);
            Column9.Width = (110);
            Column10.Width = (75);


        }

        private void دفترالاستاذToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form23 f23 = new Form23();
            f23.Show(this);
        }

        private void بطاقةالحسابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show(this);
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show();
        }

        private void عرضToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form111 f111 = new Form111();
            f111.Show(this);
        }
        }
               
    }

