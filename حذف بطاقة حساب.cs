using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form45 : Form
    {
        public Form45()
        {
            InitializeComponent();
        }
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        SqlCommand cmd = new SqlCommand();
       
        private void ShowCurrentRecord()
        {
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
            Form13 f13 = new Form13();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
            {
                try
                {
                    cmd.CommandText = " delete  from acc where no =" + f13.textBox15.Text;
                    vcon.Open();
                    cmd.ExecuteNonQuery();
                    vcon.Close();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "     حدث خطأ أثناء الحذف      ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
        }

       
    }

