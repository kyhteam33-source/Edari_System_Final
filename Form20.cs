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
    public partial class Form20 : Form
    {
        public Form20()
        {
            InitializeComponent();
        }

       
        private void button7_Click(object sender, EventArgs e)
        {
            Form79 f79 = new Form79();
            f79.ShowDialog();
        }

         private void Form20_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            textBox1.Focus();
        }

        private void Form20_KeyDown(object sender, KeyEventArgs e)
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
            Form50 f50 = new Form50();
            f50.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form62 f62 = new Form62();
            f62.ShowDialog();

        }

       

        
    }
}
