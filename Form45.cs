using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data.SqlServerCe;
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
            Form13 f13 = new Form13();

            if (!(vTable.Rows.Count == 0))
                cmd.Connection = vcon;
                vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
                vcon.Open();

                cmd.CommandText = @" delete * from acc where no =" +f13.textBox15.Text;
                cmd.ExecuteScalar();
                
                  
                    this.ShowCurrentRecord();


                }


        }

       
    }

