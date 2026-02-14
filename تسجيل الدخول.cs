using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;  

namespace WindowsFormsApplication1
{


    public partial class Form32 : Form
    {
        SqlConnection cn;
            SqlCommand cmd;
            SqlDataReader dr;
 
          public Form32()

        {

            InitializeComponent();
            

        }

        private void Form32_Load(object sender, EventArgs e)
        {
            
         

                }
         

        private void Form32_KeyDown(object sender, KeyEventArgs e)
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

        private void button7_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void Form32_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];   
             }
        

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void vScrollBar2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cn = new SqlConnection(@"Data Source = .\SQLEXPRESS;database3dataset = information ;Integrated Security = SSPI");
            string strsql = "select * from UserInfo u ,TabMode t where u.GrID=t.GrID and Login = '" + textBox1.Text + "' and Password='" + textBox1.Text + "'";
            cmd = new SqlCommand(strsql, cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                dr.Read();
                string d = dr[5].ToString();
                if (d == "Admin")
                {
                    Form1 f = new Form1();
                    this.Hide();
                    f.ShowDialog();
                }
                else
                {
                    Form13 f = new Form13();
                    f.ShowDialog();
                    this.Hide();
                }
            }
            else
            {
                label1.Visible = true;
            }  



        }
        
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        
        }


        private void dataGridView2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
          
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
          
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void dataGridView2_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }
    }
}