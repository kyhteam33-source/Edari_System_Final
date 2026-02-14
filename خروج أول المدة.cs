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
    public partial class Form74 : Form
    {
        bool RtValue = false;
        public Form74()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RtValue = true;
            this.Close();
            
        }

        public bool ShowMe()
        {
            this.ShowDialog();
            return RtValue;
        }
        private void Form74_FormClosing(object sender, FormClosingEventArgs e)
        {
           
        }

        private void Form74_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        private void Form74_Load(object sender, EventArgs e)
        {
            button1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RtValue = false;
            Close();
        }
    }
}
