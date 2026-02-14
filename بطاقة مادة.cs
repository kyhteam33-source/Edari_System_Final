using System;
using System.Data.SqlClient;
//
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form18 : Form
    {
        public Form18()
        {
            InitializeComponent();
        }

        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();
        int rowposition = 0;

        double Val(object Nmb)
        {
            try
            {
                return Convert.ToDouble(Nmb);
            }
            catch
            {
                return 0;
            }
        }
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
                textBox7.Text = "";
                textBox8.Text = "";
                textBox9.Text = "";
                textBox10.Text = "";
                textBox11.Text = "";
                textBox12.Text = "";
                textBox13.Text = "";
                textBox14.Text = "";
                textBox15.Text = "";
                textBox16.Text = "";
                textBox17.Text = "";
                textBox18.Text = "";
                textBox19.Text = "";
                textBox20.Text = "";
                textBox21.Text = "";
                textBox22.Text = "";
                textBox23.Text = "";
                textBox24.Text = "";
                textBox25.Text = "";
                textBox30.Text = "";
                comboBox1.Text ="";
                comboBox2.Text ="";
                comboBox3.Text ="";
                comboBox4.Text ="";
                comboBox5.Text = "";
                comboBox6.Text = "";
                comboBox7.Text = "";
                comboBox8.Text = "";
                comboBox9.Text = "";
                comboBox10.Text = "";
                comboBox11.Text = "";
                comboBox12.Text = "";
                comboBox13.Text = "";
                //radioButton1.Checked = false;

                return;
            }
            textBox1.Text = vTable.Rows[rowposition]["code"].ToString();
            textBox2.Text = vTable.Rows[rowposition]["name"].ToString();
            textBox3.Text = vTable.Rows[rowposition]["latin"].ToString();
            textBox4.Text = vTable.Rows[rowposition]["master"].ToString();
            textBox5.Text = vTable.Rows[rowposition]["datils"].ToString();
            textBox6.Text = vTable.Rows[rowposition]["path"].ToString();
            textBox7.Text = vTable.Rows[rowposition]["price1"].ToString();
            textBox8.Text = vTable.Rows[rowposition]["price2"].ToString();
            textBox9.Text = vTable.Rows[rowposition]["price3"].ToString();
            textBox10.Text = vTable.Rows[rowposition]["price4"].ToString();
            textBox11.Text = vTable.Rows[rowposition]["price5"].ToString();
            textBox12.Text = vTable.Rows[rowposition]["price6"].ToString();
            textBox13.Text = vTable.Rows[rowposition]["price7"].ToString();
            textBox14.Text = vTable.Rows[rowposition]["price8"].ToString();
            textBox15.Text = vTable.Rows[rowposition]["no"].ToString();
            textBox16.Text = vTable.Rows[rowposition]["barcode1"].ToString();
            textBox17.Text = vTable.Rows[rowposition]["eqal"].ToString();
            textBox18.Text = vTable.Rows[rowposition]["barcode2"].ToString();
            textBox19.Text = vTable.Rows[rowposition]["cval"].ToString();
            textBox20.Text = vTable.Rows[rowposition]["max"].ToString();
            textBox21.Text = vTable.Rows[rowposition]["min"].ToString();
            textBox22.Text = vTable.Rows[rowposition]["need"].ToString();
            textBox23.Text = vTable.Rows[rowposition]["balance"].ToString();
            textBox24.Text = vTable.Rows[rowposition]["free"].ToString();
            textBox25.Text = vTable.Rows[rowposition]["each"].ToString();
            textBox30.Text = vTable.Rows[rowposition]["num"].ToString();
            comboBox1.Text = vTable.Rows[rowposition]["size"].ToString();
            comboBox2.Text = vTable.Rows[rowposition]["sorce"].ToString();
            comboBox3.Text = vTable.Rows[rowposition]["find"].ToString();
            comboBox4.Text = vTable.Rows[rowposition]["made"].ToString();
            comboBox5.Text = vTable.Rows[rowposition]["color"].ToString();
            comboBox6.Text = vTable.Rows[rowposition]["type"].ToString();
            comboBox7.Text = vTable.Rows[rowposition]["contry"].ToString();
            comboBox8.Text = vTable.Rows[rowposition]["type2"].ToString();
            comboBox9.Text = vTable.Rows[rowposition]["unit1"].ToString();
            comboBox10.Text = vTable.Rows[rowposition]["unit2"].ToString();
            comboBox11.Text = vTable.Rows[rowposition]["ctype"].ToString();
            comboBox12.Text = vTable.Rows[rowposition]["typemt"].ToString();
            comboBox13.Text = vTable.Rows[rowposition]["typecost"].ToString();
            radioButton1.Text = vTable.Rows[rowposition]["defult"].ToString();
            // pictureBox1.Image = vTable.Rows[rowposition]["image"].ToString();
        }
        private void Form18_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
           
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DataRow drNewRow = vTable.NewRow();
            if (textBox1.Text == "") textBox1.Focus();
            drNewRow = vTable.Rows.Add();
            rowposition = vTable.Rows.Count - 1;
            this.ShowCurrentRecord();
            textBox1.Focus();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            double dx1 = 0, dx2 = 0;
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            // if (textBox2.Text == "") errorProvider1.SetError(textBox2, "الحقل فارغ يرجى إدخال اسم المادة");

            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المادة", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المادة", textBox1);
            else
            {
                if (textBox4.Text == "") toolTip2.Show("يرجى إدخال اسم المجموعة", textBox4);
                if (textBox4.Text == "") toolTip2.Show("يرجى إدخال اسم المجموعة", textBox4);

                else
                {
                    
                   dx1 += Val(textBox30.Text);
                   textBox30.Text = dx1 + 1.ToString();

                    
                    cmd.CommandText = @" insert into mt (code, name, latin, master,datils, 
path,price1,price2,price3, price4, price5, price6, price7, price8,barcode1,
eqal,barcode2,cval, max, min,need, balance,free,each,num,size, sorce, find, made,color, 
type, contry, type2,unit1,unit2,ctype,typemt,typecost,defult,image)
    
 Values
('" + textBox1.Text + @"'
,'" + textBox2.Text + @"'                        
,'" + textBox3.Text + @"'                                                
,'" + textBox4.Text + @"'
,'" + textBox5.Text + @"'
,'" + textBox6.Text + @"'
,'" + textBox7.Text + @"'
,'" + textBox8.Text + @"'
,'" + textBox9.Text + @"'
,'" + textBox10.Text + @"'
,'" + textBox11.Text + @"'
,'" + textBox12.Text + @"'
,'" + textBox13.Text + @"'
,'" + textBox14.Text + @"'
,'" + textBox16.Text + @"'
,'" + textBox17.Text + @"'
,'" + textBox18.Text + @"'
,'" + textBox19.Text + @"'
,'" + textBox20.Text + @"'
,'" + textBox21.Text + @"'
,'" + textBox22.Text + @"'
,'" + textBox23.Text + @"'
,'" + textBox24.Text + @"'
,'" + textBox25.Text + @"'
,'" + textBox30.Text + @"'
,'" + comboBox1.Text + @"'
,'" + comboBox2.Text + @"'
,'" + comboBox3.Text + @"'
,'" + comboBox4.Text + @"'
,'" + comboBox5.Text + @"'
,'" + comboBox6.Text + @"'
,'" + comboBox7.Text + @"'
,'" + comboBox8.Text + @"'
,'" + comboBox9.Text + @"'
,'" + comboBox10.Text + @"'
,'" + comboBox11.Text + @"'
,'" + comboBox12.Text + @"'
,'" + comboBox13.Text + @"'
,'" + radioButton1.Checked + @"'
,'" + pictureBox1.Image + @"')";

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
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }



        private void button10_Click(object sender, EventArgs e)
        {

        }



        private void btnSelectFile_Click(object sender, EventArgs e)
        {

            openFileDialog1.ShowDialog();
            if (!string.IsNullOrEmpty(this.textBox6.Text))
            {

                //}
                //if (ofd.ShowDialog(this) == DialogResult.OK)
                // {
                //   this.file.Text = ofd.FileName;
                // pictureBox1.Select();
                //}

            }
        }


        private void button7_Click(object sender, EventArgs e)
        {
            Close();
         
        }

        private void Form18_KeyDown(object sender, KeyEventArgs e)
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

        private void Form18_Load(object sender, EventArgs e)
        {
            comboBox11.Text = "ليرة سورية";
            comboBox12.Text = "مستودعية";
            comboBox13.Text = "تكلفة وسطي";
           // vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            //SqlDataAdapter vqry = new SqlDataAdapter("Select * From mt", vcon);
            //SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
          //  vqry.Fill(vTable);
          //  rowposition = vTable.Rows.Count - 1;
          //  vqry.Fill(vset);
          //  vTable = vset.Tables[0];
            button3.Enabled = false;
            button9.Enabled = false;
            dataGridView1.Rows.Add(1);

        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form50 f50 = new Form50();
            if (textBox1.Text == "") textBox1.Focus();
            else
                f50.Show(this);

            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

              if (!(vTable.Rows.Count == 0))
                if (!(textBox1.Text == ""))
                {
                    try
                    {
                        cmd.CommandText = " delete  from mt where no =" + textBox15.Text;
                        vcon.Open();
                        cmd.ExecuteNonQuery();
                        // rowposition = 0;
                        // this.ShowCurrentRecord();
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
            //Form61 f61 = new Form61();
            // f61.ShowDialog();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
                if (!(textBox1.Text == ""))
                {

                    cmd.CommandText = @" update mt set
                   
code = '" + textBox1.Text + @"',
name = '" + textBox2.Text + @"',
latin = '" + textBox3.Text + @"',   
master = '" + textBox4.Text + @"',
datils = '" + textBox5.Text + @"',
path = '" + textBox6.Text + @"',
price1 = '" + textBox7.Text + @"',
price2 = '" + textBox8.Text + @"',
price3 = '" + textBox9.Text + @"',
price4 = '" + textBox10.Text + @"',
price5= '" + textBox11.Text + @"',                        
price6= '" + textBox12.Text + @"',
price7= '" + textBox13.Text + @"',
price8= '" + textBox14.Text + @"',
barcode1= '" + textBox16.Text + @"',
eqal = '" + textBox17.Text + @"',                        
barcode2 = '" + textBox18.Text + @"',
cval = '" + textBox19.Text + @"', 
max = '" + textBox20.Text + @"',
min = '" + textBox21.Text + @"',
need = '" + textBox22.Text + @"',
balance = '" + textBox23.Text + @"',
free = '" + textBox24.Text + @"',
each = '" + textBox25.Text + @"',
num = '" + textBox30.Text + @"',
size= '" + comboBox1.Text + @"',
sorce= '" + comboBox2.Text + @"',
find= '" + comboBox3.Text + @"',
made = '" + comboBox4.Text + @"',
color = '" + comboBox5.Text + @"', 
type = '" + comboBox6.Text + @"', 
contry = '" + comboBox7.Text + @"', 
type2 = '" + comboBox8.Text + @"', 
unit1 = '" + comboBox9.Text + @"', 
unit2 = '" + comboBox10.Text + @"', 
ctype = '" + comboBox11.Text + @"', 
typemt = '" + comboBox12.Text + @"', 
typecost = '" + comboBox13.Text + @"', 
defult = '" + radioButton1.Checked + @"', 
image = '" + pictureBox1.Image + @"'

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
                      //  MessageBox.Show( "        تم تعديل البطاقة         ");
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "  حدث خطأ أثناء التعديل  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            textBox6.Text = openFileDialog1.FileName;
            pictureBox1.Image = Image.FromFile(textBox6.Text);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void حفظToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            // if (textBox2.Text == "") errorProvider1.SetError(textBox2, "الحقل فارغ يرجى إدخال اسم المادة");

            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المادة", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز المادة", textBox1);
            else
            {
                if (textBox4.Text == "") toolTip2.Show("يرجى إدخال اسم المجموعة", textBox4);
                if (textBox4.Text == "") toolTip2.Show("يرجى إدخال اسم المجموعة", textBox4);

                else
                {
                    cmd.CommandText = @" insert into mt (code, name, latin, master,datils, 
path,price1,price2,price3, price4, price5, price6, price7, price8,barcode1,
eqal,barcode2,cval, max, min,need, balance,free,each,num,size, sorce, find, made,color, 
type, contry, type2,unit1,unit2,ctype,typemt,typecost,defult,image)
    
 Values
('" + textBox1.Text + @"'
,'" + textBox2.Text + @"'                        
,'" + textBox3.Text + @"'                                                
,'" + textBox4.Text + @"'
,'" + textBox5.Text + @"'
,'" + textBox6.Text + @"'
,'" + textBox7.Text + @"'
,'" + textBox8.Text + @"'
,'" + textBox9.Text + @"'
,'" + textBox10.Text + @"'
,'" + textBox11.Text + @"'
,'" + textBox12.Text + @"'
,'" + textBox13.Text + @"'
,'" + textBox14.Text + @"'
,'" + textBox16.Text + @"'
,'" + textBox17.Text + @"'
,'" + textBox18.Text + @"'
,'" + textBox19.Text + @"'
,'" + textBox20.Text + @"'
,'" + textBox21.Text + @"'
,'" + textBox22.Text + @"'
,'" + textBox23.Text + @"'
,'" + textBox24.Text + @"'
,'" + textBox25.Text + @"'
,'" + textBox30.Text + @"'
,'" + comboBox1.Text + @"'
,'" + comboBox2.Text + @"'
,'" + comboBox3.Text + @"'
,'" + comboBox4.Text + @"'
,'" + comboBox5.Text + @"'
,'" + comboBox6.Text + @"'
,'" + comboBox7.Text + @"'
,'" + comboBox8.Text + @"'
,'" + comboBox9.Text + @"'
,'" + comboBox10.Text + @"'
,'" + comboBox11.Text + @"'
,'" + comboBox12.Text + @"'
,'" + comboBox13.Text + @"'
,'" + radioButton1.Checked + @"'
,'" + pictureBox1.Image + @"')";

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

        }

        private void بحثToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //idaccountBindingSource.Filter = "name like'%" + textBox4.Text + "%'";
            Form87 f87 = new Form87();
            f87.Show(this);

        }

        private void button1_Click(object sender, EventArgs e)
        {
                Form87 f87 = new Form87();
                f87.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from mt
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f87.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                    //box1.Items.Add( reader["name"].ToString());
                }
                vcon.Close();
            }
        private void button2_Click(object sender, EventArgs e)
        {
                Form88 f88 = new Form88();
                f88.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select * from gr 
                              where name LIKE '%" + textBox4.Text + "%' or code like '%" + textBox4.Text + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f88.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"] });
                    //box1.Items.Add( reader["name"].ToString());
                }
                vcon.Close();
            }
        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_Leave(object sender, EventArgs e)
        {
                Form88 f88 = new Form88();
                if (!(textBox4.Text == ""))
                f88.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select * from gr
                              where name like  '%" + textBox4.Text + "%' or code like '%" + textBox4.Text + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f88.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"] });
                }
                vcon.Close();
             }
        private void button12_Click_1(object sender, EventArgs e)
        {
            rowposition = 0;
            this.ShowCurrentRecord();
            if (textBox4.Text == "0") textBox4.Text = "";
            button3.Enabled = true;
            button9.Enabled = true;
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
         if (!(rowposition == vTable.Rows.Count - 1))
          {
              rowposition = rowposition + 1;

              this.ShowCurrentRecord();
              if (textBox4.Text == "0") textBox4.Text = "";
              button3.Enabled = true;
              button9.Enabled = true;
          }
            
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
               //vqry.Fill(vTable);

           if (!(rowposition == 0))
            {
                rowposition = rowposition - 1;

                this.ShowCurrentRecord();
                if (textBox4.Text == "0") textBox4.Text = "";
                button3.Enabled = true;
                button9.Enabled = true;
           }
        }

        private void button10_Click_2(object sender, EventArgs e)
        {
            if (!(vTable.Rows.Count == 0))
            {
                rowposition = vTable.Rows.Count - 1;
                this.ShowCurrentRecord();
                if (textBox4.Text == "0") textBox4.Text = "";
                button3.Enabled = true;
                button9.Enabled = true;
            }
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void Form18_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form78 f78 = new Form78();
            if (textBox1.Text.Length > 0)
                e.Cancel = !f78.ShowMe();
        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            Form87 f87 = new Form87();
            toolTip1.RemoveAll();
            if (textBox1.Text.Length == 0) textBox1.Clear();
            else
            {
                f87.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from mt
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f87.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
            }
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[0];
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
            f90.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox26.Text + @"%' or code like '%" + textBox26.Text + @"%'";

            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

            }
            vcon.Close();
        }

        private void textBox26_Leave(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
            
            if (textBox26.Text.Length == 0) textBox1.Clear();
            else
            {
                f90.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox26.Text + @"%' or code like '%" + textBox26.Text + @"%'";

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
}