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
    public partial class Form25 : Form
    {
        public Form25()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();

        private void button1_Click(object sender, EventArgs e)
        {
            Form26 f26 = new Form26();
            f26.Show(this);

            f26.dataGridViewX1.Columns[2].Visible = radioButton1.Checked;
            f26.dataGridViewX1.Columns[3].Visible = radioButton2.Checked;
            f26.dataGridViewX1.Columns[2].Visible = radioButton3.Checked;
            f26.dataGridViewX1.Columns[3].Visible = radioButton3.Checked;

            f26.dataGridViewX1.Columns[0].Visible = checkBox2.Checked;
            f26.dataGridViewX1.Columns[1].Visible = checkBox3.Checked;
            f26.dataGridViewX1.Columns[4].Visible = checkBox5.Checked;
            f26.dataGridViewX1.Columns[5].Visible = checkBox1.Checked;
            f26.dataGridViewX1.Columns[6].Visible = checkBox8.Checked;
            f26.dataGridViewX1.Columns[7].Visible = checkBox7.Checked;
            f26.dataGridViewX1.Columns[8].Visible = checkBox9.Checked;

            f26.label3.Text = dateTimePicker1.Text;
            f26.label5.Text = dateTimePicker2.Text;

        }

        private void Form25_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form25_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
            textBox1.Focus();
        }

      
        private void textBox1_Leave(object sender, EventArgs e)
        {
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void explorerBar1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_Leave_1(object sender, EventArgs e)
        {
            
            Form90 f90 = new Form90();
       
            if (textBox1.Text.Length == 0) textBox1.Clear();
            else
            {
                f90.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
            }
         
        }
        private void button11_Click_1(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
            f90.Show(this);
            SqlDataReader reader;
            if (textBox1.Text == "جميع الحسابات")
            {
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + @"%' or code like '%" + @"%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
            }
                else
            {
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";
                vcon.Open();
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

                }
                vcon.Close();
                }
        }
        private void Form25_KeyDown(object sender, KeyEventArgs e)
        {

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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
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
    }
}
