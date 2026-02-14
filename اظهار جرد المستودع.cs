using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;

using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form36 : Form
    {
        public Form36()
        {
            InitializeComponent();
        }

        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();  

        private void ShowCurrentRecord()
        {
        }
        private void Form36_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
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

        private void dataGridViewX1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form37 f37 = new Form37();
            f37.Show(this);
          //  SqlDataReader reader;
          //  if (textBox1.Text == "جميع المواد")
          //  {
           //     vcon.Open();
             //   cmd.Connection = vcon;
              //  cmd.CommandText = @" select * from mt
                //              where name LIKE '%" + @"%' or code like '%" + @"%'";
                //reader = cmd.ExecuteReader();
                //while
                //    (reader.Read())
            //    {
             //       f37.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["barcode1"], reader["name"], reader["balance"], reader["unit1"] });
              //  }
              //  vcon.Close();
           // }
           // else
           // {
             //   vcon.Open();
               // cmd.Connection = vcon;
               // cmd.CommandText = @" select * from mt
                 //             where name LIKE '%" +textBox1.Text+ @"%' or code like '%" +textBox1.Text+ @"%'";
              //  reader = cmd.ExecuteReader();
              //  while
                //    (reader.Read())
                
            if (textBox20.Text == "") f37.label3.Text = "جميع المستودعات ";
            else
            f37.label3.Text = textBox20.Text;
            f37.label2.Text ="   من تاريخ   " + dateTimePicker1.Text + "   ولغاية   " + dateTimePicker2.Text;

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form93 f93 = new Form93();
            f93.Show(this);
            SqlDataReader reader;
            if (textBox1.Text == "جميع المواد")
            {
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select * from mt
                              where name LIKE '%" + @"%' or code like '%" + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f93.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
            }
            else
            {
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select * from mt
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f93.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
            }
            vcon.Close();
        }

        private void Form36_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
        
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form93 f93 = new Form93();
            f93.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name from store
                              where name LIKE '%" + textBox20.Text + @"%' or code like '%" + textBox20.Text + @"%'";

            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f93.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"] });

            }
            vcon.Close();
        }

    }
}
