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
    public partial class Form19 : Form
    {
        public Form19()
        {
            InitializeComponent();
        }

       

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");

            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه.")) textBox1.ForeColor = Color.DarkGray;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            textBox1.ForeColor = Color.Black;
        }

        private void Form19_Shown(object sender, EventArgs e)
        {
            textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            textBox1.ForeColor = Color.DarkGray;
        }

        private void Form19_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;

        }

        private void treeView1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");

            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه.")) textBox1.ForeColor = Color.DarkGray;
            
            
            
        }

        private void treeView2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");

            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه.")) textBox1.ForeColor = Color.DarkGray;

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
         if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه.")) textBox1.Text = ("");
        }

        private void Form19_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }
    }
}
