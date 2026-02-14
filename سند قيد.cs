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
    public partial class Form6 : Form
    {

        public Form6()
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
        private void Form6_Load(object sender, EventArgs e)
        {
          
        //    Form38 f38 = new Form38();
           // if (f38.checkBox13.Checked == true) dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Gray;
            button2.Enabled = false;
            button3.Enabled = false;
            button8.Enabled = false;
            dataGridView1.RowCount = (1000);
            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;

            comboBox1.Text = "ليرة سورية";
            textBox1.Text = "1.0000";
        }
        private void Form6_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dataGridView1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();

        }
        private void button7_Click(object sender, EventArgs e)
        {

            Close();
            //if (textBox8.Text == "0.00" && textBox9.Text == "0.00") Close();


            //    if (MessageBox.Show(" سيتم الخروج دون حفظ التغييرات هل أنت متاكد ..؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)

            //      Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Form68 f68 = new Form68();
            Form94 f94 = new Form94();
            Form95 f95 = new Form95();

            f95.ShowDialog();
            if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00")
                f94.Show(this);
            else
            {
                if (textBoxX2.Text == textBoxX1.Text) dataGridView1.Focus();
                else
                f68.Show(this);
                f68.label6.Text = textBoxX1.Text;
                f68.label7.Text = textBoxX2.Text;

                SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = vcon;

                cmd.CommandText = @" insert into snd (date,cr,eq,notes,t1,t2,t3,t4,
                           num,dep,cre,name,ref,b1,b2,cr2,eq2,name2,balance) Values

('" + dateTimePicker1.Text + @"'
,'" + comboBox1.Text + @"'                        
,'" + textBox1.Text + @"'                                                
,'" + textBox2.Text + @"'
,'" + textBoxX1.Text + @"'
,'" + textBoxX2.Text + @"'
,'" + textBoxX3.Text + @"'
,'" + textBoxX4.Text + @"'
,'" + textBox7.Text + @"'
,'" + @Column1 + @"'
,'" + @Column2 + @"'
,'" + @Column3 + @"'
,'" + @Column4 + @"'
,'" + @Column5 + @"'
,'" + @Column6 + @"'
,'" + @Column7 + @"'
,'" + @Column8 + @"'
,'" + @Column9 + @"'
,'" + label4.Text + @"')";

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
        private void Form6_KeyDown(object sender, KeyEventArgs e)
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



        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {


        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form33 f33 = new Form33();
            if (textBoxX2.Text == textBoxX1.Text) dataGridView1.Focus();
            else
                f33.Show(this);

            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;

            if (!(vTable.Rows.Count == 0))
            {
                try
                {
                    cmd.CommandText = " delete  from snd where no =" + textBox7.Text;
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
        private void حفظToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form68 f68 = new Form68();
            Form94 f94 = new Form94();
            Form95 f95 = new Form95();
            f95.ShowDialog();
            if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00")
                f94.Show(this);
            else
            {
                if (textBoxX2.Text == textBoxX1.Text) dataGridView1.Focus();
                else
                    f68.Show(this);
                f68.label6.Text = textBoxX1.Text;
                f68.label7.Text = textBoxX2.Text;

                SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = vcon;

                cmd.CommandText = @" insert into snd (date,cr,eq,notes,t1,t2,t3,t4,
                           num,dep,cre,name,ref,b1,b2,cr2,eq2,name2,balance) Values

('" + dateTimePicker1.Text + @"'
,'" + comboBox1.Text + @"'                        
,'" + textBox1.Text + @"'                                                
,'" + textBox2.Text + @"'
,'" + textBoxX1.Text + @"'
,'" + textBoxX2.Text + @"'
,'" + textBoxX3.Text + @"'
,'" + textBoxX4.Text + @"'
,'" + textBox7.Text + @"'
,'" + @Column1 + @"'
,'" + @Column2 + @"'
,'" + @Column3 + @"'
,'" + @Column4 + @"'
,'" + @Column5 + @"'
,'" + @Column6 + @"'
,'" + @Column7 + @"'
,'" + @Column8 + @"'
,'" + @Column9 + @"'
,'" + label4.Text + @"')";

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
        private void button3_Click(object sender, EventArgs e)
        {
            Form44 f44 = new Form44();
            f44.Show(this);
        }
        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (!(rowposition == 0))
            {
                rowposition = rowposition - 1;
                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;
                button8.Enabled = true;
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
                button8.Enabled = true;

            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (!(rowposition == vTable.Rows.Count - 1))
            {
                rowposition = rowposition + 1;
                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;
                button8.Enabled = true;
            }
        }
        private void button14_Click(object sender, EventArgs e)
        {
            rowposition = 0;
            this.ShowCurrentRecord();
            button2.Enabled = true;
            button3.Enabled = true;
            button8.Enabled = true;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form6_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form69 f69 = new Form69();
            if (!(textBoxX2.Text == "0.00"))
                if (!(textBoxX1.Text == "0.00"))
                    e.Cancel = !f69.ShowMe();
        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {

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
        bool incalc = false;
        private void dataGridView1_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
        {
           
            if (incalc) return;
            incalc = true;

            if (e.RowIndex > -1)
            {
                label5.Text = dataGridView1[2, e.RowIndex].FormattedValue.ToString();
                dataGridView1[0, e.RowIndex].Value = (Val(dataGridView1[0, e.RowIndex].Value));
                dataGridView1[1, e.RowIndex].Value = (Val(dataGridView1[1, e.RowIndex].Value));
                dataGridView1[7, e.RowIndex].Value = (Val(dataGridView1[7, e.RowIndex].Value));
                dataGridView1[2, e.RowIndex].Value = dataGridView1[2, e.RowIndex].Value;


                double x1 = 0, x2 = 0, d3 = 0, d6 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x2 += Val(Rw.Cells[1].Value);
                textBoxX1.Text = x1 + (".00").ToString();
                textBoxX2.Text = x2 + (".00").ToString();

                d3 = x1 - x2;
                textBoxX3.Text = d3 + (".00").ToString();
                if (x1 < x2) textBoxX4.Text = "0.00";
                {
                    textBoxX3.Border.BackColor = Color.Tomato;
                    textBoxX3.Border.BackColor2 = Color.Tomato;
                    textBoxX3.BackColor = Color.Tomato;
                }

                if (x2 < x1) textBoxX3.Text = "0.00";

                d6 = x2 - x1;
                textBoxX4.Text = d6 + (".00").ToString();

                if (x1 < x2) textBoxX4.Text = "0.00";
                {
                    textBoxX4.Border.BackColor2 = Color.Tomato;
                    textBoxX4.Border.BackColor = Color.Tomato;
                    textBoxX4.BackColor = Color.Tomato;
                }
                if (x2 < x1) textBoxX3.Text = "0.00";
                if (textBoxX3.Text == "0.00")
                {
                    textBoxX3.BackColor = Color.SteelBlue;
                    textBoxX3.Border.BackColor = Color.SteelBlue;
                    textBoxX3.Border.BackColor2 = Color.SteelBlue;
                }
                if (textBoxX4.Text == "0.00") 
                {
                    textBoxX4.BackColor = Color.SteelBlue;
                    textBoxX4.Border.BackColor = Color.SteelBlue;
                    textBoxX4.Border.BackColor2 = Color.SteelBlue;
                }
            }
            incalc = false;
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            if (incalc) return;
            incalc = true;

            {
                double x1 = 0, x2 = 0, d3 = 0, d6 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x2 += Val(Rw.Cells[1].Value);
                textBoxX1.Text = x1 + (".00").ToString();
                textBoxX2.Text = x2 + (".00").ToString();

                d3 = x1 - x2;
                textBoxX3.Text = d3 + (".00").ToString();
                if (x1 < x2) textBoxX4.Text = "0.00";
                textBoxX3.BackColor = Color.Tomato;
                if (x2 < x1) textBoxX3.Text = "0.00";

                d6 = x2 - x1;
                textBoxX4.Text = d6 + (".00").ToString();

                if (x1 < x2) textBoxX4.Text = "0.00";
                textBoxX4.BackColor = Color.Tomato;
                if (x2 < x1) textBoxX3.Text = "0.00";
                if (textBoxX3.Text == "0.00") textBoxX3.BackColor = Color.SteelBlue;
                if (textBoxX4.Text == "0.00") textBoxX4.BackColor = Color.SteelBlue;
            }
            incalc = false;
        }



        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {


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

        private void dataGridView1_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
           
        }

        private void buttonItem1_Click(object sender, EventArgs e)
        {

        }

        private void colorPickerDropDown1_SelectedColorChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_ColumnDividerDoubleClick(object sender, DataGridViewColumnDividerDoubleClickEventArgs e)
        {

        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
         
        }

        private void button8_Click(object sender, EventArgs e)
        {
          
        }

        private void textBox15_KeyPress(object sender, KeyPressEventArgs e)
        {
             
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
          
        }

        private void dataGridView1_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
         
        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
         
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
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

        private void dataGridView1_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
           
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            label5.Text = dataGridView1[2, e.RowIndex].FormattedValue.ToString();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            Form112 f112 = new Form112();
            f112.Show(this);
        }
    }
}

    

