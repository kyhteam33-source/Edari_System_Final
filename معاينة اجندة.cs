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
    public partial class Form96 : Form
    {
        public Form96()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form97 f97 = new Form97();
            f97.Show();
            f97.label3.Text = dateTimePicker1.Text;
            f97.label5.Text = dateTimePicker2.Text;
            Close();
          
        }
    }
}
