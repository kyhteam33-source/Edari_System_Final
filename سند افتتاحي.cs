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
    public partial class Form15 : Form
    {
        public Form15()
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
        private void Form15_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
            dataGridView1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            comboBox1.Text = "ليرة سورية";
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
            Close();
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

        private void button2_Click(object sender, EventArgs e)
        {
            Form46 f46 = new Form46();
            //if (MessageBox.Show(" سيتم الخروج دون حفظ التغييرات هل أنت متاكد ..؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
            //  Close();
            f46.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form58 f58 = new Form58();
            f58.ShowDialog();
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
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
        bool incalc = false;
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;
            if (e.RowIndex > -1)
            {
                
                dataGridView1[0, e.RowIndex].Value = (Val(dataGridView1[0, e.RowIndex].Value));
                dataGridView1[1, e.RowIndex].Value = (Val(dataGridView1[1, e.RowIndex].Value));
                dataGridView1[5, e.RowIndex].Value = (Val(dataGridView1[5, e.RowIndex].Value));
                double x1 = 0, x2 = 0, d3 = 0, d6 = 0;
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x1 += Val(Rw.Cells[0].Value);
                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    x2 += Val(Rw.Cells[1].Value);
                textBoxX1.Text = x1 + (".00").ToString();
                textBoxX2.Text = x2 + (".00").ToString();
                //d1 = Val(textBox9.Text);
                //d2 = Val(textBox8.Text);
                d3 = x1 - x2;
                textBoxX3.Text = d3 + (".00").ToString();
                if (x1 < x2) textBoxX4.Text = "0.00";
                textBoxX3.BackColor = Color.Tomato;
                textBoxX3.Border.BackColor2 = Color.Tomato;
                textBoxX3.Border.BackColor = Color.Tomato;
                if (x2 < x1) textBoxX3.Text = "0.00";


                //d4 = Val(textBox9.Text);
                //d5 = Val(textBox8.Text);
                d6 = x2 - x1;
                textBoxX4.Text = d6 + (".00").ToString();

                if (x1 < x2) textBoxX4.Text = "0.00";
                textBoxX4.BackColor = Color.Tomato;
                textBoxX4.Border.BackColor2 = Color.Tomato;
                textBoxX4.Border.BackColor = Color.Tomato;
                if (x2 < x1) textBoxX3.Text = "0.00";
                if (textBoxX3.Text == "0.00")
                {
                    textBoxX3.BackColor = Color.SteelBlue;
                    textBoxX3.Border.BackColor2 = Color.SteelBlue;
                    textBoxX3.Border.BackColor = Color.SteelBlue;
                }
                if (textBoxX4.Text == "0.00")
                {
                    textBoxX4.BackColor = Color.SteelBlue;
                    textBoxX4.Border.BackColor2 = Color.SteelBlue;
                    textBoxX4.Border.BackColor = Color.SteelBlue;
                }
            }
            incalc = false;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            rowposition = 0;
            this.ShowCurrentRecord();
            button2.Enabled = true;
            button3.Enabled = true;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (!(rowposition == vTable.Rows.Count - 1))
            {
                rowposition = rowposition + 1;
                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (!(rowposition == 0))
            {
                rowposition = rowposition - 1;
                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (!(vTable.Rows.Count == 0))
            {
                rowposition = vTable.Rows.Count - 1;
                this.ShowCurrentRecord();
                button2.Enabled = true;
                button3.Enabled = true;

            }
        }

        private void Form15_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form75 f75 = new Form75();
            if (textBox2.Text.Length > 0)
                e.Cancel = !f75.ShowMe();

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            double x1 = 0, x2 = 0, d3 = 0, d6 = 0;
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                x1 += Val(Rw.Cells[0].Value);
            foreach (DataGridViewRow Rw in dataGridView1.Rows)
                x2 += Val(Rw.Cells[1].Value);
            textBoxX1.Text = x1 + (".00").ToString();
            textBoxX2.Text = x2 + (".00").ToString();

            d3 = x1 - x2;
            textBoxX3.Text = d3 + (".00").ToString();
            if (x1 < x2) textBoxX4.Text = "0.00";
            textBoxX3.BackColor = Color.Tomato;

            if (x2 < x1) textBoxX3.Text = "0.00";
            d6 = x2 - x1;
            textBoxX4.Text = d6 + (".00").ToString();

            if (x1 < x2) textBoxX4.Text = "0.00";
            textBoxX4.BackColor = Color.Tomato;
            if (x2 < x1) textBoxX3.Text = "0.00";
            if (textBoxX3.Text == "0.00") textBoxX3.BackColor = Color.SteelBlue;
            if (textBoxX4.Text == "0.00") textBoxX4.BackColor = Color.SteelBlue;

        }
        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
                        
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form68 f68 = new Form68();
            Form94 f94 = new Form94();
            Form95 f95 = new Form95();

          //  f95.ShowDialog();
            if (textBoxX2.Text == "0.00" && textBoxX1.Text == "0.00")
                f94.Show(this);
            else
            {
                if (textBoxX2.Text == textBoxX1.Text) dataGridView1.Focus();
                else
                    f68.Show(this);
                f68.label6.Text = textBoxX1.Text;
                f68.label7.Text = textBoxX2.Text;

            }

        }
        }
    }
    