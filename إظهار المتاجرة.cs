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
    public partial class Form99 : Form
    {
        public Form99()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();

        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            if ((m.Msg == 0x100) && (k == Keys.Return))
            {
                SendKeys.Send("\t");
                return true;
            }
            return base.ProcessCmdKey(ref m, k);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void explorerBarGroupItem2_EnabledChanged(object sender, EventArgs e)
        {
            
             
        }

        private void Form99_Load(object sender, EventArgs e)
        {

        }

        private void explorerBarGroupItem2_ExpandChange(object sender, EventArgs e)
        {
         
        }

        private void Form99_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
            comboBox1.Text = "ليرة سورية";
            comboBox2.Text = "الوسطي";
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

        private void button4_Click(object sender, EventArgs e)
        {
            Form108 f108 = new Form108();
            f108.Show();
            f108.label3.Text = dateTimePicker1.Text;
            f108.label5.Text = dateTimePicker2.Text;
        }
    }
}
