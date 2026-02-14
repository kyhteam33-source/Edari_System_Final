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
    public partial class Form93 : Form
    {
        public Form93()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form91 f91 = new Form91();
            Close();
            f91.Show(this);
        }

        private void Form93_Shown(object sender, EventArgs e)
        {
            if (dataGridViewX1.RowCount == 0) label1.Show();
            if (dataGridViewX1.RowCount != 0) label1.Hide();
            comboBox1.Text = "رمز المستودع";
            if (dataGridViewX1.Rows.Count >= 10) vScrollBarAdv1.Enabled = true;
            if (dataGridViewX1.Rows.Count <= 9) vScrollBarAdv1.Enabled = false;
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void dataGridViewX1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }
    }
}
