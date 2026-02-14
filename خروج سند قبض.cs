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
    public partial class Form71 : Form
    {
        bool RtValue = false;
        public Form71()
        {
            InitializeComponent();
        }
        public bool ShowMe()
        {
            this.ShowDialog();
            return RtValue;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            RtValue = false;
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RtValue = true;
            this.Close();
        }

        private void Form71_Load(object sender, EventArgs e)
        {
            button1.Focus();
        }
    }
}
