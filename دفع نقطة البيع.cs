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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Shown(object sender, EventArgs e)
        {

            
            Form2 f2 = new Form2();
        }

        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        

        private void Form3_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            double b1 = 0, b2 = 0, b3 = 0;
            if ((textBox1.Text.Length>0)&&(textBox2.Text.Length>0))
            
            b1 = Convert.ToDouble(textBox1.Text);
            b2 = Convert.ToDouble(textBox2.Text);
            b3 = b2 - b1;
            textBox3.Text = b3.ToString();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

            double b1 = 0, b2 = 0, b3 = 0;
            if ((textBox1.Text.Length > 0) && (textBox2.Text.Length > 0))

                b1 = Convert.ToDouble(textBox1.Text);
            b2 = Convert.ToDouble(textBox2.Text);
            b3 = b2 - b1;
            textBox3.Text = b3.ToString();
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {

            double b1 = 0, b2 = 0, b3 = 0;
            if ((textBox1.Text.Length > 0) && (textBox2.Text.Length > 0))

                b1 = Convert.ToDouble(textBox1.Text);
            b2 = Convert.ToDouble(textBox2.Text);
            b3 = b2 - b1;
            textBox3.Text = b3.ToString();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {

            double b1 = 0, b2 = 0, b3 = 0;
            if ((textBox1.Text.Length > 0) && (textBox2.Text.Length > 0))

                b1 = Convert.ToDouble(textBox1.Text);
            b2 = Convert.ToDouble(textBox2.Text);
            b3 = b2 - b1;
            textBox3.Text = b3.ToString();
        }

     

        private void اغلاقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ملفToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void اغلاقToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
