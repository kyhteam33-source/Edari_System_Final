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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_SizeChanged(object sender, EventArgs e)
        {


        }

        private void Form4_Load(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();



        }

        private void Form4_Shown(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();



        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
