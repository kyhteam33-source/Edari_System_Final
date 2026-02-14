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
    public partial class Form17 : Form
    {
        public Form17()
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
            Form77 f77 = new Form77();
            f77.ShowDialog();
        }

        private void Form17_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);

            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;
        }

        private void Form17_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            textBox1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
        }

        private void vScrollBar2_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar2.Value;
        }

        private void Form17_KeyDown(object sender, KeyEventArgs e)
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

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar2.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }
        bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;
            if (e.RowIndex > -1)
            {
                if (e.ColumnIndex == 4)
                    dataGridView1[3, e.RowIndex].Value = (Val(dataGridView1[4, e.RowIndex].Value) / Val(dataGridView1[2, e.RowIndex].Value));
                else
                    dataGridView1[4, e.RowIndex].Value = (Val(dataGridView1[2, e.RowIndex].Value) * Val(dataGridView1[3, e.RowIndex].Value));
                double a1 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                   a1 += Val(Rw.Cells[4].Value);
                textBox4.Text = a1.ToString();
            }
            incalc = false;

            }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            
            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form48 f48 = new Form48();
            f48.ShowDialog();
                
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form60 f60 = new Form60();
            f60.ShowDialog();
        }  
            }
    }

