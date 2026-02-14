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
    public partial class Form113 : Form
    {
        public Form113()
        {
            InitializeComponent();
        }

        private void Form113_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataDataSet.acc' table. You can move, or remove it, as needed.
            this.accTableAdapter.Fill(this.dataDataSet.acc);

        }
    }
}
