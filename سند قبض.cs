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
    public partial class Form7 : Form
    {
        public Form7()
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
        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }
   
        private void Form7_Load(object sender, EventArgs e)
        {
            
            dataGridView1.RowCount = (1000);
            button2.Enabled = false;
            button3.Enabled = false;
            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;
         }

        private void Form7_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            textBox1.Focus();
            comboBox1.Text = "ليرة سورية";
            textBox2.Text = "1.0000";
            dataGridView1.ClearSelection();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

     
        private void Form7_KeyDown(object sender, KeyEventArgs e)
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
        bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;
            if (e.RowIndex > -1)
            {
                dataGridView1[0, e.RowIndex].Value = (Val(dataGridView1[0, e.RowIndex].Value));

                double x1 = 0 ;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                textBoxX2.Text = x1 + (".00").ToString();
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

        private void حفظToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form94 f94 = new Form94();
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) textBox1.Focus();
            else
                if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00")
                {
                    f94.label5.Text = "الجدول فارغ لا يوجد ما يمكن تخزينه.";
                    f94.Show(this);
                }

                else
                {
                    SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = vcon;

                    cmd.CommandText = @" insert into rec (date,cr,eq,notes,t1,t2,t3,t4,
                           num,cre,name,b1,balance1,balance2) Values

('" + dateTimePicker1.Text + @"'
,'" + comboBox1.Text + @"'                        
,'" + textBox1.Text + @"'                                                
,'" + textBox2.Text + @"'
,'" + textBox3.Text + @"'

,'" + textBoxX1.Text + @"'
,'" + textBoxX2.Text + @"'
,'" + textBoxX3.Text + @"'
,'" + textBoxX4.Text + @"'
,'" + textBox10.Text + @"'
,'" + @Column1 + @"'
,'" + @Column2 + @"'
,'" + @Column3 + @"')";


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
                        MessageBox.Show(exp.Message, "        حدث خطأ أثناء الإضافة       ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Form94 f94 =new Form94();
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال رمز الحساب", textBox1);
            if (textBox1.Text.Length == 0) textBox1.Focus();
            else
                if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00")
            {
            f94.label5.Text = "الجدول فارغ لا يوجد ما يمكن تخزينه";
            f94.Show(this);
            }
        
            else

            {
                SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = vcon;

                cmd.CommandText = @" insert into rec (date,cr,eq,notes,t1,t2,t3,t4,
                           num,cre,name,b1,balance1,balance2) Values

('" + dateTimePicker1.Text + @"'
,'" + comboBox1.Text + @"'                        
,'" + textBox1.Text + @"'                                                
,'" + textBox2.Text + @"'
,'" + textBox3.Text + @"'

,'" + textBoxX1.Text + @"'
,'" + textBoxX2.Text + @"'
,'" + textBoxX3.Text + @"'
,'" + textBoxX4.Text + @"'
,'" + textBox10.Text + @"'
,'" + @Column1 + @"'
,'" + @Column2 + @"'
,'" + @Column3 + @"')";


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
                            MessageBox.Show(exp.Message, "        حدث خطأ أثناء الإضافة       ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                   }
            //MessageBox.Show("الجدول فارغ لايوجد ما يمكن تخزينه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form34 f34 = new Form34();
            if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00") dataGridView1.Focus();
            else
                f34.Show(this);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form55 f55 = new Form55();
            f55.ShowDialog();
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
                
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

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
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

            button2.Enabled = false;
            button3.Enabled = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show();
        }

        private void Form7_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form71 f71 = new Form71();
            // if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00") Close();
            if (textBox1.Text.Length > 0)
                e.Cancel = !f71.ShowMe();
              
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                double x1 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                x1 += Val(Rw.Cells[0].Value);
                textBoxX2.Text = x1 + (".00").ToString();
     
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
          
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

    }
}
