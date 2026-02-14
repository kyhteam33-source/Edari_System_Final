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
    public partial class Form98 : Form
    {
        public Form98()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();

        private void buttonItem1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form98_Load(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form101 f101 = new Form101();
            f101.Show();
          //  SqlDataReader reader;
           //     vcon.Open();
            //    cmd.Connection = vcon;
             //   cmd.CommandText = @" select * from acc
               //               where final LIKE '%الميزانية" + @"%'";
               // reader = cmd.ExecuteReader();
               // while
                //    (reader.Read())
                //{
                  //  f101.dataGridViewX1.Rows.Add(new object[] { reader["balance"], reader["name"], reader["debit"], reader["credit"], reader["balance"] });
               // }
              //  vcon.Close();

            f101.label3.Text = dateTimePicker1.Text;
            f101.label5.Text = dateTimePicker2.Text;
          
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            Form90 f90 = new Form90();
            f90.Show(this);
            SqlDataReader reader;
                     
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where type LIKE '%ختامي" + "%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
          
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
        private void Form98_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
            comboBox1.Text = "ليرة سورية";
            comboBox2.Text = "الوسطي";
        }
    }
}
