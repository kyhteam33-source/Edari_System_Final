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
    public partial class Form6 : Form
    {

        public Form6()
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

       private void Form6_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);
             incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;

            
               
                InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[0];
                comboBox2.Text = "ليرة سورية";
                textBox4.Text = "1.0000";
            }
   
       

        private void Form6_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dateTimePicker1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
        }



        private void button7_Click(object sender, EventArgs e)
        {
            Form69 f69 =new Form69();
            if (textBox8.Text == "0.00" && textBox9.Text == "0.00") Close();

            else
                 f69.ShowDialog();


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
            Form68 f68 =new Form68();
            if (textBox8.Text == textBox9.Text) dataGridView1.Focus();
            else
                f68.ShowDialog();
            f68.label7.Text = textBox9.Text;
                //if (MessageBox.Show("القيد غير متوازن لا يمكن إتمام عملية التخزين" + "\n\n" + "مدين = " + textBox9.Text + "\n\n" + "دائن = " + textBox8.Text + "\n", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning) == DialogResult.OK)
               // {
                //}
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

        private void vScrollBar1_ValueChanged_1(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;
        }

        bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;


            if (e.RowIndex > -1)
            {
                double x1 = 0, x2 = 0,d3=0,d6=0;
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                  x1 += Val(Rw.Cells[0].Value);
              foreach (DataGridViewRow Rw in dataGridView1.Rows)
             x2 += Val(Rw.Cells[1].Value);
              textBox9.Text = x1+(",00").ToString();
              textBox8.Text = x2+(",00").ToString();
             
                d3 = x1 -x2;
                textBox1.Text = d3 + (",00").ToString();
                if (x1 < x2) textBox2.Text = "0,00";
                textBox1.BackColor = Color.Tomato;
                if (x2 < x1) textBox1.Text = "0,00";


             d6 = x2 - x1;
             textBox2.Text = d6 + (",00").ToString();

             if (x1 < x2) textBox2.Text = "0,00";
             textBox2.BackColor = Color.Tomato;
             if (x2 < x1) textBox1.Text = "0,00";
             if (textBox1.Text =="0,00") textBox1.BackColor = Color.SteelBlue;
             if (textBox2.Text == "0,00") textBox2.BackColor = Color.SteelBlue;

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

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 f5 =new Form5();
            if (textBox8.Text == textBox9.Text) dataGridView1.Focus();
            else
            f5.ShowDialog();
            //if (MessageBox.Show(" سيتم حذف القيد الحالي هل أنت متأكد..؟ ", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
           // {
                //dataBindingSource.RemoveCurrent();
                //bindingSource1.RemoveCurrent();

            //}
        }

        private void حفظToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form68 f68 = new Form68();
            if (textBox8.Text == textBox9.Text) dataGridView1.Focus();
            else
                f68.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form44 f44 = new Form44();
            f44.ShowDialog();
        }
    }
}
