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
    public partial class Form103 : Form
    {
        public Form103()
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

        bool incalc = false;
        private void Form103_Load(object sender, EventArgs e)
        {
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
            dataGridView1.RowCount = (1000);
            Form38 f38 = new Form38();
            if (f38.checkBox13.Checked == false) Column0.Visible = false;
            if (f38.checkBox6.Checked == false) Column1.Visible = false;
            if (f38.checkBox12.Checked == false) Column2.Visible = false;
            if (f38.checkBox11.Checked == false) Column3.Visible = false;
            if (f38.checkBox23.Checked == false) Column4.Visible = false;
            if (f38.checkBox26.Checked == false) Column5.Visible = false;
            if (f38.checkBox24.Checked == false) Column6.Visible = false;
            if (f38.checkBox27.Checked == false) Column7.Visible = false;
            //حقول الحسم//
            if (f38.checkBox19.Checked == false) Column8.Visible = false;
            if (f38.checkBox18.Checked == false) Column9.Visible = false;
            if (f38.checkBox18.Checked == false && f38.checkBox19.Checked == false)
            {
                textBoxX5.Visible = false;
                label17.Visible = false;
            }
            //حقول الإضافة//
            if (f38.checkBox8.Checked == false) Column10.Visible = false;
            if (f38.checkBox7.Checked == false) Column11.Visible = false;
            if (f38.checkBox8.Checked == false && f38.checkBox7.Checked == false)
            {
                textBoxX4.Visible = false;
                label16.Visible = false;
            }
            if (f38.checkBox17.Checked == false) Column12.Visible = false;
            if (f38.checkBox28.Checked == false) Column13.Visible = false;
            if (f38.checkBox16.Checked == false) Column14.Visible = false;
            if (f38.checkBox4.Checked == false) Column15.Visible = false;
            if (f38.checkBox5.Checked == false) Column16.Visible = false;
            if (f38.checkBox14.Checked == false) Column17.Visible = false;
            if (f38.checkBox9.Checked == false) Column18.Visible = false;
            if (f38.checkBox10.Checked == false) Column19.Visible = false;
            if (f38.checkBox15.Checked == false) Column20.Visible = false;
            if (f38.checkBox30.Checked == false) Column21.Visible = false;
            if (f38.checkBox30.Checked == false) Column22.Visible = false;
            if (f38.checkBox30.Checked == false) Column23.Visible = false;
            if (f38.checkBox30.Checked == false) Column24.Visible = false;
            if (f38.checkBox31.Checked == false) Column25.Visible = false;
            if (f38.checkBox22.Checked == false) Column26.Visible = false;
            //القيمة المضافة//
            if (f38.checkBox3.Checked == false)
            {
                textBoxX7.Visible = false;
                textBoxX6.Visible = false;
                label18.Visible = false;
            }
              incalc = true;
            for (int z = 0; z < dataGridView1.Rows.Count; z++)
            {
                dataGridView1.Rows[z].HeaderCell.Value = (z + 1).ToString();
            }
        
            incalc = false;
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (incalc) return;
            incalc = true;

            if (e.RowIndex > -1)
            {
                label21.Text = dataGridView1[0, e.RowIndex].FormattedValue.ToString();
                dataGridView1[1, e.RowIndex].Value = (Val(dataGridView1[1, e.RowIndex].Value));
                dataGridView1[2, e.RowIndex].Value = (Val(dataGridView1[2, e.RowIndex].Value));
                dataGridView1[8, e.RowIndex].Value = (Val(dataGridView1[8, e.RowIndex].Value));
                dataGridView1[10, e.RowIndex].Value = (Val(dataGridView1[10, e.RowIndex].Value));
                dataGridView1[25, e.RowIndex].Value = (Val(dataGridView1[25, e.RowIndex].Value));
                dataGridView1[14, e.RowIndex].Value = (Val(dataGridView1[14, e.RowIndex].Value));
                dataGridView1[16, e.RowIndex].Value = (Val(dataGridView1[16, e.RowIndex].Value));

                if (e.ColumnIndex == 3)

                    dataGridView1[2, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) / Val(dataGridView1[1, e.RowIndex].Value));
                else
                    dataGridView1[3, e.RowIndex].Value = (Val(dataGridView1[1, e.RowIndex].Value) * Val(dataGridView1[2, e.RowIndex].Value));

                if (e.ColumnIndex == 9)

                    dataGridView1[8, e.RowIndex].Value = (Val(dataGridView1[9, e.RowIndex].Value) / Val(dataGridView1[3, e.RowIndex].Value)) * 100;
                else

                    dataGridView1[9, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) * Val(dataGridView1[8, e.RowIndex].Value)) / 100;

                if (e.ColumnIndex == 11)

                    dataGridView1[10, e.RowIndex].Value = (Val(dataGridView1[11, e.RowIndex].Value) / Val(dataGridView1[3, e.RowIndex].Value)) * 100;
                else

                    dataGridView1[11, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) * Val(dataGridView1[10, e.RowIndex].Value)) / 100;

                dataGridView1[4, e.RowIndex].Value = (Val(dataGridView1[3, e.RowIndex].Value) - Val(dataGridView1[9, e.RowIndex].Value) + Val(dataGridView1[11, e.RowIndex].Value));

                if (Column21.Visible == true)
                    if (Column22.Visible == true)
                        if (Column23.Visible == true)
                            if (Column24.Visible == true)

                                dataGridView1[1, e.RowIndex].Value = (Val(dataGridView1[21, e.RowIndex].Value) * Val(dataGridView1[22, e.RowIndex].Value) * Val(dataGridView1[23, e.RowIndex].Value) * Val(dataGridView1[24, e.RowIndex].Value));
                double dx1 = 0, dx2 = 0, dx3 = 0, dx4 = 0, dx5 = 0, dx6 = 0, dx7 = 0, dx8 = 0, dx9 = 0, dx10 = 0, dx11 = 0;

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx1 += Val(Rw.Cells[4].Value);

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx2 += Val(Rw.Cells[1].Value);
                label1.Text = ("الكميات : ") + dx2.ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx3 += Val(Rw.Cells[3].Value);
                textBoxX3.Text = dx3 + (".00").ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx4 += Val(Rw.Cells[9].Value);
                textBoxX5.Text = dx4 + (".00").ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx5 += Val(Rw.Cells[11].Value);
                textBoxX4.Text = dx5 + (".00").ToString();

                foreach (DataGridViewRow Rw in dataGridView1.Rows)
                    dx6 += Val(Rw.Cells[4].Value);
                dx7 += Val(textBoxX1.Text);

                textBoxX2.Text = dx6 - dx7 + (".00").ToString();

            }
            incalc = false;
        }

        private void Form103_KeyDown(object sender, KeyEventArgs e)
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

        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void vScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void Form103_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            textBox1.Focus();
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            comboBox3.Text = " آجل";
            comboBox2.Text = "ليرة سورية";

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0)
            {
                toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
                toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
            }
            else
                if (textBox20.Text.Length == 0)
                {
                    toolTip1.Show("يرجى ادخال اسم المستودع", textBox20);
                    toolTip1.Show("يرجى ادخال اسم المستودع", textBox20);
                }


        }

    }
}
