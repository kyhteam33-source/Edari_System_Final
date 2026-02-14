using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form37 : Form
    {
        public Form37()
        {
            InitializeComponent();
        }
      //  SqlCommand cmd = new SqlCommand();
       // SqlConnection vcon = new SqlConnection();

        private void Form37_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void Form37_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1]; 
         //  if (dataGridViewX1.RowCount < 30) vScrollBarAdv1.Enabled = false;
            //else
               vScrollBarAdv1.Enabled = true;

            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
           // dataGridViewX1.Focus();
            hScrollBarAdv1.Enabled = false;
        }

       
        private void Form37_Shown(object sender, EventArgs e)
        {            
          //  vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
          //  SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
           // SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
        }

        private void panelEx1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void dataGridViewX1_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;

        }

        private void dataGridViewX1_SelectionChanged_1(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void vScrollBarAdv1_ValueChanged_1(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void hScrollBarAdv1_ValueChanged_1(object sender, EventArgs e)
        {
            hScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
          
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
            Column2.Width = (140);
            Column4.Width = (100);
            Column5.Width = (75);
            Column6.Width = (140);
            Column7.Width = (125);
            Column8.Width = (150);
            Column9.Width = (150);

            //     hScrollBarAdv1.Enabled = false;
            //       Column2.Width = (120);
            //     Column4.Width = (70);
            //   Column5.Width = (50);
            // Column6.Width = (75);
            //       Column7.Width = (111);
            //     Column8.Width = (120);
            //   Column9.Width = (125);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show();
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

        private void بطاقةالحسابToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            f18.Show();
        }
    }
}
