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
    public partial class Form36 : Form
    {
        public Form36()
        {
            InitializeComponent();
        }

        private void Form36_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
            
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form37 f37 = new Form37();
            f37.Show(this);
            if (textBox1.Text == "") f37.label3.Text = "جميع المستودعات ";
            else
            f37.label3.Text = textBox1.Text;
            f37.label2.Text ="   من تاريخ   " + dateTimePicker1.Text + "   ولغاية   " + dateTimePicker2.Text;




        }

    }
}
