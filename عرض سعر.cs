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
    public partial class Form29 : Form
    {
        public Form29()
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
        private void Form29_Load(object sender, EventArgs e)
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
           
            //حقول الإضافة//
            if (f38.checkBox8.Checked == false) Column10.Visible = false;
            if (f38.checkBox7.Checked == false) Column11.Visible = false;
           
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
          
            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }

            incalc = false;
        }
          private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;

        }

        private void Form29_Shown(object sender, EventArgs e)
          {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];           
            textBox1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
            comboBox2.Text = "ليرة سورية";
            comboBox1.Text = "الجملة";
            
        }

        private void Form29_KeyDown(object sender, KeyEventArgs e)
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

        private void button5_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }
   
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
        }
        private void textBox7_TextChanged(object sender, EventArgs e)
        {
           
        }
        void SetRes()
        {
            if ((textBoxX1.Text.Length > 0) && (textBoxX3.Text.Length > 0) && (textBox9.Text.Length > 0) && (textBox10.Text.Length > 0) && (textBox11.Text.Length > 0))
                textBoxX2.Text = (Val(textBox9.Text) + Val(textBox10.Text) + Val(textBox11.Text) + Val(textBoxX3.Text) - Val(textBoxX1.Text)).ToString();
        }
        

        private void textBox7_KeyDown(object sender, KeyEventArgs e)
        {
            SetRes();
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            SetRes();
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {
            SetRes();
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            SetRes();
        }

        private void textBox7_Leave(object sender, EventArgs e)
        {
            SetRes();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form50 f50 = new Form50();
            f50.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form63 f63 = new Form63();
            f63.ShowDialog();

        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void Form29_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form70 f70 = new Form70();
            if (textBox1.Text.Length > 0)
                e.Cancel = !f70.ShowMe();
        }

        private void dataGridView1_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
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
                double dx2 = 0, dx3 = 0,dx6 = 0, dx7 = 0;

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx2 += Val(Rw.Cells[2].Value);
                textBoxX4.Text = dx2.ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx2 += Val(Rw.Cells[1].Value);
                label1.Text = ("الكميات : ") + dx2.ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx3 += Val(Rw.Cells[3].Value);
                textBoxX3.Text = dx3 + (".00").ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx6 += Val(Rw.Cells[4].Value);
                dx7 += Val(textBoxX1.Text);

                textBoxX2.Text = dx6 - dx7 + (".00").ToString();
            }
            incalc = false;
        }

        private void dataGridView1_KeyDown_1(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
        }

        private void dataGridView1_SelectionChanged_1(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            rowposition = 0;
            this.ShowCurrentRecord();
            button2.Enabled = true;
            button3.Enabled = true;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (!(rowposition == vTable.Rows.Count - 1))
            {
                rowposition = rowposition + 1;
                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (!(rowposition == 0))
            {
                rowposition = rowposition - 1;
                this.ShowCurrentRecord();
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
                button2.Enabled = true;
                button3.Enabled = true;

            }

        }

        private void button8_Click(object sender, EventArgs e)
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

        private void button11_Click(object sender, EventArgs e)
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

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {
            SetRes();
        }

        private void textBoxX1_Leave(object sender, EventArgs e)
        {
            SetRes();
        }

        private void textBoxX1_KeyDown(object sender, KeyEventArgs e)
        {
            SetRes();
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {
            SetRes();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form94 f94 = new Form94();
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
             else
                    if (textBoxX4.Text == "")
            {
                f94.label5.Text = "الجدول فارغ لا يوجد ما يمكن تخزينه";
                f94.Show(this);
            }
              
        }

        private void حفظToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form94 f94 = new Form94();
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
                else
                    if (textBoxX4.Text == "")
                    {
                        f94.label5.Text = "الجدول فارغ لا يوجد ما يمكن تخزينه";
                        f94.Show(this);
                    }
        }

         private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            label21.Text = dataGridView1[0, e.RowIndex].FormattedValue.ToString();
        }

       

        private void textBox1_Click(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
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

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            f18.Show();
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            Form36 f36 = new Form36();
            f36.Show();
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            Form110 f110 = new Form110();
            f110.Show();
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            double dx2 = 0, dx3 = 0, dx6 = 0, dx7 = 0;

            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx2 += Val(Rw.Cells[2].Value);
            textBoxX4.Text = dx2.ToString();

            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx2 += Val(Rw.Cells[1].Value);
            label1.Text = ("الكميات : ") + dx2.ToString();

            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx3 += Val(Rw.Cells[3].Value);
            textBoxX3.Text = dx3 + (".00").ToString();

            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx6 += Val(Rw.Cells[4].Value);
            dx7 += Val(textBoxX1.Text);

            textBoxX2.Text = dx6 - dx7 + (".00").ToString();
        }
   }
}


