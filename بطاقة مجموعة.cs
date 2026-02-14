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
    public partial class Form20 : Form
    {
        public Form20()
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
                textBox30.Text = "";

                return;
            }
            textBox1.Text = vTable.Rows[rowposition]["code"].ToString();
            textBox2.Text = vTable.Rows[rowposition]["name"].ToString();
            textBox3.Text = vTable.Rows[rowposition]["latin"].ToString();
            textBox4.Text = vTable.Rows[rowposition]["master"].ToString();
            textBox5.Text = vTable.Rows[rowposition]["notes"].ToString();
            textBox15.Text = vTable.Rows[rowposition]["no"].ToString();
            textBox30.Text = vTable.Rows[rowposition]["num"].ToString();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form20_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            textBox1.Focus();
        }

        private void Form20_KeyDown(object sender, KeyEventArgs e)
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
            Form53 f53 = new Form53();
            if (textBox1.Text == "") textBox1.Focus();
            else
            f53.ShowDialog();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
                if (!(textBox1.Text == ""))
                {
                    try
                    {
                        cmd.CommandText = " delete  from gr where no =" + textBox15.Text;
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

        private void button3_Click(object sender, EventArgs e)
        {
            //Form62 f62 = new Form62();
            //f62.ShowDialog();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
                if (!(textBox1.Text == ""))
                {

                    cmd.CommandText = @" update gr set
                   
code = '" + textBox1.Text + @"',
name = '" + textBox2.Text + @"',
latin = '" + textBox3.Text + @"',   
master = '" + textBox4.Text + @"',
notes = '" + textBox5.Text + @"'
num = '" + textBox30.Text + @"'
            where no = " + textBox15.Text;

                    vcon.Open();

                    cmd.ExecuteNonQuery();
                    DataRow drNewRow = vTable.NewRow();
                    try
                    {
                        drNewRow = vTable.Rows.Add();
                        rowposition = vTable.Rows.Count - 1;
                        this.ShowCurrentRecord();
                        vcon.Close();
                      //  MessageBox.Show(reff + "        تم تعديل البطاقة         ");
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
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المجموعة", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المجموعة", textBox1);
            else
            {
                if (!(textBox1.Text == ""))

                    if (textBox4.Text.Length == 0) textBox4.Text = "0";

                cmd.CommandText = @" insert into gr (code, name, latin, master,notes,num)
    
 Values
('" + textBox1.Text + @"'
,'" + textBox2.Text + @"'                        
,'" + textBox3.Text + @"'                                                
,'" + textBox4.Text + @"'
,'" + textBox5.Text + @"'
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

        private void Form20_Load(object sender, EventArgs e)
        {
           // SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            //SqlDataAdapter vqry = new SqlDataAdapter("Select * From gr", vcon);
            //sqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);

            //vqry.Fill(vTable);
           // vqry.Fill(vset);
           // vTable = vset.Tables[0];
            if (textBox1.Text == "") button2.Enabled = false;
            if (textBox1.Text == "") button3.Enabled = false;
            //rowposition = vTable.Rows.Count - 1;
            button2.Enabled = false;
            button3.Enabled = false;
        }
        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!(rowposition == 0))
            {
                rowposition = rowposition - 1;

                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (!(vTable.Rows.Count == 0))
            {
                rowposition = vTable.Rows.Count - 1;
                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;
            }
        }

        private void حفظToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;
            if (textBox1.Text == "0") textBox1.Text = "";
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المجموعة", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المجموعة", textBox1);
            else
            {
                if (!(textBox1.Text == ""))

                    if (textBox4.Text.Length == 0) textBox4.Text = "0";

                cmd.CommandText = @" insert into gr (code, name, latin, master,notes,num)
    
 Values
('" + textBox1.Text + @"'
,'" + textBox2.Text + @"'                        
,'" + textBox3.Text + @"'                                                
,'" + textBox4.Text + @"'
,'" + textBox5.Text + @"'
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

        private void button12_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void button12_Click_2(object sender, EventArgs e)
        {
            rowposition = 0;
            this.ShowCurrentRecord();
            if (textBox4.Text == "0") textBox4.Text = "";
            button2.Enabled = true;
            button3.Enabled = true; 
        }

        private void button5_Click_1(object sender, EventArgs e)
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
        private void button6_Click_1(object sender, EventArgs e)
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
        
        private void button10_Click_1(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button11_Click(object sender, EventArgs e)
        {
            
        }

        private void Form20_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form79 f79 = new Form79();
            if (textBox1.Text.Length > 0)
                e.Cancel = !f79.ShowMe();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox4_Leave(object sender, EventArgs e)
        {
          }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[0];
        }

        private void textBox4_Leave_1(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            Form88 f88 = new Form88();
            if (!(textBox4.Text == ""))
                f88.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name from gr
                              where name LIKE '%" + textBox4.Text + @"%' or code like '%" + textBox4.Text + @"%'";
            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f88.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"] });
            }
            vcon.Close();
        
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            Form88 f88 = new Form88();
            f88.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name from gr
                              where name LIKE '%" + textBox4.Text + @"%' or code like '%" + textBox4.Text + @"%'";
            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f88.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"] });
            }
            vcon.Close();
        }
        }
    }

