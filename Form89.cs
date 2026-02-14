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
    public partial class Form89 : Form
    {
        public Form89()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
           

        }

        private void Form89_Load(object sender, EventArgs e)
        {
            

        }

        private void Form89_Shown(object sender, EventArgs e)
        {
            if (dataGridViewX1.RowCount == 0) label1.Show();
            if (dataGridViewX1.RowCount != 0) label1.Hide();
            dataGridViewX1.Text = "رمز الحساب";
            if (dataGridViewX1.Rows.Count >= 10) vScrollBarAdv1.Enabled = true;
            if (dataGridViewX1.Rows.Count <= 9) vScrollBarAdv1.Enabled = false;
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.textBox12.Clear();
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            this.Close();
            f13.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void dataGridViewX1_SystemColorsChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }
    }
}
