using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;

using System.Design;
using System.Xml;
using System.Text;
using System.Deployment;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Rendering;

namespace WindowsFormsApplication1
{
    public partial class Form31 : Form
    {
        public Form31()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
                   
        private void Form31_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void Form31_Load(object sender, EventArgs e)
        {

            hScrollBarAdv1.Enabled = false;
            if (dataGridViewX1.RowCount < 26) vScrollBarAdv1.Enabled = false;
            else
            vScrollBarAdv1.Enabled = true;
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
            dataGridViewX1.Focus();
            
        }
       

        private void Form31_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
            SqlDataAdapter vqry = new SqlDataAdapter("Select * From acc", vcon);
            SqlCommandBuilder vbuilder = new SqlCommandBuilder(vqry);
        }
        private void hScrollBarAdv1_ValueChanged(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = hScrollBarAdv1.Value;
        }
        private bool m_ColorSelected = true;
       private eOffice2007ColorScheme m_BaseColorScheme = eOffice2007ColorScheme.Black;
        private void buttonX1_Click(object sender, EventArgs e)
        {
            if (colorPickerDropDown1.Expanded)
           
                
                m_ColorSelected = false;

                       else
            {
                if (!m_ColorSelected)
                {
                    RibbonPredefinedColorSchemes.ChangeOffice2007ColorTable(m_BaseColorScheme);
                }
            }
               

                RibbonPredefinedColorSchemes.ChangeOffice2007ColorTable(m_BaseColorScheme);
            
            RibbonPredefinedColorSchemes.ChangeOffice2007ColorTable(DevComponents.DotNetBar.Rendering.eOffice2007ColorScheme.Black);
        }
        
      
        private void hScrollBarAdv1_ValueChanged_1(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingColumnIndex = hScrollBarAdv1.Value;
        }


        private void vScrollBarAdv1_ValueChanged_1(object sender, EventArgs e)
        {
            dataGridViewX1.FirstDisplayedScrollingRowIndex = vScrollBarAdv1.Value;
        }

        private void dataGridViewX1_SelectionChanged_1(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void dataGridViewX1_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

       

        private void label12_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {

            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panelEx1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void توسيعالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hScrollBarAdv1.Enabled = true;
            Column1.MinimumWidth = (85);
            Column2.MinimumWidth = (85);
            Column3.MinimumWidth = (220);
            Column4.MinimumWidth = (210);
            Column5.MinimumWidth = (130);
            Column6.MinimumWidth = (130);
            Column7.MinimumWidth = (75);
            Column8.MinimumWidth = (100);
            Column9.MinimumWidth = (85);
            Column10.MinimumWidth = (90);
            Column11.MinimumWidth = (75);
            Column12.MinimumWidth = (90);

            //       Column1.MinimumWidth = (65);
            //     Column2.MinimumWidth = (72);
            //   Column3.MinimumWidth = (172);
            // Column4.MinimumWidth = (165);
            //       Column5.MinimumWidth = (100);
            //     Column6.MinimumWidth = (100);
            // Column7.MinimumWidth = (50);
            //   Column8.MinimumWidth = (71);
            // Column9.MinimumWidth = (60);
            //    Column10.MinimumWidth = (75);
            //  Column11.MinimumWidth = (50);
            //   Column12.MinimumWidth = (44);
            //  hScrollBarAdv1.Enabled = false;
                
        }

        private void خطوطالجدولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridViewX1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
        }

        private void دفترالاستاذToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show(this);
        }

        private void بطاقةالحسابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show(this);
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show();
        }

        
    }
}
