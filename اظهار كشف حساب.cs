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
    public partial class Form23 : Form
    {
        public Form23()
        {
            InitializeComponent();
        }

        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();
        int rowposition = 0;
        
        private void button1_Click(object sender, EventArgs e)
        {
            Form24 f24 = new Form24();
            Form94 f94 = new Form94();
            if (textBox1.Text == "")
            {
                f94.label5.Text = "يجب اختيار الحساب";
                f94.ShowDialog();
                textBox1.Focus();
            }
            else
            {
                f24.dataGridViewX1.Columns[5].Visible = checkBox6.Checked;
                f24.dataGridViewX1.Columns[6].Visible = checkBox7.Checked;
                f24.dataGridViewX1.Columns[11].Visible = checkBox13.Checked;
                f24.dataGridViewX1.Columns[7].Visible = checkBox10.Checked;
                f24.dataGridViewX1.Columns[8].Visible = checkBox10.Checked;
                f24.dataGridViewX1.Columns[9].Visible = checkBox10.Checked;
                f24.dataGridViewX1.Columns[10].Visible = checkBox10.Checked;
                f24.dataGridViewX1.Columns[4].Visible = checkBox11.Checked;
                f24.dataGridViewX1.Columns[0].Visible = checkBox14.Checked;
                f24.dataGridViewX1.Columns[12].Visible = checkBox12.Checked;

                Form13 f13 = new Form13();

                f24.Show(this);
                f24.label2.Text = textBox1.Text;
                f24.label13.Text = textBox1.Text + "  من تاريخ  " + dateTimePicker1.Text + "  ولغاية  " + dateTimePicker2.Text;
                if (checkBox3.Checked == true) f24.label2.Visible = true;
                // if (checkBox3.Checked == true) f24.label15.Text = f13.textBox11.Text;
                if (checkBox3.Checked == false) f24.label10.Visible = false;

            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            
            Close();
        }

        private void Form23_Shown(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            textBox1.Focus();
            comboBox1.Text = "ليرة سورية";
        }

       
        private void Form23_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            Form91 f91 = new Form91();
            f91.Show();
        }

        private void explorerBar1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;
            Form90 f90 = new Form90();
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

        private void textBox1_Leave(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;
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

        private void Form23_KeyDown(object sender, KeyEventArgs e)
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
    }
}
