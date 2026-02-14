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
    public partial class Form29 : Form
    {
        public Form29()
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
        private void Form29_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);
            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
            dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;
            }
          private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;

        }

        private void Form29_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];           
            textBox1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
            comboBox2.Text = "ليرة سورية";
            comboBox1.Text = "سعر الجملة";
            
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
            Form80 f80 = new Form80();
            f80.ShowDialog();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBar1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }
      bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
     
      if (incalc) return;
       incalc = true;
            if (e.RowIndex > -1)
            {
                if (e.ColumnIndex == 5)
                    dataGridView1[4, e.RowIndex].Value = (Val(dataGridView1[5, e.RowIndex].Value) / Val(dataGridView1[2, e.RowIndex].Value));
                else
                    dataGridView1[5, e.RowIndex].Value = (Val(dataGridView1[4, e.RowIndex].Value) * Val(dataGridView1[2, e.RowIndex].Value));
                double a1 = 0,a2=0,a3=0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                a1 += Val(Rw.Cells[5].Value);
                textBox9.Text = a1.ToString();
                a2 = Val(textBox7.Text);
                a3 = a1 - a2;
                textBox8.Text = a3.ToString();
                
                               
                }
        incalc = false;
        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
        }
        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            SetRes();
        }
        void SetRes()
        {
            if ((textBox7.Text.Length > 0) && (textBox9.Text.Length > 0) && (textBox10.Text.Length > 0)&& (textBox11.Text.Length > 0 ))
              textBox8.Text =(Val(textBox10.Text)+ Val(textBox11.Text) + Val(textBox9.Text)-Val(textBox7.Text)).ToString();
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
   }
}


