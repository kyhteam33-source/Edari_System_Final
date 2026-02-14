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
            dataGridViewX1.RowCount = (56);
            if (dataGridViewX1.RowCount < 27) vScrollBarAdv1.Enabled = false;

            else
                vScrollBarAdv1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            hScrollBarAdv1.Enabled = false;
            
            }
      
      

        private void Form24_Click(object sender, EventArgs e)
        {
           if (textBox1.Text.Length== 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
           if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
               textBox1.ForeColor = Color.DarkGray;
        }

        private void Form24_Shown(object sender, EventArgs e)
        {
            dataGridViewX1.Focus();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void dataGridViewX1_Click_1(object sender, EventArgs e)
        {

            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void panelEx1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
         
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
          //  if (checkBox2.Checked == false)
       //         Column1.Width = (64);
          
         //       Column3.Width = (90);
          
           //     Column4.Width = (90);
          
             //   Column5.Width = (185);
          
           //     Column6.Width = (180);
          
        //        Column7.Width = (80);
          
          //      Column8.Width = (50);
          
            //    Column9.Width = (50);
          
         //       Column10.Width = (70);
          
           //     Column11.Width = (75);
          
             //   Column12.Width = (20);

          
               // hScrollBarAdv1.Enabled = false;
                
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
           
        }

        private void dataGridViewX1_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void vScrollBarAdv1_ValueChanged_1(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingColumnIndex = hScrollBarAdv1.Value;
        }

        private void dataGridViewX1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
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

        private void textBox1_ClientSizeChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void خطوطالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridViewX1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void توسيعالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Column1.Width = (75);
            Column3.Width = (110);
            Column4.Width = (110);
            Column5.Width = (200);
            Column6.Width = (200);
            Column7.Width = (100);
            Column8.Width = (75);
            Column9.Width = (75);
            Column10.Width = (100);
            hScrollBarAdv1.Enabled = true;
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

        private void button6_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show();
        }
    }
}
