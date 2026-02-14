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
    public partial class Form30 : Form
    {
        public Form30()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

       

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox8.Checked == true) checkBox14.Checked = true;
            if (checkBox8.Checked == true) checkBox7.Checked = true;
            if (checkBox8.Checked == true) checkBox6.Checked = true;
            if (checkBox8.Checked == true) checkBox13.Checked = true;
            if (checkBox8.Checked == true) checkBox9.Checked = true;
        }

        private void Form30_Load(object sender, EventArgs e)
        {
            button1.Focus();
               textBox2.Visible = false;
               textBox3.Visible = false;
               label7.Visible = false;
               label8.Visible = false;



        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Enabled == true) dateTimePicker1.Visible = false;
            if (radioButton2.Enabled == true) dateTimePicker2.Visible = false;
            if (radioButton2.Enabled == true) label1.Visible = false;
            if (radioButton2.Enabled == true) label2.Visible = false;
            if (radioButton2.Enabled == true) textBox2.Visible = true;
            if (radioButton2.Enabled == true) textBox3.Visible = true;
            if (radioButton2.Enabled == true) label7.Visible = true;
            if (radioButton2.Enabled == true) label8.Visible = true;
            
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Enabled == true) textBox2.Visible = false;
            if (radioButton1.Enabled == true) textBox3.Visible = false;
            if (radioButton1.Enabled == true) label7.Visible = false;
            if (radioButton1.Enabled == true) label8.Visible = false;
            if (radioButton1.Enabled == true) label2.Visible = true;
            if (radioButton1.Enabled == true) label1.Visible = true;
            if (radioButton1.Enabled == true) dateTimePicker1.Visible = true;
            if (radioButton1.Enabled == true) dateTimePicker2.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form31 f31 = new Form31();
            f31.Show(this);
            if (textBox1.Text == "") f31.label12.Text = "جميع الحسابات ";
            else
                f31.label12.Text=textBox1.Text;
            if (radioButton1.Checked == true) f31.label2.Text = "   من تاريخ   " + dateTimePicker2.Text + "   ولغاية   " + dateTimePicker1.Text;
            if (radioButton2.Checked == true) f31.label2.Text = "  من الرقم   " + textBox2.Text + "   إلى الرقم   " + textBox3.Text;

                    


        }

        private void Form30_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
