using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form39 : Form
    {
        public Form39()
        {
            InitializeComponent();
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
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;

            if (e.RowIndex > -1)
            {
                if (e.ColumnIndex == 9)
                    dataGridView1[6, e.RowIndex].Value = (Val(dataGridView1[9, e.RowIndex].Value) / Val(dataGridView1[3, e.RowIndex].Value));
                else
                    dataGridView1[9, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) * Val(dataGridView1[6, e.RowIndex].Value));

                if (e.ColumnIndex == 8)
                    dataGridView1[7, e.RowIndex].Value = (Val(dataGridView1[8, e.RowIndex].Value) / Val(dataGridView1[9, e.RowIndex].Value)) * 100;
                else
                    if (Column12.Visible == false)
                        if (Column13.Visible == false)
                            if (Column14.Visible == false)
                                dataGridView1[8, e.RowIndex].Value = (Val(dataGridView1[9, e.RowIndex].Value) * Val(dataGridView1[7, e.RowIndex].Value)) / 100;
                dataGridView1[10, e.RowIndex].Value = (Val(dataGridView1[9, e.RowIndex].Value) - Val(dataGridView1[8, e.RowIndex].Value));
                if (Column12.Visible == true)
                    if (Column13.Visible == true)
                        if (Column14.Visible == true)
                            dataGridView1[3, e.RowIndex].Value = (Val(dataGridView1[12, e.RowIndex].Value) * Val(dataGridView1[13, e.RowIndex].Value) * Val(dataGridView1[14, e.RowIndex].Value));

                double Dx1 = 0, dx2 = 0, dx3 = 0, dx4 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    Dx1 += Val(Rw.Cells[10].Value);
                textBox8.Text = Dx1 + (",00").ToString();
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx2 += Val(Rw.Cells[3].Value);
                label1.Text = dx2.ToString();
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx3 += Val(Rw.Cells[9].Value);
                textBox9.Text = dx3 + (",00").ToString();
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx4 += Val(Rw.Cells[8].Value);
                textBox2.Text = dx4 + (",00").ToString();
                double d1 = 0, d2 = 0, d3 = 0;
             
                   foreach (DataGridViewRow Rw in dataGridView1.Rows)
                       d1 += Val(Rw.Cells[10].Value);
                    foreach (DataGridViewRow Rw in dataGridView2.Rows)
                        d2 += Val(Rw.Cells[2].Value);
                    d3 = d1 - d2;
                    textBox8.Text = d3 + (",00").ToString();

                }
                incalc = false;
            }

        private void Form39_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);
            dataGridView2.RowCount = (5);

            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
                for (int x = 0; x < dataGridView2.Rows.Count; x++)
                {
                    dataGridView2.Rows[x].HeaderCell.Value = (x + 1).ToString();

                }
        
                incalc = false;
              }
        
            private void dataGridView2_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView2.SelectedCells)
                    Dgc.Value = null;
        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
       }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar2.Value = dataGridView2.FirstDisplayedScrollingRowIndex;
        }

        private void Form39_KeyDown(object sender, KeyEventArgs e)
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
            Form81 f81 = new Form81();
            f81.ShowDialog();
           
        }

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;
        }

        private void vScrollBar2_ValueChanged(object sender, EventArgs e)
        {
            dataGridView2.FirstDisplayedScrollingRowIndex = vScrollBar2.Value;
        }

        private void Form39_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            textBox1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            comboBox3.Text = " آجل";
            comboBox2.Text = "ليرة سورية";

        }

        private void dataGridView2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            double d1 = 0, d2 = 0, d3 = 0 ;
            if (e.RowIndex > -1)
            {
                foreach (DataGridViewRow Rw in dataGridView1.Rows)

                    d1 += Convert.ToDouble(Rw.Cells[10].Value);
                      foreach (DataGridViewRow Rw in dataGridView2.Rows)
                    d2 += Convert.ToDouble(Rw.Cells[2].Value);
                      d3 = d1 - d2;
                      textBox8.Text = d3 + (",00").ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
               }
        private void textBox1_Enter(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }
       
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            f18.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Form36 f36 = new Form36();
            f36.Show();
        }
        private void dataGridView1_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

        }
        private void button9_Click(object sender, EventArgs e)
        {
            
        }
        private void f4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView2.Focus();
        }
        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            
        }
        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            dataGridView2.Focus();
        }

        private void f4ToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            dataGridView2.Focus();
        }

        private void اغلاقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView2.Focus();
        }

        private void اضافةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form51 f51 = new Form51();
            f51.ShowDialog();
            //if (MessageBox.Show(" سيتم حذف الفاتورة بشكل نهائي هل أنت متأكد ", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
           // {
                //dataBindingSource.RemoveCurrent();
                //dataTableAdapter.Update(myDataDataSet);
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form64 f64 =new Form64 ();
            f64.ShowDialog();
                 
        }

       


    }
}