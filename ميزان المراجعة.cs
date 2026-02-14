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
    public partial class Form28 : Form
    {
        public Form28()
        {
            InitializeComponent();
        }
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();

         private void Form28_Click(object sender, EventArgs e)
        {

            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void Form28_Load(object sender, EventArgs e)
        {
                    
            if (dataGridViewX1.RowCount < 31) vScrollBarAdv1.Enabled = false;
            else
                vScrollBarAdv1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            dataGridViewX1.Focus();
        }

        private void Form28_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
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

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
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

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
           
        }

        private void textBox1_Enter_1(object sender, EventArgs e)
        {
           
        }

        private void textBox1_Click_1(object sender, EventArgs e)
        {
           
        }

        private void vScrollBarAdv1_ValueChanged_1(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void dataGridViewX1_SelectionChanged_1(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void hScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingColumnIndex = hScrollBarAdv1.Value;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
          
             
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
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
            f6.Show(this);
        }

        private void خطوطالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridViewX1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void توسيعالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hScrollBarAdv1.Enabled = true;


            Column1.Width = (120);
            //     if (checkBox2.Checked == true)
            //       Column2.Width = (130);

            Column3.Width = (120);

            Column4.Width = (120);

            Column5.Width = (120);

            Column6.Width = (120);

            Column7.Width = (120);

            Column8.Width = (120);

            //if (checkBox2.Checked == false)
            //  hScrollBarAdv1.Enabled = false;

            //if (checkBox2.Checked == false)
            //     Column1.Width = (100);
            //  if (checkBox2.Checked == true)
            //    Column2.Width = (130);
            //  if (checkBox2.Checked == false)
            //            Column3.Width = (100);
            //      if (checkBox2.Checked == false)
            //        Column4.Width = (100);
            //  if (checkBox2.Checked == true)
            //          Column5.Width = (100);
            //    if (checkBox2.Checked == false)
            //      Column6.Width = (100);
            //  if (checkBox2.Checked == false)
            //    Column7.Width = (100);
            //   if (checkBox2.Checked == false)
            //     Column8.Width = (100);
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select * from acc
                              where name LIKE '%" + @"%' or code like '%" + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["debit"], reader["credit"], reader["balance"] });
                }
                vcon.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridViewX1.Refresh();
        }
    }
}
