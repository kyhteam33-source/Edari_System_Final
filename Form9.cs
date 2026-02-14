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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }



        private void btnSelectFile_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(this.file.Text))
            {
               
            }
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                this.file.Text = sfd.FileName;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
             Close();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];


        }
        }
    }

