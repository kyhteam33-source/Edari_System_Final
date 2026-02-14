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
    public partial class Form87 : Form
    {
        public Form87()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.textBox8.Clear();
            this.Close();
        }

        private void Form87_Shown(object sender, EventArgs e)
        {
            if (dataGridViewX1.RowCount == 0) label1.Show();
            if (dataGridViewX1.RowCount != 0) label1.Hide();
            comboBox1.Text = "رمز المادة";
            if (dataGridViewX1.Rows.Count >= 10) vScrollBarAdv1.Enabled = true;
            if (dataGridViewX1.Rows.Count <= 9) vScrollBarAdv1.Enabled = false;
        }

        private void Form87_Load(object sender, EventArgs e)
        {
           
        }

        private void dataGridViewX1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void dataGridViewX1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
