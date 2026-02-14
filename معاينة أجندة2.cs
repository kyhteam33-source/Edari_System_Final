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
    public partial class Form97 : Form
    {
        public Form97()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();

        private void Form97_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            if (dataGridViewX1.RowCount < 30) vScrollBarAdv1.Enabled = false;
            else
            vScrollBarAdv1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            dataGridViewX1.Focus();
            hScrollBarAdv1.Enabled = false;
        }
        private void hScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingColumnIndex = hScrollBarAdv1.Value;
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void panelEx1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void dataGridViewX1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void dataGridViewX1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        
        }

        private void Form97_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
            dataGridViewX1.RowTemplate.DefaultCellStyle.BackColor = Color.Gainsboro;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            //   }
            //     else
            //   {
            //     hScrollBarAdv1.Enabled = false;


            //           Column1.MinimumWidth = (120);

            //         Column2.MinimumWidth = (120);

            //       Column3.MinimumWidth = (185);

            //     Column4.MinimumWidth = (80);

            //       Column5.MinimumWidth = (200);

            //       Column6.MinimumWidth = (180);

            //     Column7.MinimumWidth = (80);

            //   Column8.MinimumWidth =
        }

        private void توسيعالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
                hScrollBarAdv1.Enabled = true;
                Column1.MinimumWidth = (130);
                Column2.MinimumWidth = (130);
                Column3.MinimumWidth = (200);
                Column4.MinimumWidth = (100);
                Column5.MinimumWidth = (200);
                Column6.MinimumWidth = (200);
                Column7.MinimumWidth = (100);
                Column8.MinimumWidth = (75);
        }

        private void panel1_Click(object sender, EventArgs e)
        {
         if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        
        }

        private void خطوطالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridViewX1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void textBox1_Click_1(object sender, EventArgs e)
        {
             if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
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

        private void Form97_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
        }
    }
}
