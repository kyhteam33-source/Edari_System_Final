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
    public partial class Form13 : Form
    {
        public Form13()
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
            textBox7.Text = "";
            textBox8.Text = "";
            textBox9.Text = "";
            textBox10.Text = "";
            textBox11.Text = "";
            textBoxX5.Text = "";
            textBoxX1.Text = "";
            textBoxX2.Text = "";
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
            textBox26.Text = "";
            textBox27.Text = "";
            textBox28.Text = "";
            textBox30.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";
            comboBox3.Text = "";
            comboBox4.Text = "";
            comboBox5.Text = "";
            radioButton1.Text = "";
            radioButton2.Text = "";
            radioButton3.Text = "";
            
            
                
            return;
            }
            textBox1.Text = vTable.Rows[rowposition]["code"].ToString();
            textBox2.Text = vTable.Rows[rowposition]["name"].ToString();
            textBox3.Text = vTable.Rows[rowposition]["latin"].ToString();
            textBox4.Text = vTable.Rows[rowposition]["notes"].ToString();
            textBox5.Text = vTable.Rows[rowposition]["tel"].ToString();
            textBox6.Text = vTable.Rows[rowposition]["mail"].ToString();
            textBox7.Text = vTable.Rows[rowposition]["master"].ToString();
            textBox8.Text = vTable.Rows[rowposition]["final"].ToString();
            textBox9.Text = vTable.Rows[rowposition]["adress"].ToString();
            textBox10.Text = vTable.Rows[rowposition]["Max"].ToString();
            textBox11.Text = vTable.Rows[rowposition]["CVal"].ToString();
            textBoxX5.Text = vTable.Rows[rowposition]["Debit"]+(".00").ToString();
            textBoxX1.Text = vTable.Rows[rowposition]["credit"]+(".00").ToString();
            textBoxX2.Text = vTable.Rows[rowposition]["balance"] + (".00").ToString();
            textBox15.Text = vTable.Rows[rowposition]["no"].ToString();
            textBox16.Text = vTable.Rows[rowposition]["tel1"].ToString();
            textBox17.Text = vTable.Rows[rowposition]["tel2"].ToString();
            textBox18.Text = vTable.Rows[rowposition]["mobile"].ToString();
            textBox19.Text = vTable.Rows[rowposition]["fax"].ToString();
            textBox20.Text = vTable.Rows[rowposition]["telex"].ToString();
            textBox21.Text = vTable.Rows[rowposition]["mail2"].ToString();
            textBox22.Text = vTable.Rows[rowposition]["plase"].ToString();
            textBox23.Text = vTable.Rows[rowposition]["street"].ToString();
            textBox24.Text = vTable.Rows[rowposition]["boxcod"].ToString();
            textBox25.Text = vTable.Rows[rowposition]["box"].ToString();
            textBox26.Text = vTable.Rows[rowposition]["work"].ToString();
            textBox27.Text = vTable.Rows[rowposition]["datils"].ToString();
            textBox28.Text = vTable.Rows[rowposition]["path"].ToString();
            textBox30.Text = vTable.Rows[rowposition]["path"].ToString();
            comboBox1.Text = vTable.Rows[rowposition]["Type"].ToString();
            comboBox2.Text = vTable.Rows[rowposition]["Ctype"].ToString();
            comboBox3.Text = vTable.Rows[rowposition]["price"].ToString();
            comboBox4.Text = vTable.Rows[rowposition]["contry"].ToString();
            comboBox5.Text = vTable.Rows[rowposition]["city"].ToString();
            radioButton1.Checked.Equals(vTable.Rows[rowposition]["dep"].ToString());
            radioButton2.Checked.Equals(vTable.Rows[rowposition]["cre"].ToString());
            radioButton3.Checked.Equals(vTable.Rows[rowposition]["decr"].ToString());
            
           // pictureBox1.Image = vTable.Rows[rowposition]["image"].ToString();
        }
            private void button7_Click(object sender, EventArgs e)
        {           
            Close();
        }
           
        private void Form13_Shown(object sender, EventArgs e)
        {
        InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
                
        }
        private void button8_Click(object sender, EventArgs e)
        {
            DataRow drNewRow = vTable.NewRow();
            if (textBox1.Text == "") textBox1.Focus();
            else
            {
                drNewRow = vTable.Rows.Add();
                rowposition = vTable.Rows.Count - 1;
                this.ShowCurrentRecord();
            }
            
            button3.Enabled = false;
            button9.Enabled = false;
        }
        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) textBox1.Focus();
            else
            {
                if (textBox8.Text == "") toolTip2.Show("يرجى تحديد الحساب الختامي", textBox8);
                if (textBox8.Text == "") toolTip2.Show("يرجى تحديد الحساب الختامي", textBox8);
                if (textBox8.Text.Length == 0) textBox8.Focus();


                else
                {
                    if (textBox7.Text.Length == 0) textBox7.Text = "0";
                    if (!(textBox8.Text == ""))

                        cmd.CommandText = @" insert into acc (Code, Name,Latin, Notes,tel, mail, master
,final,adress,Max,CVal,Debit, Credit,balance,tel1,tel2,mobile,fax,telex,mail2,plase
,street,boxcod,box,work,datils, path,num,Type,Ctype,price,contry
,city,dep, cre, decr,image) Values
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
,'" + textBoxX5.Text + @"'
,'" + textBoxX1.Text + @"'
,'" + textBoxX2.Text + @"'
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
,'" + textBox26.Text + @"'
,'" + textBox27.Text + @"'
,'" + textBox28.Text + @"'
,'" + textBox30.Text + @"'
,'" + comboBox1.Text + @"'
,'" + comboBox2.Text + @"'
,'" + comboBox3.Text + @"'
,'" + comboBox4.Text + @"'
,'" + comboBox5.Text + @"'
,'" + radioButton1.Checked + @"'
,'" + radioButton2.Checked + @"'
,'" + radioButton3.Checked + @"'
,'" + pictureBox1.Image + @"')";

                    vcon.Open();
                    cmd.ExecuteNonQuery();
                    DataRow drNewRow = vTable.NewRow();
                    try
                    {
                        //vqry.Fill(vTable);
                        drNewRow = vTable.Rows.Add();
                        rowposition = vTable.Rows.Count - 1;
                        this.ShowCurrentRecord();
                        vcon.Close();
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "        حدث خطأ أثناء الإضافة       ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
         private void btnSelectFile_Click(object sender, EventArgs e)
        {
        openFileDialog1.ShowDialog();
        }
        private void Form13_Load(object sender, EventArgs e)
         {
                        string connectionString = "Server=localhost\\SMS;Database=data;Integrated Security=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
                connection.Open();

            this.accTableAdapter.Fill(this.dataDataSet1.acc);

            
            // vqry.Fill(vTable);
             rowposition = vTable.Rows.Count - 1;
             textBox1.Focus();
             comboBox1.Text = "عادي";
             comboBox2.Text = "ليرة سورية";
             comboBox3.Text = "جملة";
             comboBox4.Text = "سوريا";
             comboBox5.Text = "دمشق";
             button3.Enabled = false;
             button9.Enabled = false;
                {
                }
            }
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

         private void button3_Click(object sender, EventArgs e)
         {
             SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
             SqlCommand cmd = new SqlCommand();
             cmd.Connection = vcon;
            // Form57 f57 = new Form57();
            // f57.Show(this);
         
            if (!(vTable.Rows.Count == 0))
            {
           if (textBox7.Text == "") textBox7.Text = "0";
           cmd.CommandText = @" update acc set
                   
code = '" + textBox1.Text + @"',
name = '" + textBox2.Text + @"',
latin = '" + textBox3.Text + @"', 
notes = '" + textBox4.Text + @"',
tel = '" + textBox5.Text + @"',
mail = '" + textBox6.Text + @"',
master = '" + textBox7.Text + @"',
final = '" + textBox8.Text + @"',
adress = '" + textBox9.Text + @"',
max = '" + textBox10.Text + @"',
CVal= '" + textBox11.Text + @"',
debit= '" + textBoxX5.Text + @"',
credit= '" + textBoxX1.Text + @"',
balance= '" + textBoxX2.Text + @"',
tel1= '" + textBox16.Text + @"',
tel2 = '" + textBox17.Text + @"',
mobile = '" + textBox18.Text + @"',
fax = '" + textBox19.Text + @"', 
telex = '" + textBox20.Text + @"',
mail2 = '" + textBox21.Text + @"',
plase = '" + textBox22.Text + @"',
street = '" + textBox23.Text + @"',
boxcod = '" + textBox24.Text + @"',
box = '" + textBox25.Text + @"',
work = '" + textBox26.Text + @"',
datils= '" + textBox27.Text + @"',
path= '" + textBox28.Text + @"',
num= '" + textBox30.Text + @"',
type= '" + comboBox1.Text + @"',
ctype= '" + comboBox2.Text + @"',
price= '" + comboBox3.Text + @"',
contry = '" + comboBox4.Text + @"',
city = '" + comboBox5.Text + @"', 
dep = '" + radioButton1.Checked + @"', 
cre = '" + radioButton2.Checked + @"', 
decr = '" + radioButton3.Checked + @"', 
image = '" + pictureBox1.Image + @"'

where no = " + textBox15.Text;
                               
                vcon.Open();          
               
             cmd.ExecuteNonQuery();
                DataRow drNewRow = vTable.NewRow();
                try
                {
//                    vqry.Fill(vTable);
                    drNewRow = vTable.Rows.Add();
                    rowposition = vTable.Rows.Count - 1;
                    this.ShowCurrentRecord();
                    vcon.Close(); 
            
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "       حدث خطأ أثناء التعديل        ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
               }
        }


         private void button9_Click(object sender, EventArgs e)
         {
             Form38 f38 = new Form38();
             Form45 f45 = new Form45();

             if (textBox1.Text == "") textBox1.Focus();
             else
                 if (f38.checkBox2.Checked == true) f45.Show(this);

                 else
                 {
                     SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
                     SqlCommand cmd = new SqlCommand();
                     cmd.Connection = vcon;

                     if (!(vTable.Rows.Count == 0))
                         if (!(textBox1.Text == ""))
                         {
                             try
                             {
                                 cmd.CommandText = " delete  from acc where no = " + textBox15.Text;
                                 vcon.Open();
                                 cmd.ExecuteNonQuery();
                                 vcon.Close();
                             }
                             catch (Exception exp)
                             {
                                 MessageBox.Show(exp.Message, "       حدث خطأ أثناء الحذف        ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                             }
                         }
                 }
         }
        private void button1_Click(object sender, EventArgs e)
        {
                Form90 f90 = new Form90();
                f90.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

                }
                vcon.Close();
            }
         //string vSql = "";
            //vSql = @" select * from acc
           //           where code LIKE '%" + textBox1.Text + "%'";
            //try
           // {
             //  SqlDataAdapter vQry = new SqlDataAdapter(vSql, vcon);
               
               //vQry.Fill(vTable);
               //ShowCurrentRecord();
          //   }
        //    catch (Exception exp)
          //  {
            //    MessageBox.Show(exp.Message, "Error Add", MessageBoxButtons.OK, MessageBoxIcon.Error);
         //   } 

          

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void حفظToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;


            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) textBox1.Focus();      
            else
            {
                if (textBox8.Text == "") toolTip2.Show("يرجى تحديد الحساب الختامي", textBox8);
                if (textBox8.Text == "") toolTip2.Show("يرجى تحديد الحساب الختامي", textBox8);
                if (textBox8.Text.Length == 0) textBox8.Focus();
                else
                {
                    if (textBox7.Text.Length == 0) textBox7.Text = "0";
                    if (!(textBox8.Text == ""))

                        cmd.CommandText = @" insert into acc (Code, Name,Latin, Notes,tel, mail, master
,final,adress,Max,CVal,Debit, Credit,balance,tel1,tel2,mobile,fax,telex,mail2,plase
,street,boxcod,box,work,datils, path,num,Type,Ctype,price,contry
,city,dep, cre, decr,image) Values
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
,'" + textBoxX5.Text + @"'
,'" + textBoxX1.Text + @"'
,'" + textBoxX2.Text + @"'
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
,'" + textBox26.Text + @"'
,'" + textBox27.Text + @"'
,'" + textBox28.Text + @"'
,'" + textBox30.Text + @"'
,'" + comboBox1.Text + @"'
,'" + comboBox2.Text + @"'
,'" + comboBox3.Text + @"'
,'" + comboBox4.Text + @"'
,'" + comboBox5.Text + @"'
,'" + radioButton1.Checked + @"'
,'" + radioButton2.Checked + @"'
,'" + radioButton3.Checked + @"'
,'" + pictureBox1.Image + @"')";

                    vcon.Open();
                    cmd.ExecuteNonQuery();
                    DataRow drNewRow = vTable.NewRow();
                    try
                    {
                        //vqry.Fill(vTable);
                        drNewRow = vTable.Rows.Add();
                        rowposition = vTable.Rows.Count - 1;
                        this.ShowCurrentRecord();
                        vcon.Close();
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "        حدث خطأ أثناء الإضافة       ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void بحثToolStripMenuItem_Click(object sender, EventArgs e)
        {
                Form90 f90 = new Form90();
                f90.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
            }
       
            //idaccountBindingSource.Filter = "name like'%" + textBox4.Text + "%'";

        private void button5_Click(object sender, EventArgs e)
        {
                    
        }
        private void button5_Click_1(object sender, EventArgs e)
        {
                
          if (!(rowposition == vTable.Rows.Count - 1))
          {
              rowposition = rowposition + 1;

              this.ShowCurrentRecord();
              if (textBox7.Text == "0") textBox7.Text = "";
              button3.Enabled = true;
              button9.Enabled = true;
          }
                   
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (!(rowposition == 0))
            {
                rowposition = rowposition - 1;

                this.ShowCurrentRecord();
                if (textBox7.Text == "0") textBox7.Text = "";
                button3.Enabled = true;
                button9.Enabled = true;
            }
          
         }
        private void button12_Click(object sender, EventArgs e)
        {
            rowposition = 0;
            this.ShowCurrentRecord();
            if (textBox7.Text == "0") textBox7.Text = "";
            button3.Enabled = true;
            button9.Enabled = true;
        }
        

        private void button10_Click_1(object sender, EventArgs e)
        {
            if (!(vTable.Rows.Count == 0))
            {
                rowposition = vTable.Rows.Count - 1;
                this.ShowCurrentRecord();
                if (textBox7.Text == "0") textBox7.Text = "";
                button3.Enabled = true;
                button9.Enabled = true;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form86 f86 = new Form86();
            f86.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox7.Text + @"%' or code like '%" + textBox7.Text + @"%'";

            reader = cmd.ExecuteReader();
            while
                (reader.Read())
                
            {
            f86.dataGridViewX1.Rows.Add(new object[]{reader["code"],reader["name"],reader["balance"]});
            //box1.Items.Add( reader["name"].ToString());
           // this.ShowCurrentRecord();
            }
            vcon.Close();
            }

        private void textBox7_Leave(object sender, EventArgs e)
        {
            Form86 f86 = new Form86();
            if (textBox7.Text.Length == 0) textBox7.Clear();
            else
            {
                f86.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox7.Text + @"%' or code like '%" + textBox7.Text + @"%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f86.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                    //box1.Items.Add( reader["name"].ToString());
                   // this.ShowCurrentRecord();
                }
                vcon.Close();
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            //      if (textBox1.Text == "") textBox1.Clear();
            //    else
            //  OpenTable1(" where Code LIKE '%" + textBox1.Text + "%'");

            Form90 f90 = new Form90();
            toolTip1.RemoveAll();
            if (textBox1.Text.Length == 0) textBox1.Clear();
            else
            {
                f90.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
            }
        }    
        public void OpenTable1(string where)
        {
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlDataAdapter vqry = new SqlDataAdapter();
            
            string sql = "Select * From acc ";
           
            if (where != "")
            {
                sql += " " + where;
            }
            //      MessageBox.Show(sql);
            vqry = new SqlDataAdapter(sql, vcon);

            vTable = new DataTable();
         //  vqry.Fill(vset, "acc");
            vqry.Fill(vTable);

            rowposition = 0;
        
            textBox1.Text = vTable.Rows[rowposition]["code"].ToString();
            textBox2.Text = vTable.Rows[rowposition]["name"].ToString();
            textBox3.Text = vTable.Rows[rowposition]["latin"].ToString();
            textBox4.Text = vTable.Rows[rowposition]["notes"].ToString();
            textBox5.Text = vTable.Rows[rowposition]["tel"].ToString();
            textBox6.Text = vTable.Rows[rowposition]["mail"].ToString();
            textBox7.Text = vTable.Rows[rowposition]["master"].ToString();
            textBox8.Text = vTable.Rows[rowposition]["final"].ToString();
            textBox9.Text = vTable.Rows[rowposition]["adress"].ToString();
            textBox10.Text = vTable.Rows[rowposition]["Max"].ToString();
            textBox11.Text = vTable.Rows[rowposition]["CVal"].ToString();
            textBoxX5.Text = vTable.Rows[rowposition]["Debit"].ToString();
            textBoxX1.Text = vTable.Rows[rowposition]["credit"].ToString();
            textBoxX2.Text = vTable.Rows[rowposition]["balance"].ToString();
            textBox15.Text = vTable.Rows[rowposition]["no"].ToString();
            textBox16.Text = vTable.Rows[rowposition]["tel1"].ToString();
            textBox17.Text = vTable.Rows[rowposition]["tel2"].ToString();
            textBox18.Text = vTable.Rows[rowposition]["mobile"].ToString();
            textBox19.Text = vTable.Rows[rowposition]["fax"].ToString();
            textBox20.Text = vTable.Rows[rowposition]["telex"].ToString();
            textBox21.Text = vTable.Rows[rowposition]["mail2"].ToString();
            textBox22.Text = vTable.Rows[rowposition]["plase"].ToString();
            textBox23.Text = vTable.Rows[rowposition]["street"].ToString();
            textBox24.Text = vTable.Rows[rowposition]["boxcod"].ToString();
            textBox25.Text = vTable.Rows[rowposition]["box"].ToString();
            textBox26.Text = vTable.Rows[rowposition]["work"].ToString();
            textBox27.Text = vTable.Rows[rowposition]["datils"].ToString();
            textBox28.Text = vTable.Rows[rowposition]["path"].ToString();
            textBox30.Text = vTable.Rows[rowposition]["num"].ToString();
            comboBox1.Text = vTable.Rows[rowposition]["Type"].ToString();
            comboBox2.Text = vTable.Rows[rowposition]["Ctype"].ToString();
            comboBox3.Text = vTable.Rows[rowposition]["price"].ToString();
            comboBox4.Text = vTable.Rows[rowposition]["contry"].ToString();
            comboBox5.Text = vTable.Rows[rowposition]["city"].ToString();
            radioButton1.Text = vTable.Rows[rowposition]["dep"].ToString();
            radioButton2.Text = vTable.Rows[rowposition]["cre"].ToString();
            radioButton3.Text = vTable.Rows[rowposition]["decr"].ToString();
            // pictureBox1.Image = vTable.Rows[rowposition]["image"].ToString();
          
           this.ShowCurrentRecord();
        }

        
        private void textBox8_Leave(object sender, EventArgs e)
        {
            if (textBox8.Text.Length == 0) textBox8.Clear();
            else
            {
                Form89 f89 = new Form89();
                f89.Show(this);
                SqlDataReader reader;
                vcon.Open();
                if (textBox8.Text.Length == 0)
                {
                    cmd.Connection = vcon;
                    cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%المتاجرة" + textBox8.Text + "%' or name LIKE '%الميزانية" + textBox8.Text + "%'or name LIKE '%الارباح والخسائر" + textBox8.Text + "%'or name LIKE '%التشغيل" + textBox8.Text + "%'";
                }
                else
                {
                    cmd.Connection = vcon;
                    cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox8.Text + @"%' or code like '%" + textBox8.Text + @"%'";
                }
                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f89.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                    //box1.Items.Add( reader["name"].ToString());
                }
                vcon.Close();
            }
        }
                
        private void openFileDialog1_FileOk_1(object sender, CancelEventArgs e)
        {
            textBox28.Text = openFileDialog1.FileName;
            pictureBox1.Image = Image.FromFile(textBox28.Text);
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox7_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void textBox7_Enter(object sender, EventArgs e)
        {

           // textBox8.Text = "ختامية";
           // textBox8.ForeColor = Color.Gray;
            
        }

        private void textBox8_Enter(object sender, EventArgs e)
        {
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form89 f89 = new Form89();
            f89.Show(this);
            SqlDataReader reader;
            vcon.Open();
            if (textBox8.Text.Length == 0)
            {
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%المتاجرة" + textBox8.Text + "%' or name LIKE '%الميزانية" + textBox8.Text + "%'or name LIKE '%الارباح والخسائر" + textBox8.Text + "%'or name LIKE '%التشغيل" + textBox8.Text + "%'";
            }
            else
            {
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox8.Text + @"%' or code like '%" + textBox8.Text + @"%'";
            }
                reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f89.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                //box1.Items.Add( reader["name"].ToString());
            }
            vcon.Close();
        }
        private void textBox7_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
           
        }

        private void button2_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void textBox9_FontChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_Enter(object sender, EventArgs e)
        {
        }

        private void textBox5_Enter(object sender, EventArgs e)
        {

        }

        private void textBox6_Enter(object sender, EventArgs e)
        {
        }

        private void textBox4_Enter(object sender, EventArgs e)
        {
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[0];

        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
                     
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox7_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void Form13_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form82 f82 = new Form82();
            if (textBox1.Text.Length > 0)
                e.Cancel = !f82.ShowMe();

        }
        private void textBox7_Validated(object sender, EventArgs e)
        {
            
            
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void Form13_Leave(object sender, EventArgs e)
        {
            
        }

        private void textBox8_Click(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
            f90.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox14.Text + @"%' or code like '%" + textBox14.Text + @"%'";

            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

            }
            vcon.Close();
        }

        private void textBox14_Leave(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
           
            if (textBox14.Text.Length == 0) textBox1.Clear();
            else
            {
                f90.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox14.Text + @"%' or code like '%" + textBox14.Text + @"%'";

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
