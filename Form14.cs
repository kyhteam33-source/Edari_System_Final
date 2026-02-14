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
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }

      
        private void Form14_Shown(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))

                textBox1.Text = ("");
            textBox1.ForeColor = Color.Black;
       
                     
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Black;
        }

       
        private void Form14_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database3DataSet.idaccount' table. You can move, or remove it, as needed.
            //this.idaccountTableAdapter.Fill(this.database3DataSet.idaccount);

        }

        private void Form14_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void treeView1_Click(object sender, EventArgs e)
        {
            
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        

        private void button6_Click(object sender, EventArgs e)
        {
            Close();
        }

        
    }
}
