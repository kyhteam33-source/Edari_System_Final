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
    public partial class Form73 : Form
    {
        bool RtValue = false;
        public Form73()
        {
            InitializeComponent();
        }
        public bool ShowMe()
        {
            this.ShowDialog();
            return RtValue;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            RtValue = true;
            this.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            RtValue = false;
            Close();
        }
    }
}
