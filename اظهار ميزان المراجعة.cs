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
    public partial class Form27 : Form
    {
        public Form27()
        {
            InitializeComponent();
        }
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();


        private void ShowCurrentRecord()
        {
        }
        private void Form27_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            if ((m.Msg == 0x100) && (k == Keys.Return))
            {
                SendKeys.Send("\t");
                return true;
            }
            return base.ProcessCmdKey(ref m, k);
        }
        private void button1_Click(object sender, EventArgs e)
        {
           // SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            //SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            Form28 f28 = new Form28();
            f28.Show(this);
           // SqlDataReader reader;
            //if (textBox1.Text == "جميع الحسابات")
            //{
              //  vcon.Open();
                //cmd.Connection = vcon;
                //cmd.CommandText = @" select * from acc
                  //            where name LIKE '%" + @"%' or code like '%" + @"%'";
               // reader = cmd.ExecuteReader();
               // while
                 //   (reader.Read())
               // {
                   // f28.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["debit"], reader["credit"], reader["balance"] });
               // }
               // vcon.Close();
            //}
            //else
            //{
              //  vcon.Open();
               // cmd.Connection = vcon;
               // cmd.CommandText = @" select * from acc
                 //             where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";
               // reader = cmd.ExecuteReader();
               // while
                 //   (reader.Read())
               // {
                //    f28.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["debit"], reader["credit"], reader["balance"] });
               // }
           // }
           // vcon.Close();
           
            f28.label3.Text = dateTimePicker1.Text;
            f28.label5.Text = dateTimePicker2.Text;
            f28.dataGridViewX1.Columns[4].Visible = checkBox2.Checked;
            f28.dataGridViewX1.Columns[5].Visible = checkBox2.Checked;
            f28.dataGridViewX1.Columns[6].Visible = checkBox3.Checked;
            f28.dataGridViewX1.Columns[7].Visible = checkBox3.Checked;
            f28.dataGridViewX1.Columns[2].Visible = checkBox4.Checked;
            f28.dataGridViewX1.Columns[3].Visible = checkBox4.Checked;
            f28.dataGridViewX1.Columns[1].Visible = checkBox12.Checked;
            f28.dataGridViewX1.Columns[0].Visible = checkBox13.Checked;
            f28.label7.Text = textBox1.Text;

        }

        private void Form27_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == ("جميع الحسابات"))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == ("جميع الحسابات"))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == (""))
            {
                textBox1.Text = ("جميع الحسابات");
                textBox1.ForeColor = Color.Gray;
            }
        }
    }
}

