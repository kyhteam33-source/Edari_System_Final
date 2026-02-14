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
    public partial class Form16 : Form
    {
        public Form16()
        {
            InitializeComponent();
        }
      
        private void Form16_Load(object sender, EventArgs e)
        {
            dataGridView1.RowCount = (1000);

         
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
       
           
        }

        private void Form16_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form76 f76 = new Form76();
            f76.ShowDialog();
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
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void Form16_KeyDown(object sender, KeyEventArgs e)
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
            vScrollBarAdv1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {

            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
        }
        
        

        private void button2_Click(object sender, EventArgs e)
        {
            Form47 f47 = new Form47();
            f47.ShowDialog();
                 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form59 f59 = new Form59();
            f59.ShowDialog();
            
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        
    }
}
