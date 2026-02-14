using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;

using System.Data.Design;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form38 : Form
    {
        public Form38()
        {
            InitializeComponent();
        }


        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
      
        int rowposition = 0;

          private void ShowCurrentRecord()
        {
            if (vTable.Rows.Count == 0)
            {
               
                return;
            }
           
           checkBox1.CheckState.Equals(vTable.Rows[rowposition]["t1"].ToString());
           checkBox2.CheckState.Equals(vTable.Rows[rowposition]["t2"].ToString());

           checkBox3.CheckState.Equals(vTable.Rows[rowposition]["t3"].ToString());
           
           checkBox4.CheckState.Equals(vTable.Rows[rowposition]["t4"].ToString());
           checkBox5.CheckState.Equals(vTable.Rows[rowposition]["t5"].ToString());
           checkBox6.CheckState.Equals(vTable.Rows[rowposition]["t6"].ToString());
           checkBox7.CheckState.Equals(vTable.Rows[rowposition]["t7"].ToString());
           checkBox8.CheckState.Equals(vTable.Rows[rowposition]["t8"].ToString());
           checkBox9.CheckState.Equals(vTable.Rows[rowposition]["t9"].ToString());
           checkBox10.CheckState.Equals(vTable.Rows[rowposition]["t10"].ToString());
           checkBox11.CheckState.Equals(vTable.Rows[rowposition]["t11"].ToString());
           checkBox12.CheckState.Equals(vTable.Rows[rowposition]["t12"].ToString());
           checkBox13.CheckState.Equals(vTable.Rows[rowposition]["t13"].ToString());
           checkBox14.CheckState.Equals(vTable.Rows[rowposition]["t14"].ToString());
           checkBox15.CheckState.Equals(vTable.Rows[rowposition]["t15"].ToString());
           checkBox16.CheckState.Equals(vTable.Rows[rowposition]["t16"].ToString());
           checkBox17.CheckState.Equals(vTable.Rows[rowposition]["t17"].ToString());
           checkBox18.CheckState.Equals(vTable.Rows[rowposition]["t18"].ToString());
           checkBox19.CheckState.Equals(vTable.Rows[rowposition]["t19"].ToString());

           textBox1.Text = vTable.Rows[rowposition]["txt1"].ToString();
           textBox2.Text = vTable.Rows[rowposition]["txt2"].ToString();
           textBox15.Text = vTable.Rows[rowposition]["no"].ToString();

        //   textBox16.Text = vTable.Rows[rowposition]["no"].ToString();
           
            }

       

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
           
                
        }

        private void Form38_Shown(object sender, EventArgs e)
        {
           
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
             //if (checkBox1.CheckState.Equals(vTable.Rows[rowposition]["t1"].ToString()));
            //if (checkBox1.Checked == true) checkBox1
        }

        private void Form38_Load(object sender, EventArgs e)
        {

          //  SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           // SqlDataAdapter vqry = new SqlDataAdapter("Select * From fixd", vcon);
            //SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);

            //vqry.Fill(vTable);
            //vqry.Fill(vset);
            //vTable = vset.Tables[0];
            //rowposition = vTable.Rows.Count - 1;
            //this.ShowCurrentRecord();
            comboBox1.Text = "المستهلك";
            
       }
       private void button1_Click_1(object sender, EventArgs e)
       {
           saveFileDialog1.ShowDialog();
       }

       private void button1_Click_2(object sender, EventArgs e)
       {
           saveFileDialog1.ShowDialog();
       }

       private void button7_Click_1(object sender, EventArgs e)
       {
           Close();
       }

       private void button4_Click_1(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           SqlCommand cmd = new SqlCommand();
           cmd.Connection = vcon;

           cmd.CommandText = @" update fixd set
                   
t1= '" + checkBox1.Checked + @"',
t2= '" + checkBox2.Checked + @"',
t3= '" + checkBox3.Checked + @"',
t4= '" + checkBox4.Checked + @"',
t5= '" + checkBox5.Checked + @"',
t6= '" + checkBox6.Checked + @"',
t7= '" + checkBox7.Checked + @"',
t8= '" + checkBox8.Checked + @"',
t9= '" + checkBox9.Checked + @"',   
t10= '" + checkBox10.Checked + @"',
t11= '" + checkBox11.Checked + @"',
t12= '" + checkBox12.Checked + @"',
t13= '" + checkBox13.Checked + @"',
t14= '" + checkBox14.Checked + @"',
t15= '" + checkBox15.Checked + @"',   
t16= '" + checkBox16.Checked + @"',
t17= '" + checkBox17.Checked + @"',
t18= '" + checkBox18.Checked + @"',
t19= '" + checkBox19.Checked + @"',
txt1= '" + textBox1.Text + @"',
txt2= '" + textBox2.Text + @"'   where no = " + textBox15.Text;

           vcon.Open();

           cmd.ExecuteNonQuery();
           DataRow drNewRow = vTable.NewRow();
           try
           {
               //  drNewRow = vTable.Rows.Add();
               rowposition = vTable.Rows.Count - 1;
               this.ShowCurrentRecord();
               vcon.Close();
               MessageBox.Show("           تـم تعـديـل الـخـيـارات            ");
           }
           catch (Exception exp)
           {
               MessageBox.Show(exp.Message, "  حدث خطأ أثناء التعديل  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
           }
           
           Close();
       }

       private void buttonItem7_Click(object sender, EventArgs e)
       {
           
       }

       private void buttonItem6_Click(object sender, EventArgs e)
       {
           
       }

       private void tabControlPanel1_Click_1(object sender, EventArgs e)
       {

       }

       private void button11_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           SqlCommand cmd = new SqlCommand();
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

       private void textBox10_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           SqlCommand cmd = new SqlCommand();
           Form93 f93 = new Form93();
           if (textBox20.Text.Length == 0) textBox20.Clear();
           else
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

       private void Form38_KeyPress(object sender, KeyPressEventArgs e)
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

       private void button10_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           f90.Show(this);
           SqlDataReader reader;
           vcon.Open();
           cmd.Connection = vcon;
           cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox8.Text + @"%' or code like '%" + textBox8.Text + @"%'";

           reader = cmd.ExecuteReader();
           while
               (reader.Read())
           {
               f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

           }
           vcon.Close();

       }

       private void button8_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           f90.Show(this);
           SqlDataReader reader;
           vcon.Open();
           cmd.Connection = vcon;
           cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox7.Text + @"%' or code like '%" + textBox7.Text + @"%'";

           reader = cmd.ExecuteReader();
           while
               (reader.Read())
           {
               f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

           }
           vcon.Close();
                     
       }

       private void button6_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           f90.Show(this);
           SqlDataReader reader;
           vcon.Open();
           cmd.Connection = vcon;
           cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox3.Text + @"%' or code like '%" + textBox3.Text + @"%'";

           reader = cmd.ExecuteReader();
           while
               (reader.Read())
           {
               f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

           }
           vcon.Close();

       
       }

       private void button3_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           f90.Show(this);
           SqlDataReader reader;
           vcon.Open();
           cmd.Connection = vcon;
           cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox4.Text + @"%' or code like '%" + textBox4.Text + @"%'";

           reader = cmd.ExecuteReader();
           while
               (reader.Read())
           {
               f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

           }
           vcon.Close();

       
       }

       private void button2_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           f90.Show(this);
           SqlDataReader reader;
           vcon.Open();
           cmd.Connection = vcon;
           cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox5.Text + @"%' or code like '%" + textBox5.Text + @"%'";

           reader = cmd.ExecuteReader();
           while
               (reader.Read())
           {
               f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

           }
           vcon.Close();

       
       }

       private void button5_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           f90.Show(this);
           SqlDataReader reader;
           vcon.Open();
           cmd.Connection = vcon;
           cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox6.Text + @"%' or code like '%" + textBox6.Text + @"%'";

           reader = cmd.ExecuteReader();
           while
               (reader.Read())
           {
               f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

           }
           vcon.Close();
       
       }

       private void textBox8_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           if (textBox8.Text.Length == 0) textBox8.Clear();
           else
           {
               f90.Show(this);
               SqlDataReader reader;
               vcon.Open();
               cmd.Connection = vcon;
               cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox8.Text + @"%' or code like '%" + textBox8.Text + @"%'";

               reader = cmd.ExecuteReader();
               while
                   (reader.Read())
               {
                   f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
               }
               vcon.Close();
           }
        
       }

       private void textBox7_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           if (textBox7.Text.Length == 0) textBox7.Clear();
           else
           {
               f90.Show(this);
               SqlDataReader reader;
               vcon.Open();
               cmd.Connection = vcon;
               cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox7.Text + @"%' or code like '%" + textBox7.Text + @"%'";

               reader = cmd.ExecuteReader();
               while
                   (reader.Read())
               {
                   f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
               }
               vcon.Close();
           }
        
       }

       private void textBox3_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           if (textBox3.Text.Length == 0) textBox3.Clear();
           else
           {
               f90.Show(this);
               SqlDataReader reader;
               vcon.Open();
               cmd.Connection = vcon;
               cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox3.Text + @"%' or code like '%" + textBox3.Text + @"%'";

               reader = cmd.ExecuteReader();
               while
                   (reader.Read())
               {
                   f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
               }
               vcon.Close();
           }
        
       }

       private void textBox4_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           if (textBox4.Text.Length == 0) textBox4.Clear();
           else
           {
               f90.Show(this);
               SqlDataReader reader;
               vcon.Open();
               cmd.Connection = vcon;
               cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox4.Text + @"%' or code like '%" + textBox4.Text + @"%'";

               reader = cmd.ExecuteReader();
               while
                   (reader.Read())
               {
                   f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
               }
               vcon.Close();
           }
        
       }

       private void textBox5_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           if (textBox5.Text.Length == 0) textBox5.Clear();
           else
           {
               f90.Show(this);
               SqlDataReader reader;
               vcon.Open();
               cmd.Connection = vcon;
               cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox5.Text + @"%' or code like '%" + textBox5.Text + @"%'";

               reader = cmd.ExecuteReader();
               while
                   (reader.Read())
               {
                   f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
               }
               vcon.Close();
           }
        
       }

       private void textBox6_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           if (textBox6.Text.Length == 0) textBox6.Clear();
           else
           {
               f90.Show(this);
               SqlDataReader reader;
               vcon.Open();
               cmd.Connection = vcon;
               cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox6.Text + @"%' or code like '%" + textBox6.Text + @"%'";

               reader = cmd.ExecuteReader();
               while
                   (reader.Read())
               {
                   f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
               }
               vcon.Close();
           }
       }

       private void textBox9_Leave(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           if (textBox9.Text.Length == 0) textBox9.Clear();
           else
           {
               f90.Show(this);
               SqlDataReader reader;
               vcon.Open();
               cmd.Connection = vcon;
               cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox9.Text + @"%' or code like '%" + textBox9.Text + @"%'";

               reader = cmd.ExecuteReader();
               while
                   (reader.Read())
               {
                   f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
               }
               vcon.Close();
           }
       }

       private void button9_Click(object sender, EventArgs e)
       {
           SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           Form90 f90 = new Form90();
           f90.Show(this);
           SqlDataReader reader;
           vcon.Open();
           cmd.Connection = vcon;
           cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox9.Text + @"%' or code like '%" + textBox9.Text + @"%'";

           reader = cmd.ExecuteReader();
           while
               (reader.Read())
           {
               f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

           }
           vcon.Close();
                     

       }
    }
}
