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
    public partial class Form7 : Form
    {
        public Form7()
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
        private void button7_Click(object sender, EventArgs e)
        {
            Form71 f71 = new Form71();
            if (textBox8.Text == "0,00" && textBox9.Text == "0,00") Close();

            else
                f71.ShowDialog();   
        }
   
        private void Form7_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);

             incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;
         }

        private void Form7_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            textBox1.Focus();
            comboBox2.Text = "ليرة سورية";
            dataGridView1.ClearSelection();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;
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
                double x1 = 0 ;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                textBox8.Text = x1 + (",00").ToString();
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
            vScrollBar1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        private void حفظToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox8.Text == "0,00" && textBox9.Text == "0,00") MessageBox.Show("الجدول فارغ لايوجد ما يمكن تخزينه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                dataGridView1.Focus(); 
                
                
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (textBox8.Text == "0,00" && textBox9.Text == "0,00") MessageBox.Show("الجدول فارغ لايوجد ما يمكن تخزينه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
           else
               dataGridView1.Focus(); 
                
        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form33 f33 = new Form33();
            if (textBox8.Text =="0,00"&& textBox9.Text=="0,00") dataGridView1.Focus();
            else
            f33.ShowDialog();
              //  if (MessageBox.Show("  ... هل أنت متأكد أنك تريد القيام بعملية الحذف  ", "حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
                //{
                    //dataBindingSource.RemoveCurrent();
                    //bindingSource1.RemoveCurrent();
                //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form55 f55 = new Form55();
            f55.ShowDialog();
        }

    }
}
