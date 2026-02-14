using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlServerCe;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form86 : Form
    {
        public Form86()
        {
            InitializeComponent();

        }
        
        SqlConnection vcon = new SqlConnection();

        private void Form86_FormClosed(object sender, FormClosedEventArgs e)
        {
           
        }

        private void Form86_Load(object sender, EventArgs e)
        {
           
        }

        private void dataGridViewX1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form86_Shown(object sender, EventArgs e)
        {
            if (dataGridViewX1.RowCount == 0) label1.Show();
            if (dataGridViewX1.RowCount != 0) label1.Hide();
            comboBox1.Text = "رمز الحساب";
            if (dataGridViewX1.Rows.Count >= 10) vScrollBarAdv1.Enabled = true;
            if (dataGridViewX1.Rows.Count <= 9) vScrollBarAdv1.Enabled = false;
            
       }

        private void button7_Click(object sender, EventArgs e)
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

        private void button11_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            //f13.textBox7.Text = dataGridViewX1.CurrentCell.Selected;
                Close();
                  
        }

        private void vScrollBarAdv1_Scroll(object sender, ScrollEventArgs e)
        {
           
        }

        private void dataGridViewX1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

      
    }
}
