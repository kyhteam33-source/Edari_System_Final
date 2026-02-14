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
    public partial class Form13 : Form
    {
        public Form13()
        {
            InitializeComponent();
        }


        private void button7_Click(object sender, EventArgs e)
        {
            Form74 f74 = new Form74();
            if (textBox1.Text == "") Close();
            else
                f74.ShowDialog();
        }

        private void Form13_Shown(object sender, EventArgs e)
        {

//            idaccountBindingSource.MoveLast();
            textBox1.Focus();
            radioButton1.Checked = true;
            //button3.Enabled = false;
            //button9.Enabled = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0)
                textBox1.Focus();
            else
                idtreeBindingSource.AddNew();
           }

        private void button10_Click(object sender, EventArgs e)
        {
            button3.Enabled = true;
            button9.Enabled = true;
        }

        private void button11_Click(object sender, EventArgs e)
        {

            if (textBox1.Text.Length == 0)
                toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
            else
                idtreeTableAdapter.Update(database1DataSet1);  
            //table1BindingSource.AddNew();
            //table1TableAdapter.Update(newDataSet);
                 
                                  
   // if (textBox1.Text == "") toolTip1.ToolTipTitle = "الحقل فارغ";
         
       //    toolTip1.SetToolTip(textBox1, "يرجى ادخال اسم الحساب");
                

//          toolTip1.ToolTipTitle="";
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.file.Text))
            {

            }
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                this.file.Text = ofd.FileName;
                pictureBox1.Select();
            }
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet1.idtree' table. You can move, or remove it, as needed.
            this.idtreeTableAdapter.Fill(this.database1DataSet1.idtree);
            
            this.table1TableAdapter.Fill(this.newDataSet.Table1);
            
            
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
            
         }

        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            if ((m.Msg == 0x100) && (k == Keys.Return))
            {
                SendKeys.Send("\t");
                return true;
            }
            return base.ProcessCmdKey(ref m, k);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form57 f57 = new Form57();
            f57.ShowDialog();
      
            //idaccountBindingSource.EndEdit();
  //          idaccountTableAdapter.Update(database3DataSet1);
    //       idaccountBindingSource.AddNew();


                    }

       
        private void button9_Click(object sender, EventArgs e)
        {
            Form45 f45 = new Form45();
            if (textBox3.Text == "") textBox1.Focus();
            else
                f45.ShowDialog();
        //if (MessageBox.Show(" سيتم حذف البطاقة الحالية هل أنت متأكد .. ؟ ", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
          //  {
//                idaccountBindingSource.RemoveCurrent();
  //              idaccountTableAdapter.Update(database3DataSet1);
    //            idaccountBindingSource.AddNew();
               
            //}


        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            Form5 f4 = new Form5();
          
            f4.Show(this);
            
//            idaccountBindingSource.Filter = "name like'%" + textBox4.Text + "%'";

        }

       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            toolTip1.RemoveAll();
        }

      

        private void حفظToolStripMenuItem1_Click(object sender, EventArgs e)
        {
              
            if (textBox1.Text.Length == 0)
                toolTip1.Show("يرجى ادخال اسم الحساب", textBox1);
            else

            //idaccountBindingSource.AddNew();
            textBox1.Focus();
        }

        private void بحثToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //idaccountBindingSource.Filter = "name like'%" + textBox4.Text + "%'";

        }

        private void button5_Click(object sender, EventArgs e)
        {

            table1BindingSource.RemoveCurrent();
            table1TableAdapter.Update(newDataSet);
            
            
           
        }

      
      
    }
}