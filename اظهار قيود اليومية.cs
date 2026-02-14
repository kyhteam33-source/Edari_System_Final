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
    public partial class Form22 : Form
    {
        Form21 f21 = new Form21();

        public Form22()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            Form21 f21 = new Form21();
            f21.Show(this);
            f21.dataGridViewX1.Columns[4].Visible = checkBox2.Checked;
            f21.dataGridViewX1.Columns[5].Visible = checkBox3.Checked;
            f21.dataGridViewX1.Columns[6].Visible = checkBox4.Checked;
            f21.dataGridViewX1.Columns[7].Visible = checkBox5.Checked;
            f21.dataGridViewX1.Columns[8].Visible = checkBox6.Checked;
            f21.dataGridViewX1.Columns[9].Visible = checkBox7.Checked;

            if (checkBox1.Checked == true)
            {
                f21.label3.Text = textBox1.Text;

                f21.label5.Text = textBox2.Text;

                f21.label2.Text = "من الرقم";

                f21.label4.Text = "إلى الرقم";

                f21.label3.Text = dateTimePicker1.Text;

                f21.label5.Text = dateTimePicker2.Text;

                f21.label2.Text = " اعتباراً من ";

                f21.label4.Text = " ولغاية ";
            }
         }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

           if (checkBox1.Checked == true)
                textBox1.Enabled = true;
            textBox2.Enabled = true;
            label3.Enabled = true;
            label4.Enabled = true;
            if (checkBox1.Checked == false)
                textBox1.Enabled = false;
            if (checkBox1.Checked == false)
                textBox2.Enabled = false;
            if (checkBox1.Checked == false)
                label3.Enabled = false;
            if (checkBox1.Checked == false)
                label4.Enabled = false;
        }

        private void Form22_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            button1.Focus();
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            label3.Enabled = false;
            label4.Enabled = false;
        }

        private void checkBox1_CheckStateChanged(object sender, EventArgs e)
        {



        }
        
        private void button2_Leave(object sender, EventArgs e)
        {

        }

       
        private void button1_Leave(object sender, EventArgs e)
        {
            
        }

        private void Form22_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
        }
    }
}