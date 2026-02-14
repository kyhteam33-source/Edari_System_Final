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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        SqlCommand cmd = new SqlCommand();

        private void ShowCurrentRecord()
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
            Form91 f91 = new Form91();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
                 {
                    try
                    {
                        cmd.CommandText = " delete  from store where no =" +f91.textBox15.Text;
                        vcon.Open();
                        cmd.ExecuteNonQuery();
                        // rowposition = 0;
                        //   this.ShowCurrentRecord();
                        vcon.Close();
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "    حدث خطأ أثناء الحذف     ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
        }
    }
} 


    
