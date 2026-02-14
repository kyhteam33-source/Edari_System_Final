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
    public partial class Form30 : Form
    {
        public Form30()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form30_Load(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
            comboBox1.Text = "ليرة سورية";
            textBox1.Focus();
               textBox2.Visible = false;
               textBox3.Visible = false;
               label7.Visible = false;
               label8.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form31 f31 = new Form31();
            f31.Show(this);
            if (textBox1.Text == "") f31.label6.Text = "جميع الحسابات ";
            if (textBox1.Text == "")
            {
                textBox1.Text = "جميع الحسابات";
                textBox1.ForeColor = Color.Gray;
            }
            else
            {
                f31.label6.Text = textBox1.Text;
                if (radioButton1.Checked == true) f31.label2.Text = "   من تاريخ   " + dateTimePicker2.Text + "   ولغاية   " + dateTimePicker1.Text;
                if (radioButton2.Checked == true) f31.label2.Text = "  من الرقم   " + textBox3.Text + "   إلى الرقم   " + textBox2.Text;
                f31.dataGridViewX1.Columns[6].Visible = checkBox18.Checked;
                f31.dataGridViewX1.Columns[7].Visible = checkBox18.Checked;
                f31.dataGridViewX1.Columns[8].Visible = checkBox18.Checked;
                f31.dataGridViewX1.Columns[10].Visible = checkBox20.Checked;
                f31.dataGridViewX1.Columns[3].Visible = checkBox19.Checked;
                f31.dataGridViewX1.Columns[9].Visible = checkBox15.Checked;
                f31.dataGridViewX1.Columns[11].Visible = checkBox1.Checked;
                f31.label7.Visible = checkBox6.Checked;
                f31.label8.Visible = checkBox6.Checked;
                f31.label9.Visible = checkBox6.Checked;
                f31.label10.Visible = checkBox6.Checked;
                f31.label11.Visible = checkBox6.Checked;
                f31.label12.Visible = checkBox6.Checked;
                f31.label13.Visible = checkBox6.Checked;
                f31.label7.Visible = checkBox7.Checked;
                f31.label8.Visible = checkBox8.Checked;
                f31.label9.Visible = checkBox9.Checked;
                f31.label10.Visible = checkBox10.Checked;
                f31.label11.Visible = checkBox11.Checked;
                f31.label12.Visible = checkBox12.Checked;
                f31.label13.Visible = checkBox13.Checked;
            }
        }

        private void Form30_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
        }

      
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Enabled == true) textBox2.Visible = false;
            if (radioButton1.Enabled == true) textBox3.Visible = false;
            if (radioButton1.Enabled == true) label7.Visible = false;
            if (radioButton1.Enabled == true) label8.Visible = false;
            if (radioButton1.Enabled == true) label2.Visible = true;
            if (radioButton1.Enabled == true) label1.Visible = true;
            if (radioButton1.Enabled == true) dateTimePicker1.Visible = true;
            if (radioButton1.Enabled == true) dateTimePicker2.Visible = true;
        }


        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton2.Enabled == true) dateTimePicker1.Visible = false;
            if (radioButton2.Enabled == true) dateTimePicker2.Visible = false;
            if (radioButton2.Enabled == true) label1.Visible = false;
            if (radioButton2.Enabled == true) label2.Visible = false;
            if (radioButton2.Enabled == true) textBox2.Visible = true;
            if (radioButton2.Enabled == true) textBox3.Visible = true;
            if (radioButton2.Enabled == true) label7.Visible = true;
            if (radioButton2.Enabled == true) label8.Visible = true;
        }

        private void Form30_KeyDown(object sender, KeyEventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
            f90.Show(this);
            SqlDataReader reader;
            if (textBox1.Text == "جميع الحسابات")
            {
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select * from acc
                              where name LIKE '%" + @"%' or code like '%" + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"],reader["name"], reader["balance"] });
                }
            }
            else
            {
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select * from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"],reader["name"], reader["balance"]});
                }
            }
            vcon.Close();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
                   
            if (!(textBox1.Text == "جميع الحسابات"))
            if (textBox1.Text.Length == 0) textBox1.Clear();
            else
            {                
                f90.Show(this);
                SqlDataReader reader;
                if (textBox1.Text == "جميع الحسابات")
                {
                    vcon.Open();
                    cmd.Connection = vcon;
                    cmd.CommandText = @" select * from acc
                              where name LIKE '%" + @"%' or code like '%" + @"%'";
                    reader = cmd.ExecuteReader();
                    while
                        (reader.Read())
                    {
                        f90.dataGridViewX1.Rows.Add(new object[] { reader["code"],reader["name"],reader["balance"]});
                    }
                }
                else
                {
                    vcon.Open();
                    cmd.Connection = vcon;
                    cmd.CommandText = @" select * from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";
                    reader = cmd.ExecuteReader();
                    while
                        (reader.Read())
                    {
                        f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"]});
                    }
                }
                vcon.Close();
            }
        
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

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox6.Checked == true) checkBox7.Checked = true;
            if (checkBox6.Checked == true) checkBox8.Checked = true;
            if (checkBox6.Checked == true) checkBox9.Checked = true;
            if (checkBox6.Checked == true) checkBox10.Checked = true;
            if (checkBox6.Checked == true) checkBox11.Checked = true;
            if (checkBox6.Checked == true) checkBox12.Checked = true;
            if (checkBox6.Checked == true) checkBox13.Checked = true;

            if (checkBox6.Checked == false) checkBox7.Checked = false;
            if (checkBox6.Checked == false) checkBox8.Checked = false;
            if (checkBox6.Checked == false) checkBox9.Checked = false;
            if (checkBox6.Checked == false) checkBox10.Checked = false;
            if (checkBox6.Checked == false) checkBox11.Checked = false;
            if (checkBox6.Checked == false) checkBox12.Checked = false;
            if (checkBox6.Checked == false) checkBox13.Checked = false;
        }
        }
}
