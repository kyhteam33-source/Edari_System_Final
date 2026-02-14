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
    public partial class Form78 : Form
    {
        public Form78()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            Close();
            f18.Close();
        }

        private void Form78_FormClosing(object sender, FormClosingEventArgs e)
        {
                       
                 
        }
    }
}
