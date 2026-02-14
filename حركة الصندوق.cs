using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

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
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();
        int rowposition = 0;

        private void ShowCurrentRecord()
        {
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
                Text = ("حركة الصندوق بتاريخ  ") + DateTime.Now.ToString("dddd ") + dateTimePicker1.Text;
            }

        private void button7_Click(object sender, EventArgs e)
        {
            Close();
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
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            textBox1.Focus();
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            comboBox1.Text = "ليرة سورية";
        }
        bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;
               if (e.RowIndex > -1)
            {
                label5.Text = dataGridView1[2, e.RowIndex].FormattedValue.ToString();
                dataGridView1[0, e.RowIndex].Value = (Val(dataGridView1[0, e.RowIndex].Value));
                dataGridView1[1, e.RowIndex].Value = (Val(dataGridView1[1, e.RowIndex].Value));
                dataGridView1[7, e.RowIndex].Value = (Val(dataGridView1[7, e.RowIndex].Value));
                double x1 = 0, x2 = 0, d3 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                textBoxX1.Text = x1 + (".00").ToString();
                    foreach (DataGridViewRow Rw in dataGridView1.Rows)
                   x2 += Val(Rw.Cells[1].Value);
                    textBoxX2.Text = x2 + (".00").ToString();
                //d1 = Val(textBox9.Text);
                //d2 = Val(textBox8.Text);
                d3 = x1-x2;
                textBoxX3.BackColor = Color.Tomato;
                textBoxX3.Text = d3 + (".00").ToString();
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
            vScrollBarAdv1.Value = dataGridView1.FirstDisplayedScrollingRowIndex;
            
        }

           

        private void dateTimePicker1_ValueChanged_1(object sender, EventArgs e)
        {

            Text = ("حركة الصندوق بتاريخ  ") + DateTime.Now.ToString("dddd ") + dateTimePicker1.Text;

            
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form35 f35 = new Form35();
            if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00") dataGridView1.Focus();
            else
                f35.ShowDialog();
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void Form11_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form73 f73 = new Form73();
            if (textBox1.Text.Length > 0)
                e.Cancel = !f73.ShowMe();

        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form90 f90 = new Form90();
            f90.Show(this);
            SqlDataReader reader;
            vcon.Open();
            cmd.Connection = vcon;
            cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";

            reader = cmd.ExecuteReader();
            while
                (reader.Read())
            {
                f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });

            }
            vcon.Close();

        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
               Form90 f90 = new Form90();
               if (textBox1.Text.Length == 0) textBox1.Clear();
            else
            {
                f90.Show(this);
                SqlDataReader reader;
                vcon.Open();
                cmd.Connection = vcon;
                cmd.CommandText = @" select code ,name,balance from acc
                              where name LIKE '%" + textBox1.Text + @"%' or code like '%" + textBox1.Text + @"%'";

                reader = cmd.ExecuteReader();
                while
                    (reader.Read())
                {
                    f90.dataGridViewX1.Rows.Add(new object[] { reader["code"], reader["name"], reader["balance"] });
                }
                vcon.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form96 f96 = new Form96();
            f96.Show(this);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Text = ("حركة الصندوق بتاريخ  ") + DateTime.Now.ToString("dddd ") + dateTimePicker1.Text;
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            label5.Text = dataGridView1[2, e.RowIndex].FormattedValue.ToString();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            double x1 = 0, x2 = 0, d3 = 0;
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                x1 += Val(Rw.Cells[0].Value);
            textBoxX1.Text = x1 + (".00").ToString();
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                x2 += Val(Rw.Cells[1].Value);
            textBoxX2.Text = x2 + (".00").ToString();
            //d1 = Val(textBox9.Text);
            //d2 = Val(textBox8.Text);
            d3 = x1 - x2;
            textBoxX3.BackColor = Color.Tomato;
            textBoxX3.Text = d3 + (".00").ToString();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show();
        }
        }

       
        }

      
        
        
        
    
     


  

