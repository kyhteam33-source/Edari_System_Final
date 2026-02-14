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
    public partial class Form1 : Form
  {
        public Form1()
        {
           
            InitializeComponent();
        }
  

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
            
            
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form12 f12 = new Form12();
            f12.Show(this);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form9 f9 = new Form9();
            f9.ShowDialog();
            
           
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form17 f17 = new Form17();
            f17.Show(this);
        }

      
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form41 f41 = new Form41();
            f41.Show(this);
               
        }

        private void fileToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void editToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

      

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripButton_Click(object sender, EventArgs e)
        {

        }

       
        private void pasteToolStripButton_Click_1(object sender, EventArgs e)
        {

        }
        
        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            form10 f10 = new form10();
            f10.Show(this);
        }

        private void toolStrip1_ItemClicked_6(object sender, ToolStripItemClickedEventArgs e)
        {

       }
     
        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form40 f40 = new Form40();
            f40.Show(this);
        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            form10 f10 = new form10();
            f10.Show(this);
        }

        private void copyToolStripButton_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
            
         
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            Form39 f39 = new Form39();
            f39.Show(this);
       }

        private void سندالقيدالأفتتاحيToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form15 f15 = new Form15();
            f15.Show(this);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Form30 f30 = new Form30();
            f30.Show(this);
        }

        private void جردالموادToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form42 f42 = new Form42();
            f42.Show(this);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox1 a1 = new AboutBox1();

            a1.ShowDialog();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
          //  if (MessageBox.Show("هل تريد فعلاً الخروج من البرنامج ؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.No)
           //     e.Cancel = true;
        }




        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];

            label1.Text = DateTime.Now.Day.ToString();
            label2.Text = DateTime.Now.Month.ToString();
            label3.Text = DateTime.Now.Year.ToString();
            label4.Text = DateTime.Now.ToString("hh:mm:ss");
            label5.Text = DateTime.Now.ToString("MMM");
            label6.Text = DateTime.Now.ToString("dddd");
            if (label6.Text == "الجمعة") label6.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label6.ForeColor = Color.Red;
            if (label6.Text == "السبت") label6.ForeColor = Color.Black;
            if (label6.Text == "الاثنين") label6.ForeColor = Color.Black;
            if (label6.Text == "الثلاثاء") label6.ForeColor = Color.Black;
            if (label6.Text == "الاربعاء") label6.ForeColor = Color.Black;
            if (label6.Text == "الخميس") label6.ForeColor = Color.Black;

            if (label6.Text == "الجمعة") label1.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label1.ForeColor = Color.Red;
            if (label6.Text == "السبت") label1.ForeColor = Color.Black;
            if (label6.Text == "الاثنين") label1.ForeColor = Color.Black;
            if (label6.Text == "الثلاثاء") label1.ForeColor = Color.Black;
            if (label6.Text == "الاربعاء") label1.ForeColor = Color.Black;
            if (label6.Text == "الخميس") label1.ForeColor = Color.Black;

          
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }


        private void printPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void undoToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            Form6 f6 = new Form6();
            f6.Show(this);
            
        }

        private void menuStrip1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Form7 F7 = new Form7();
            F7.Show(this);
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            Form8 f8 = new Form8();
            f8.Show(this);
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
          
            Close();

          
        }

        private void إToolStripMenuItem_Click(object sender, EventArgs e)
        {

            form10 f10 = new form10();
            f10.ShowDialog();
        }

        private void cutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form11 f11 = new Form11();
            f11.Show(this);

            
        }

        private void إدخالتصحيححسابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show(this);
        }

        private void دليلالحساباتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form14 f14=new Form14();
            f14.Show(this);
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Form16 f16 = new Form16();
            f16.Show(this);
        }

        private void openToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form25 F25 = new Form25();
            F25.Show(this);

        }

        private void بطاقةمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
                
            f18.Show(this);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
        }

      

        private void Form1_Shown(object sender, EventArgs e)
        {
            if (label6.Text == "الجمعة") label6.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label6.ForeColor = Color.Red;
            if (label6.Text == "الجمعة") label1.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label1.ForeColor = Color.Red;
           
        }

        private void toolStripContainer1_ContentPanel_Load_2(object sender, EventArgs e)
        {

        }

        private void شجرةالمودToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form19 f19 = new Form19();
            f19.Show(this);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            Form20 f20 = new Form20();
            f20.Show(this);
        }

        private void redoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form22 f22 = new Form22();
            f22.Show(this);
        }

        private void newToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show(this);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void saveAsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form27 f27 = new Form27();
            f27.Show(this);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form29 f29 = new Form29();
            f29.Show(this);
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.Day.ToString();
            label2.Text = DateTime.Now.Month.ToString();
            label3.Text = DateTime.Now.Year.ToString();
            label4.Text = DateTime.Now.ToString("hh:mm:ss");
            label5.Text = DateTime.Now.ToString("MMM");
            label6.Text = DateTime.Now.ToString("dddd");
            if (label6.Text == "الجمعة") label6.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label6.ForeColor = Color.Red;
            if (label6.Text == "السبت") label6.ForeColor = Color.Black;
            if (label6.Text == "الاثنين") label6.ForeColor = Color.Black;
            if (label6.Text == "الثلاثاء") label6.ForeColor = Color.Black;
            if (label6.Text == "الاربعاء") label6.ForeColor = Color.Black;
            if (label6.Text == "الخميس") label6.ForeColor = Color.Black;
            if (label6.Text == "الجمعة") label1.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label1.ForeColor = Color.Red;
            if (label6.Text == "السبت") label1.ForeColor = Color.Black;
            if (label6.Text == "الاثنين") label1.ForeColor = Color.Black;
            if (label6.Text == "الثلاثاء") label1.ForeColor = Color.Black;
            if (label6.Text == "الاربعاء") label1.ForeColor = Color.Black;
           if (label6.Text == "الخميس") label1.ForeColor = Color.Black;
      }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void حركةمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
         }

        private void جردالمستودعToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form36 f36 = new Form36();
            f36.Show(this);

        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            Form38 f38 = new Form38();
            f38.Show(this);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form43 f43 = new Form43();
            f43.Show(this);
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            Form32 f32 = new Form32();
            f32.ShowDialog();
        }

        private void إدخالإيصالToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show(this);
        }

        private void printToolStripButton_Click(object sender, EventArgs e)
        {
           
        }
      
        }
        }
