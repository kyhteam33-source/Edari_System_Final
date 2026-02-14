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
    public partial class Form95 : Form
    {
        public Form95()
        {
            InitializeComponent();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value = progressBar1.Value + 5;
            if (progressBar1.Value >= 100)
            {
            
                Timer1.Enabled = false;
                progressBar1.Value = 0;

                               
                Close();
            }
        }

        private void Form95_Shown(object sender, EventArgs e)
        {
            Timer1.Enabled = true;
        }

        private void Form95_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
