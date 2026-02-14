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
    public partial class Form91 : Form
    {
        public Form91()
        {
            InitializeComponent();
        }

        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();                
        int rowposition = 0;

        private void ShowCurrentRecord()
        {
            if (vTable.Rows.Count == 0)
            {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox30.Text = "";

                return;
            }
            textBox1.Text = vTable.Rows[rowposition]["code"].ToString();
            textBox2.Text = vTable.Rows[rowposition]["name"].ToString();
            textBox3.Text = vTable.Rows[rowposition]["latin"].ToString();
            textBox4.Text = vTable.Rows[rowposition]["master"].ToString();
            textBox5.Text = vTable.Rows[rowposition]["name2"].ToString();
            textBox6.Text = vTable.Rows[rowposition]["notes"].ToString();
            textBox15.Text = vTable.Rows[rowposition]["no"].ToString();
            textBox30.Text = vTable.Rows[rowposition]["num"].ToString();
            }
        

            private void Form91_Load(object sender, EventArgs e)
            {

           
            }
             

            private void Form91_Shown(object sender, EventArgs e)
            {


           }

        private void Form91_Shown_1(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            textBox1.Focus();
        }

            

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        
        }

        private void Form91_KeyDown(object sender, KeyEventArgs e)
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
        private void button2_Click(object sender, EventArgs e)
        {
            Form5 f5 = new Form5();
            if (textBox1.Text == "") textBox1.Focus();
            else
                f5.ShowDialog();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
                if (!(textBox1.Text == "")) 
            {
                try
                {
                    cmd.CommandText = " delete  from store where no =" + textBox15.Text;
                    vcon.Open();
                    cmd.ExecuteNonQuery();
                   // rowposition = 0;
                    //this.ShowCurrentRecord();
                    vcon.Close();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "    حدث خطأ أثناء الحذف     ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }

        private void button3_Click(object sender, EventArgs e)
        {
               SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
                if (!(textBox1.Text == "")) 
            {

                cmd.CommandText = @" update store set
                   
code = '" + textBox1.Text + @"',
name = '" + textBox2.Text + @"',
latin = '" + textBox3.Text + @"',   
master = '" + textBox4.Text + @"',
name2 = '" + textBox5.Text + @"',
notes = '" + textBox6.Text + @"'
num = '" + textBox30.Text + @"'
            where no = " + textBox15.Text;

                vcon.Open();

                int reff = cmd.ExecuteNonQuery();
                DataRow drNewRow = vTable.NewRow();
                try
                {
                    drNewRow = vTable.Rows.Add();
                    rowposition = vTable.Rows.Count - 1;
                    this.ShowCurrentRecord();
                    vcon.Close();
                    MessageBox.Show(reff + "        تم تعديل البطاقة         ");
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "  حدث خطأ أثناء التعديل  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;
            if (textBox1.Text == "0") textBox1.Text = "";
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المستودع", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المستودع", textBox1);
            else
            {
                 if (!(textBox1.Text == ""))
                 if (textBox4.Text.Length == 0) textBox4.Text = "0";
                 cmd.CommandText = @" insert into store (code, name, latin, master,name2,notes,num)
    
 Values
('" + textBox1.Text + @"'
,'" + textBox2.Text + @"'                        
,'" + textBox3.Text + @"'                                                
,'" + textBox4.Text + @"'
,'" + textBox5.Text + @"'
,'" + textBox6.Text + @"'
,'" + textBox30.Text + @"')";

                vcon.Open();
                cmd.ExecuteNonQuery();
                DataRow drNewRow = vTable.NewRow();
                try
                {
                    drNewRow = vTable.Rows.Add();
                    rowposition = vTable.Rows.Count - 1;
                    this.ShowCurrentRecord();
                    vcon.Close();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "  حدث خطأ أثناء الإضافة  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void حفظToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;
            if (textBox1.Text == "0") textBox1.Text = "";
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المستودع", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المستودع", textBox1);
            else
            {
                if (!(textBox1.Text == ""))
                    if (textBox4.Text.Length == 0) textBox4.Text = "0";
                cmd.CommandText = @" insert into store (code, name, latin, master,name2,notes,num)
    
 Values
('" + textBox1.Text + @"'
,'" + textBox2.Text + @"'                        
,'" + textBox3.Text + @"'                                                
,'" + textBox4.Text + @"'
,'" + textBox5.Text + @"'
,'" + textBox6.Text + @"'
,'" + textBox30.Text + @"')";

                vcon.Open();
                cmd.ExecuteNonQuery();
                DataRow drNewRow = vTable.NewRow();
                try
                {
                    drNewRow = vTable.Rows.Add();
                    rowposition = vTable.Rows.Count - 1;
                    this.ShowCurrentRecord();
                    vcon.Close();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "  حدث خطأ أثناء الإضافة  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form91_Load_1(object sender, EventArgs e)
        {
          //  SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
           // SqlDataAdapter vqry = new SqlDataAdapter("Select * From store", vcon);
            //SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);

            //vqry.Fill(vTable);
          //  vqry.Fill(vset);
           // vTable = vset.Tables[0];
            if (textBox1.Text == "") button2.Enabled = false;
            if (textBox1.Text == "") button3.Enabled = false;
            rowposition = vTable.Rows.Count - 1;

            button2.Enabled = false;
            button3.Enabled = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
     Close();   
        }

        private void button12_Click(object sender, EventArgs e)
        {
                  rowposition = 0;
                  this.ShowCurrentRecord();
                  if (textBox4.Text == "0") textBox4.Text = "";
                  button2.Enabled = true;
                  button3.Enabled = true;
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!(rowposition == vTable.Rows.Count - 1))
            {
                rowposition = rowposition + 1;

                this.ShowCurrentRecord();
                if (textBox4.Text == "0") textBox4.Text = "";
                button2.Enabled = true;
                button3.Enabled = true;
            }  
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (!(rowposition == 0))
            {
                rowposition = rowposition - 1;

                this.ShowCurrentRecord();
                if (textBox4.Text == "0") textBox4.Text = "";
                button2.Enabled = true;
                button3.Enabled = true;
            }
        }
        private void button10_Click(object sender, EventArgs e)
        {
            if (!(vTable.Rows.Count == 0))
            {
                rowposition = vTable.Rows.Count - 1;
                this.ShowCurrentRecord();
                if (textBox4.Text == "0") textBox4.Text = "";
                button2.Enabled = true;
                button3.Enabled = true;
            }
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[0];
        }

        private void Form91_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form80 f80 = new Form80();
            if (textBox1.Text.Length > 0)
                e.Cancel = !f80.ShowMe();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void button11_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox4_Leave(object sender, EventArgs e)
        {
           
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            Form93 f93 = new Form93();
            f93.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name from store
                              where name LIKE '%" + textBox4.Text + @"%' or code like '%" + textBox4.Text + @"%'";
            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f93.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"] });
            }
            vcon.Close();
        
        }

        private void textBox4_Leave_1(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            Form93 f93 = new Form93();
            if (!(textBox4.Text == ""))
                f93.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name from store
                              where name LIKE '%" + textBox4.Text + @"%' or code like '%" + textBox4.Text + @"%'";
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