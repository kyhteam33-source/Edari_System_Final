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
    public partial class Form15 : Form
    {
        public Form15()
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
        private void Form15_Shown(object sender, EventArgs e)
        {
            dataGridView1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            comboBox2.Text = "ليرة سورية";
        }

        private void Form15_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);
            incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form75 f75 = new Form75();
            f75.ShowDialog();
        }

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;
        }

        private void Form15_KeyDown(object sender, KeyEventArgs e)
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
            vScrollBar1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {

            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
        }
        bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;
            if (e.RowIndex > -1)
            {
                double x1 = 0, x2 = 0, d3 = 0, d6 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x2 += Val(Rw.Cells[1].Value);
                textBox9.Text = x1 + (",00").ToString();
                textBox8.Text = x2 + (",00").ToString();
                //d1 = Val(textBox9.Text);
                //d2 = Val(textBox8.Text);
                d3 = x1 -x2;
                textBox1.Text = d3+(",00").ToString();
                if (x1 < x2) textBox2.Text = "0,00";
                textBox1.BackColor = Color.Tomato;
                if (x2 < x1) textBox1.Text = "0,00";


                //d4 = Val(textBox9.Text);
                //d5 = Val(textBox8.Text);
                d6 = x2 - x1;
                textBox2.Text = d6 + (",00").ToString();

                if (x1 < x2) textBox2.Text = "0,00";
                textBox2.BackColor = Color.Tomato;
                if (x2 < x1) textBox1.Text = "0,00";
                if (textBox1.Text == "0,00") textBox1.BackColor = Color.SteelBlue;
                if (textBox2.Text == "0,00") textBox2.BackColor = Color.SteelBlue;

 }
            incalc = false;
            }

        private void button2_Click(object sender, EventArgs e)
        {
            Form46 f46 = new Form46();

            if (textBox8.Text == "0,00" && textBox9.Text == "0,00") dataGridView1.Focus();

            else
                //if (MessageBox.Show(" سيتم الخروج دون حفظ التغييرات هل أنت متاكد ..؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
                //  Close();
            f46.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form58 f58 = new Form58();
            f58.ShowDialog();
        }

        }
    }
