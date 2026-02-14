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
    public partial class Form23 : Form
    {
        public Form23()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            Form24 f24 = new  Form24();
            f24.Show(this);
            f24.label11.Text = textBox1.Text;
            f24.label13.Text = textBox1.Text +"  من تاريخ  "+dateTimePicker1.Text + "  ولغاية  " + dateTimePicker2.Text;
            if (checkBox3.Checked == true) f24.label15.Visible=true;
           // if (checkBox3.Checked == true) f24.label15.Text = f13.textBox11.Text;
            if (checkBox3.Checked == false) f24.label15.Visible = false;
                



        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            Close();
        }

        private void Form23_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            button1.Focus();
        }

       
        private void Form23_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Text = DateTime.Now.ToLongDateString();
            dateTimePicker2.Text = DateTime.Now.ToLongDateString();
        }
    }
}
