using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
//
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form2 : Form
    {
        Boolean del = false;
        

        public Form2()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();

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

        struct num
        {
        
        }
        

        private void Form2_Load(object sender, EventArgs e)
        {
            
            label4.Visible = true;
            textBox3.Focus();
            label13.Visible = false;
            label11.Text = DateTime.Now.ToString();
            label12.Text = DateTime.Now.ToString("hh:mm:ss");
            dataGridView1.RowCount = (1000);
           
            
             incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
                              

            }
            incalc = false;

                      
             }
          private void button1_Click(object sender, EventArgs e)
        {
        }

        private void vScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBar1.Value;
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

                dataGridView1[6, e.RowIndex].Value = (Val(dataGridView1[2, e.RowIndex].Value) * Val(dataGridView1[3, e.RowIndex].Value));

                if (e.ColumnIndex == 5)
                    dataGridView1[4, e.RowIndex].Value = (Val(dataGridView1[5, e.RowIndex].Value) / Val(dataGridView1[6, e.RowIndex].Value)) * 100;
                else
                    dataGridView1[5, e.RowIndex].Value = (Val(dataGridView1[6, e.RowIndex].Value) * Val(dataGridView1[4, e.RowIndex].Value)) / 100;
                dataGridView1[7, e.RowIndex].Value = (Val(dataGridView1[6, e.RowIndex].Value) - Val(dataGridView1[5, e.RowIndex].Value));

                    double dx = 0, dx2 = 0, dx3 = 0,DX4 = 0,dx5=0;
               foreach (DataGridViewRow Rw in dataGridView1.Rows)
               dx+= Val(Rw.Cells[5].Value);
               textBox2.Text = dx+ (".00") .ToString ();
              
                      
               foreach (DataGridViewRow Rw in dataGridView1.Rows)
               dx2+= Val(Rw.Cells[6].Value);
               textBox9.Text = dx2 + (".00").ToString();
               dx5 = Val(textBox4.Text);
               dx3 = dx2 - dx-dx5;
               textBox1.Text = dx3 + (".00").ToString();
                          
               foreach (DataGridViewRow Rw in dataGridView1.Rows)
               DX4+= Val(Rw.Cells[2].Value);
               label10.Text = DX4.ToString();
               
               label13.Visible = true;

               label13.Text = dataGridView1[7, e.RowIndex].Value + (".00") .ToString ();
               label4.Visible = true;
               label4.Text = dataGridView1[1, e.RowIndex].FormattedValue.ToString();
               
                               
                for (int n = 0; n < dataGridView1[0, e.RowIndex].RowIndex; n++)
               {
                label9.Text = (n + 1).ToString();
               }
                }
            incalc = false;
            }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete) && (dataGridView1.SelectedCells.Count > 0))
                foreach (DataGridViewCell Dgc in dataGridView1.SelectedCells)
                    Dgc.Value = null;
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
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

        private void button1_Click_1(object sender, EventArgs e)
        {
            //Form70 f70 =new Form70();
            Close();
            //if (label13.Text == "") Close();
           // if (label13.Text.Length>0) 
             //   f70.ShowDialog(this);
        }
           private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox9.Text == "0.00")
            label4.Visible = false;
            if (textBox9.Text == "0.00")
            groupBox2.BackColor = Color.Tomato;
            if (textBox9.Text == "0.00")
            label6.Visible = true;
            if (textBox9.Text == "0.00")
            label6.Text = " لا توجد مواد لهذا الطلب ";

            double  d4 = 0 ;
             d4 = Convert.ToDouble(textBox9.Text);
            if (d4>0) 
                groupBox2.BackColor = Color.AliceBlue;
            if (d4 > 0) 
            label6.Visible = false;

           


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label11.Text = DateTime.Now.ToString();
            label12.Text = DateTime.Now.ToString("hh:mm:ss");
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
            label9.Text = "0";
        }

        private void dataGridView1_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            
            for (int n = 0; n < dataGridView1[0, e.RowIndex].RowIndex; n++)
            {
                label9.Text = (n + 1).ToString();
            }
        }

        private void dataGridView1_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            
        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

           
            label5.Visible = true;
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            label4.Visible = false;
            groupBox2.BackColor = Color.AliceBlue;
            label6.Visible = false;
        }

        private void dataGridView1_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            if (textBox9.Text == "0.00")
                f3.Hide();
            else
                f3.ShowDialog();
            
            

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void button6_Click(object sender, EventArgs e)
        {
            add_no(7);
        }
        private void add_no(short no)
        {
            if (del == true)
            {
                textBox3.Text = "0";
                del = false;
            }
            string s = textBox3.Text + no.ToString();
            double d = double.Parse(s);
            textBox3.Text = d.ToString();
            
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

            
        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            double dx = 0, dx2 = 0, dx3 = 0, dx5 = 0;
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx += Convert.ToDouble(Rw.Cells[5].Value);
            textBox2.Text = dx + (".00").ToString();


            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx2 += Convert.ToDouble(Rw.Cells[6].Value);
            textBox9.Text = dx2.ToString();
            dx5 = Convert.ToDouble(textBox4.Text);
            dx3 = dx2 - dx - dx5;
            textBox1.Text = dx3 + (".00").ToString();
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            double dx = 0, dx2 = 0, dx3 = 0, dx5 = 0;
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx += Convert.ToDouble(Rw.Cells[5].Value);
            textBox2.Text = dx + (".00").ToString();


            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx2 += Convert.ToDouble(Rw.Cells[6].Value);
            textBox9.Text = dx2.ToString();
            dx5 = Convert.ToDouble(textBox4.Text);
            dx3 = dx2 - dx - dx5;
            textBox1.Text = dx3 + (".00").ToString();
        }

        private void textBox4_KeyUp(object sender, KeyEventArgs e)
        {
            double dx = 0, dx2 = 0, dx3 = 0, dx5 = 0;
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx += Convert.ToDouble(Rw.Cells[5].Value);
            textBox2.Text = dx+ (".00").ToString();


            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx2 += Convert.ToDouble(Rw.Cells[6].Value);
            textBox9.Text = dx2.ToString();
            dx5 = Convert.ToDouble(textBox4.Text);
            dx3 = dx2 - dx - dx5;
            textBox1.Text = dx3+ (".00").ToString();
        }

        private void textBox4_Leave(object sender, EventArgs e)
        {
            double dx = 0, dx2 = 0, dx3 = 0, dx5 = 0;
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                dx += Convert.ToDouble(Rw.Cells[5].Value);
            textBox2.Text = dx + (".00").ToString();


            foreach (DataGridViewRow Rw in dataGridView1.Rows)
            dx2 += Convert.ToDouble(Rw.Cells[6].Value);
            textBox9.Text = dx2.ToString();
            dx5 = Convert.ToDouble(textBox4.Text);
            dx3 = dx2 - dx - dx5;
            textBox1.Text = dx3 + (".00").ToString();
        }

        private void اغلاقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            if (textBox9.Text == "0.00")
                f3.Hide();
            else
                f3.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            add_no(9);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            add_no(8);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            add_no(6);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            add_no(5);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            add_no(4);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            add_no(1);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            add_no(2);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            add_no(3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            add_no(0);
        }

        private void textBox3_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void الحسمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox4.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            

        }

        private void textBox9_Leave(object sender, EventArgs e)
        {
            
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form70 f70 = new Form70();
            //if (label13.Text == "") Close();
           // else
           // if (label13.Text.Length > 0)
            
            //   f70.ShowDialog(this);
            e.Cancel = !f70.ShowMe();
            

        }
    }
}
