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
    
    public partial class Form11 : Form

    {
              
        
        public Form11()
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
        private void Form11_Load(object sender, EventArgs e)
        {
              dataGridView1.RowCount = (1000);
             incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
            incalc = false;
              
                dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            
           
                Text = ("حركة الصندوق بتاريخ  ") + DateTime.Now.ToLongDateString();
            }
       




        private void button7_Click(object sender, EventArgs e)
        {
            Form73 f73 = new Form73();
            f73.ShowDialog();
        }

       

        private void button6_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

       

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;
        }

        private void Form11_KeyDown(object sender, KeyEventArgs e)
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

        private void Form11_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            comboBox2.Text = "ليرة سورية";
        }
        bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;
               if (e.RowIndex > -1)
            {
                double x1 = 0, x2 = 0 ,d1=0,d2=0,d3=0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                textBox9.Text = x1 + (",00").ToString();
                    foreach (DataGridViewRow Rw in dataGridView1.Rows)
                   x2 += Val(Rw.Cells[1].Value);
                    textBox8.Text = x2 + (",00").ToString();
                //d1 = Val(textBox9.Text);
                //d2 = Val(textBox8.Text);
                d3 = x1-x2;
                textBox4.BackColor = Color.Tomato;
                textBox4.Text = d3 + (",00").ToString();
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

           

        private void dateTimePicker1_ValueChanged_1(object sender, EventArgs e)
        {
            Text = ("حركة الصندوق بتاريخ  ") + dateTimePicker1.Text;
            
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form35 f35 = new Form35();
            if (textBox8.Text == "0,00" && textBox9.Text == "0,00") dataGridView1.Focus();
            else
                f35.ShowDialog();
        }

       
        }

      
        
        }

        
    
     


  

