using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;

using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form40 : Form
    {
        public Form40()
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
        }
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
        bool incalc = false;
        private void Form40_KeyDown(object sender, KeyEventArgs e)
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

        private void Form40_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);
            button2.Enabled = false;
            button3.Enabled = false;
            rowposition = vTable.Rows.Count - 1;
            Form38 f38 = new Form38();
            if (f38.checkBox13.Checked == false) Column0.Visible = false;
            if (f38.checkBox6.Checked == false) Column1.Visible = false;
            if (f38.checkBox12.Checked == false) Column2.Visible = false;
            if (f38.checkBox11.Checked == false) Column3.Visible = false;
            if (f38.checkBox23.Checked == false) Column4.Visible = false;
            if (f38.checkBox26.Checked == false) Column5.Visible = false;
            if (f38.checkBox24.Checked == false) Column6.Visible = false;
            if (f38.checkBox27.Checked == false) Column7.Visible = false;
            //حقول الحسم//
            if (f38.checkBox19.Checked == false) Column8.Visible = false;
            if (f38.checkBox18.Checked == false) Column9.Visible = false;
            if (f38.checkBox18.Checked == false && f38.checkBox19.Checked == false)
            {
                textBoxX5.Visible = false;
                label17.Visible = false;
            }
            //حقول الإضافة//
            if (f38.checkBox8.Checked == false) Column10.Visible = false;
            if (f38.checkBox7.Checked == false) Column11.Visible = false;
            if (f38.checkBox8.Checked == false && f38.checkBox7.Checked == false)
            {
                textBoxX4.Visible = false;
                label16.Visible = false;
            }
            if (f38.checkBox17.Checked == false) Column12.Visible = false;
            if (f38.checkBox28.Checked == false) Column13.Visible = false;
            if (f38.checkBox16.Checked == false) Column14.Visible = false;
            if (f38.checkBox4.Checked == false) Column15.Visible = false;
            if (f38.checkBox5.Checked == false) Column16.Visible = false;
            if (f38.checkBox14.Checked == false) Column17.Visible = false;
            if (f38.checkBox9.Checked == false) Column18.Visible = false;
            if (f38.checkBox10.Checked == false) Column19.Visible = false;
            if (f38.checkBox15.Checked == false) Column20.Visible = false;
            if (f38.checkBox30.Checked == false) Column21.Visible = false;
            if (f38.checkBox30.Checked == false) Column22.Visible = false;
            if (f38.checkBox30.Checked == false) Column23.Visible = false;
            if (f38.checkBox30.Checked == false) Column24.Visible = false;
            if (f38.checkBox31.Checked == false) Column25.Visible = false;
            if (f38.checkBox22.Checked == false) Column26.Visible = false;
            //القيمة المضافة//
            if (f38.checkBox3.Checked == false)
            {
                textBoxX7.Visible = false;
                textBoxX6.Visible = false;
                label18.Visible = false;
            }
            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }

            incalc = false;

        }

         private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;

            if (e.RowIndex > -1)
            {
                label21.Text = dataGridView1[0, e.RowIndex].FormattedValue.ToString();
                dataGridView1[1, e.RowIndex].Value = (Val(dataGridView1[1, e.RowIndex].Value));
                dataGridView1[2, e.RowIndex].Value = (Val(dataGridView1[2, e.RowIndex].Value));
                dataGridView1[8, e.RowIndex].Value = (Val(dataGridView1[8, e.RowIndex].Value));
                dataGridView1[10, e.RowIndex].Value = (Val(dataGridView1[10, e.RowIndex].Value));
                dataGridView1[25, e.RowIndex].Value = (Val(dataGridView1[25, e.RowIndex].Value));
                dataGridView1[14, e.RowIndex].Value = (Val(dataGridView1[14, e.RowIndex].Value));
                dataGridView1[16, e.RowIndex].Value = (Val(dataGridView1[16, e.RowIndex].Value));

                if (e.ColumnIndex == 3)

                    dataGridView1[2, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) / Val(dataGridView1[1, e.RowIndex].Value));
                else
                    dataGridView1[3, e.RowIndex].Value = (Val(dataGridView1[1, e.RowIndex].Value) * Val(dataGridView1[2, e.RowIndex].Value));

                if (e.ColumnIndex == 9)

                    dataGridView1[8, e.RowIndex].Value = (Val(dataGridView1[9, e.RowIndex].Value) / Val(dataGridView1[3, e.RowIndex].Value)) * 100;
                else

                    dataGridView1[9, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) * Val(dataGridView1[8, e.RowIndex].Value)) / 100;

                if (e.ColumnIndex == 11)

                    dataGridView1[10, e.RowIndex].Value = (Val(dataGridView1[11, e.RowIndex].Value) / Val(dataGridView1[3, e.RowIndex].Value)) * 100;
                else

                    dataGridView1[11, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) * Val(dataGridView1[10, e.RowIndex].Value)) / 100;

                dataGridView1[4, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) - Val(dataGridView1[9, e.RowIndex].Value) + Val(dataGridView1[11, e.RowIndex].Value));

                if (Column21.Visible == true)
                    if (Column22.Visible == true)
                        if (Column23.Visible == true)
                            if (Column24.Visible == true)

                                dataGridView1[1, e.RowIndex].Value = (Val(dataGridView1[21, e.RowIndex].Value) * Val(dataGridView1[22, e.RowIndex].Value) * Val(dataGridView1[23, e.RowIndex].Value) * Val(dataGridView1[24, e.RowIndex].Value));
                double dx1 = 0, dx2 = 0, dx3 = 0, dx4 = 0, dx5 = 0, dx6 = 0, dx7 = 0;

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx1 += Val(Rw.Cells[4].Value);

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx2 += Val(Rw.Cells[1].Value);
                label1.Text = ("الكميات : ") + dx2.ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx3 += Val(Rw.Cells[3].Value);
                textBoxX3.Text = dx3 + (".00").ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx4 += Val(Rw.Cells[9].Value);
                textBoxX5.Text = dx4 + (".00").ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx5 += Val(Rw.Cells[11].Value);
                textBoxX4.Text = dx5 + (".00").ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx6 += Val(Rw.Cells[4].Value);
                dx7 += Val(textBoxX1.Text);

                textBoxX2.Text = dx6 - dx7 + (".00").ToString();
            }
            incalc = false;
        }

         private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
         {
             if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                 foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                     Dgc.Value = null;
         }

         private void dataGridView1_SelectionChanged(object sender, EventArgs e)
         {
             vScrollBarAdv1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
         }

         private void button7_Click(object sender, EventArgs e)
         {
             Close();
         }

         private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
         {
             dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
         }

         private void Form40_Shown(object sender, EventArgs e)
         {
             vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
             InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
             textBox1.Focus();
             dateTimePicker1.Text = DateTime.Now.ToLongDateString();
             comboBox3.Text = " آجل";
             comboBox2.Text = "ليرة سورية";
         }

         private void button4_Click(object sender, EventArgs e)
         {
             if (textBox1.Text.Length == 0)
             {
                 toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
                 toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
                 textBox1.Focus();
             }
             else
                 if (textBox20.Text.Length == 0)
                 {
                     toolTip1.Show("يرجى ادخال اسم المستودع", textBox20);
                     toolTip1.Show("يرجى ادخال اسم المستودع", textBox20);
                     textBox20.Focus();
                 }
         }

         private void اضافةToolStripMenuItem_Click(object sender, EventArgs e)
         {
             if (textBox1.Text.Length == 0)
             {
                 toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
                 toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
                 textBox1.Focus();
             }
             else
                 if (textBox20.Text.Length == 0)
                 {
                     toolTip1.Show("يرجى ادخال اسم المستودع", textBox20);
                     toolTip1.Show("يرجى ادخال اسم المستودع", textBox20);
                     textBox20.Focus();
                 }
         }

         private void اغلاقToolStripMenuItem_Click(object sender, EventArgs e)
         {
             textBox10.Focus();
         }

         private void textBox1_Enter(object sender, EventArgs e)
         {
             
         }

         private void toolStripMenuItem1_Click(object sender, EventArgs e)
         {
            
         }

         private void toolStripMenuItem3_Click(object sender, EventArgs e)
         {
         }

         private void button3_Click(object sender, EventArgs e)
         {
             Form65 f65 = new Form65();
             f65.Show(this);
         }

         private void button2_Click(object sender, EventArgs e)
         {
             Form47 f47 = new Form47();
             f47.Show(this);
         }

         private void Form40_FormClosing(object sender, FormClosingEventArgs e)
         {
              Form76 f76 = new Form76();
             if (textBox1.Text.Length > 0)
                 e.Cancel = !f76.ShowMe();
         }

         private void textBox1_Leave(object sender, EventArgs e)
         {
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

         private void button10_Click(object sender, EventArgs e)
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

         private void button14_Click(object sender, EventArgs e)
         {
             rowposition = 0;
             this.ShowCurrentRecord();
             button2.Enabled = true;
             button3.Enabled = true;
         }

         private void button16_Click(object sender, EventArgs e)
         {

             if (!(rowposition == vTable.Rows.Count - 1))
             {
                 rowposition = rowposition + 1;
                 this.ShowCurrentRecord();
                 button2.Enabled = true;
                 button3.Enabled = true;
             }
         }

         private void button15_Click(object sender, EventArgs e)
         {
             if (!(rowposition == 0))
             {
                 rowposition = rowposition - 1;
                 this.ShowCurrentRecord();
                 button2.Enabled = true;
                 button3.Enabled = true;
             }
         }

         private void button13_Click(object sender, EventArgs e)
         {

             if (!(vTable.Rows.Count == 0))
             {
                 rowposition = vTable.Rows.Count - 1;
                 this.ShowCurrentRecord();
                 button2.Enabled = true;
                 button3.Enabled = true;

             }
         }

         private void button11_Click(object sender, EventArgs e)
         {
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

         private void textBox20_Leave(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             if (textBox20.Text.Length == 0) textBox20.Clear();
             else
             {
                 f90.Show(this);
                 SqlDataReader reader;
                 vcon.Open();
                 cmd.Connection = vcon;
                 cmd.CommandText = @" select code ,name from store
                              where name LIKE '%" + textBox20.Text + @"%' or code like '%" + textBox20.Text + @"%'";

                 reader = cmd.ExecuteReader();
                 while
                     (reader.Read())
                 {
                     f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"] });
                 }
                 vcon.Close();
             }
         }

         private void button8_Click(object sender, EventArgs e)
         {
             Form6 f6 = new Form6();
             f6.Show(this);
         }

         private void button1_Click(object sender, EventArgs e)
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

         private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
         {
             label21.Text = dataGridView1[0, e.RowIndex].FormattedValue.ToString();
         }

         private void button20_Click(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             f90.Show(this);
             SqlDataReader reader;
             vcon.Open();
             cmd.Connection = vcon;
             cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox18.Text + @"%' or code like '%" + textBox18.Text + @"%'";

             reader = cmd.ExecuteReader();
             while
                 (reader.Read())
             {
                 f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

             }
             vcon.Close();
         }

         private void button12_Click(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             f90.Show(this);
             SqlDataReader reader;
             vcon.Open();
             cmd.Connection = vcon;
             cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox19.Text + @"%' or code like '%" + textBox19.Text + @"%'";

             reader = cmd.ExecuteReader();
             while
                 (reader.Read())
             {
                 f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

             }
             vcon.Close();
         }

         private void button21_Click(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             f90.Show(this);
             SqlDataReader reader;
             vcon.Open();
             cmd.Connection = vcon;
             cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox21.Text + @"%' or code like '%" + textBox21.Text + @"%'";

             reader = cmd.ExecuteReader();
             while
                 (reader.Read())
             {
                 f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

             }
             vcon.Close();
         }

         private void button18_Click(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             f90.Show(this);
             SqlDataReader reader;
             vcon.Open();
             cmd.Connection = vcon;
             cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox13.Text + @"%' or code like '%" + textBox13.Text + @"%'";

             reader = cmd.ExecuteReader();
             while
                 (reader.Read())
             {
                 f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

             }
             vcon.Close();

         }

         private void button17_Click(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             f90.Show(this);
             SqlDataReader reader;
             vcon.Open();
             cmd.Connection = vcon;
             cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox11.Text + @"%' or code like '%" + textBox11.Text + @"%'";

             reader = cmd.ExecuteReader();
             while
                 (reader.Read())
             {
                 f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

             }
             vcon.Close();
         }

         private void textBox13_Leave(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             toolTip1.RemoveAll();
             if (textBox13.Text.Length == 0) textBox13.Clear();
             else
             {
                 f90.Show(this);
                 SqlDataReader reader;
                 vcon.Open();
                 cmd.Connection = vcon;
                 cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox13.Text + @"%' or code like '%" + textBox13.Text + @"%'";

                 reader = cmd.ExecuteReader();
                 while
                     (reader.Read())
                 {
                     f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                 }
                 vcon.Close();
             }
         }

         private void textBox11_Leave(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             toolTip1.RemoveAll();
             if (textBox11.Text.Length == 0) textBox11.Clear();
             else
             {
                 f90.Show(this);
                 SqlDataReader reader;
                 vcon.Open();
                 cmd.Connection = vcon;
                 cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox11.Text + @"%' or code like '%" + textBox11.Text + @"%'";

                 reader = cmd.ExecuteReader();
                 while
                     (reader.Read())
                 {
                     f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                 }
                 vcon.Close();
             }
         }

         private void textBox18_Leave(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             toolTip1.RemoveAll();
             if (textBox18.Text.Length == 0) textBox18.Clear();
             else
             {
                 f90.Show(this);
                 SqlDataReader reader;
                 vcon.Open();
                 cmd.Connection = vcon;
                 cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox18.Text + @"%' or code like '%" + textBox18.Text + @"%'";

                 reader = cmd.ExecuteReader();
                 while
                     (reader.Read())
                 {
                     f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                 }
                 vcon.Close();
             }
         }

         private void textBox19_Leave(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             toolTip1.RemoveAll();
             if (textBox19.Text.Length == 0) textBox19.Clear();
             else
             {
                 f90.Show(this);
                 SqlDataReader reader;
                 vcon.Open();
                 cmd.Connection = vcon;
                 cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox19.Text + @"%' or code like '%" + textBox19.Text + @"%'";

                 reader = cmd.ExecuteReader();
                 while
                     (reader.Read())
                 {
                     f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                 }
                 vcon.Close();
             }
         }

         private void textBoxX1_TextChanged(object sender, EventArgs e)
         {
             double dx6 = 0, dx7 = 0;

             foreach (DataGridViewRow Rw in dataGridView1.Rows)
                 dx6 += Val(Rw.Cells[4].Value);
             dx7 += Val(textBoxX1.Text);
             textBoxX2.Text = dx6 - dx7 + (".00").ToString();
         }

         private void textBoxX6_TextChanged(object sender, EventArgs e)
         {
             double dx8 = 0, dx9 = 0, dx10 = 0, dx11 = 0, dx12 = 0;
             {
                 dx8 += Val(textBoxX6.Text);
                 dx9 += Val(textBoxX2.Text);
                 dx10 = dx9 * dx8 / 100;
                 textBoxX7.Text = dx10 + (".00").ToString();
                 dx11 += Val(textBoxX7.Text);

                 dx12 += Val(textBoxX2.Text);

                 textBoxX2.Text = dx12 + dx11 + (".00").ToString();

             }
         }

         private void textBox21_Leave(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             toolTip1.RemoveAll();
             if (textBox21.Text.Length == 0) textBox21.Clear();
             else
             {
                 f90.Show(this);
                 SqlDataReader reader;
                 vcon.Open();
                 cmd.Connection = vcon;
                 cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox21.Text + @"%' or code like '%" + textBox21.Text + @"%'";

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
             Form102 f102 = new Form102();
             f102.Show(this);
         }

         private void textBox1_TextChanged(object sender, EventArgs e)
         {
             toolTip1.RemoveAll();
         }

         private void textBox1_Click(object sender, EventArgs e)
         {
             toolTip1.RemoveAll();
         }

         private void textBox20_TextChanged(object sender, EventArgs e)
         {
             toolTip1.RemoveAll();
         }

         private void textBox20_Click(object sender, EventArgs e)
         {
             toolTip1.RemoveAll();
         }

         private void button19_Click(object sender, EventArgs e)
         {
            Form90 f90 = new Form90();
            f90.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox12.Text + @"%' or code like '%" + textBox12.Text + @"%'";

            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

            }
            vcon.Close();

        
        }

         private void textBox12_Leave(object sender, EventArgs e)
         {
             Form90 f90 = new Form90();
             toolTip1.RemoveAll();
             if (textBox12.Text.Length == 0) textBox12.Clear();
             else
             {
                 f90.Show(this);
                 SqlDataReader reader;
                 vcon.Open();
                 cmd.Connection = vcon;
                 cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox12.Text + @"%' or code like '%" + textBox12.Text + @"%'";

                 reader = cmd.ExecuteReader();
                 while
                     (reader.Read())
                 {
                     f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                 }
                 vcon.Close();
             }
        
         }

         private void toolStripMenuItem7_Click_1(object sender, EventArgs e)
         {
            
         }

         private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
         {
             Form18 f18 = new Form18();
             f18.Show();
         }

         private void toolStripMenuItem3_Click_1(object sender, EventArgs e)
         {

             Form36 f36 = new Form36();
             f36.Show();
         }

         private void toolStripMenuItem13_Click(object sender, EventArgs e)
         {
             dataGridView1.Rows.Remove(dataGridView1.CurrentRow);

             double dx1 = 0, dx2 = 0, dx3 = 0, dx4 = 0, dx5 = 0, dx6 = 0, dx7 = 0;

             foreach (DataGridViewRow Rw in dataGridView1.Rows)
                 dx1 += Val(Rw.Cells[4].Value);

             foreach (DataGridViewRow Rw in dataGridView1.Rows)
                 dx2 += Val(Rw.Cells[1].Value);
             label1.Text = ("الكميات : ") + dx2.ToString();

             foreach (DataGridViewRow Rw in dataGridView1.Rows)
                 dx3 += Val(Rw.Cells[3].Value);
             textBoxX3.Text = dx3 + (".00").ToString();

             foreach (DataGridViewRow Rw in dataGridView1.Rows)
                 dx4 += Val(Rw.Cells[9].Value);
             textBoxX5.Text = dx4 + (".00").ToString();

             foreach (DataGridViewRow Rw in dataGridView1.Rows)
                 dx5 += Val(Rw.Cells[11].Value);
             textBoxX4.Text = dx5 + (".00").ToString();

             foreach (DataGridViewRow Rw in dataGridView1.Rows)
                 dx6 += Val(Rw.Cells[4].Value);
             dx7 += Val(textBoxX1.Text);

             textBoxX2.Text = dx6 - dx7 + (".00").ToString();
             textBoxX2.Text = dx1 + (".00").ToString();
         }

         private void toolStripMenuItem2_Click(object sender, EventArgs e)
         {
             Form113 f113 = new Form113();
             f113.Show();
         }
         }
    
      
    }

