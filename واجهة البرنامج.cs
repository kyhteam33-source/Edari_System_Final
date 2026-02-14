using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Threading;
//
using System.Drawing;
using System.Data;
using Microsoft.Win32;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace WindowsFormsApplication1

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            bool firstInstance;

            // using Mutex
            Mutex mutex = new Mutex(true, "ProgramKey", out firstInstance);
            SqlConnection vCON = new SqlConnection();
            if (!firstInstance)
            {
                MessageBox.Show("       البرنامج مفتوح مسبقاً      ");
                Close();
            }

            InitializeComponent();
        }

        SqlConnection vcon = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        DataTable vTable1 = new DataTable();
        DataTable vTable2 = new DataTable();
        DataTable vTable3 = new DataTable();
        DataSet vset1 = new DataSet();
        DataSet vset2 = new DataSet();
        DataSet vset3 = new DataSet();
        //  DataSet vset4 = new DataSet();

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form12 f12 = new Form12();
            f12.Show(this);
        }


        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form9 f9 = new Form9();
            f9.ShowDialog();
        }
        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            Form32 f32 = new Form32();
            f32.ShowDialog();
        }



        private void copyToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {

        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox1 a1 = new AboutBox1();

            a1.ShowDialog();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("هل تريد فعلاً الخروج من البرنامج ؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.No)
                e.Cancel = true;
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




        private void دليلالحساباتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form14 f92 = new Form14();
            f92.Show(this);
        }




        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
        }



        private void Form1_Shown(object sender, EventArgs e)
        {
            vcon.ConnectionString = @"Data Source=DESKTOP-6F5NP8N\SMS;Initial Catalog=data;Integrated Security=True";

           // SqlDataAdapter vqry1 = new SqlDataAdapter("Select code,name,master From acc", vcon);
           // SqlDataAdapter vqry2 = new SqlDataAdapter("Select no,code,name,master From mt", vcon);
            //SqlDataAdapter vqry3 = new SqlDataAdapter("Select code,name,master from gr", vcon);
         //   SqlDataAdapter vqry4 = new SqlDataAdapter("Select code,name,master from store", vcon);
         //   vqry1.Fill(vset1, "acc");
            //vqry2.Fill(vset2, "mt");
            //vqry3.Fill(vset3, "gr");
          //  vqry4.Fill(vset4, "store");

         //   vqry1.Fill(vTable1);
            //vqry2.Fill(vTable2);
            //vqry3.Fill(vTable3);
            //vqry4.Fill(vTable4);


            vcon.Close();
          
            if (label6.Text == "الجمعة") label6.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label6.ForeColor = Color.Red;
            if (label6.Text == "الجمعة") label1.ForeColor = Color.Red;
            if (label6.Text == "الاحد") label1.ForeColor = Color.Red;

        }

        private void newToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show(this);
        }


        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            Form38 f38 = new Form38();
            f38.ShowDialog(this);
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



        private void newToolStripButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void cutToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {

        }



        private void toolStripButton6_Click_2(object sender, EventArgs e)
        {

        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton11_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton12_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton13_Click(object sender, EventArgs e)
        {

        }

        private void ثوابتالإيصالاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            form85 f85 = new form85();
            f85.ShowDialog();
        }

        private void toolStripMenuItem20_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show();
        }


        private void undoToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show(this);
        }

        private void toolStripMenuItem6_Click_1(object sender, EventArgs e)
        {
            Form7 F7 = new Form7();
            F7.Show(this);
        }

        private void toolStripMenuItem10_Click_1(object sender, EventArgs e)
        {
            Form8 F8 = new Form8();
            F8.Show(this);
        }

        private void redoToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            Form22 f22 = new Form22();
            f22.Show(this);
        }

        private void cutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form11 f11 = new Form11();
            f11.Show(this);
        }

        private void إToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            form10 f10 = new form10();
            f10.Show(this);
        }

        private void timer1_Tick(object sender, EventArgs e)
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

        private void إدخالتصحيححسابToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show(this);
        }

        private void دليلالحساباتToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form14 f92 = new Form14();
            f92.Show(this);
        }

        private void سندالقيدالأفتتاحيToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form15 f15 = new Form15();
            f15.Show(this);
        }

        private void newToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show(this);
        }

        private void openToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form25 F25 = new Form25();
            F25.Show(this);
        }

        private void saveAsToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {

            Form27 f27 = new Form27();
            f27.Show(this);
        }

        private void toolStripMenuItem8_Click_1(object sender, EventArgs e)
        {

            Form103 f103 = new Form103();
            f103.Show(this);
        }

        private void redoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form40 f40 = new Form40();
            f40.Show(this);
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form41 f41 = new Form41();
            f41.Show(this);
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form42 f42 = new Form42();
            f42.Show(this);
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Form16 f16 = new Form16();
            f16.Show(this);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Form30 f30 = new Form30();
            f30.Show(this);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

            Form29 f29 = new Form29();
            f29.Show(this);
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form17 f17 = new Form17();
            f17.Show(this);
        }


        private void بطاقةمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            f18.Show(this);
        }

        private void toolStripMenuItem11_Click_1(object sender, EventArgs e)
        {
            Form20 f20 = new Form20();
            f20.Show(this);
        }

        private void شجرةالمودToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form19 f19 = new Form19();
            f19.Show(this);
        }


        private void جردالمستودعToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form36 f36 = new Form36();
            f36.Show(this);
        }

        private void المستودعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form12 f12 = new Form12();
            f12.Show(this);
        }

        private void openToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form12 f12 = new Form12();
            f12.Show(this);
        }

        private void toolStripMenuItem4_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            Form43 f43 = new Form43();
            f43.Show(this);
        }

        private void toolStripMenuItem12_Click_1(object sender, EventArgs e)
        {
            Form32 f32 = new Form32();
            f32.ShowDialog();
        }

        private void saveToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
        }

        private void saveAsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
        }

        private void toolStripMenuItem9_Click_1(object sender, EventArgs e)
        {
            Form38 f38 = new Form38();
            f38.ShowDialog(this);
        }

        private void إدخالإيصالToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show(this);
        }

        private void ثوابتالإيصالاتToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            form85 f85 = new form85();
            f85.ShowDialog();
        }

        private void aboutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AboutBox1 a1 = new AboutBox1();

            a1.ShowDialog();
        }




        private void openToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void saveToolStripButton_Click_1(object sender, EventArgs e)
        {
            Form27 f27 = new Form27();
            f27.Show(this);

        }



        private void copyToolStripButton_Click_1(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
        }


        private void buttonItem34_Click(object sender, EventArgs e)
        {
            form10 f10 = new form10();
            f10.ShowDialog();
        }

        private void buttonItem35_Click(object sender, EventArgs e)
        {
            Form22 f22 = new Form22();
            f22.Show(this);
        }

        private void buttonItem36_Click(object sender, EventArgs e)
        {
            Form11 f11 = new Form11();
            f11.Show(this);
        }

        private void buttonItem37_Click(object sender, EventArgs e)
        {
            Form14 f92 = new Form14();
            f92.Show(this);
        }

        private void buttonItem38_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show(this);
        }

        private void buttonItem39_Click(object sender, EventArgs e)
        {
            Form25 f25 = new Form25();
            f25.Show(this);
        }

        private void buttonItem40_Click(object sender, EventArgs e)
        {
            Form27 f27 = new Form27();
            f27.Show(this);
        }

        private void buttonItem41_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show(this);
        }

        private void buttonItem42_Click(object sender, EventArgs e)
        {
            Form20 f20 = new Form20();
            f20.Show(this);
        }

        private void buttonItem43_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            f18.Show(this);
        }

        private void buttonItem44_Click(object sender, EventArgs e)
        {
            Form19 f19 = new Form19();
            f19.Show(this);
        }

        private void buttonItem45_Click(object sender, EventArgs e)
        {
            Form103 f103 = new Form103();
            f103.Show();
        }

        private void buttonItem46_Click(object sender, EventArgs e)
        {
            Form30 f30 = new Form30();
            f30.Show(this);
        }

        private void buttonItem47_Click(object sender, EventArgs e)
        {
            Form36 f36 = new Form36();
            f36.Show(this);
        }

        private void buttonItem48_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
        }

        private void buttonItem49_Click(object sender, EventArgs e)
        {
            Form32 f32 = new Form32();
            f32.ShowDialog();
        }

        private void buttonItem50_Click(object sender, EventArgs e)
        {
            Form38 f38 = new Form38();
            f38.Show(this);
        }

        private void buttonItem53_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show(this);
        }

        private void barSolutionExplorer_ItemClick(object sender, EventArgs e)
        {

        }

        private void bar2_PopupShowing(object sender, EventArgs e)
        {

            //treeView1.SelectedNode = treeView1.Nodes(0);
        }


        public void CreateTree()
        {
            vcon.Close();
 

}
        private void الموادالمتجاوزةللحدToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form91 f91 = new Form91();
            f91.Show(this);
        }

        private void دليلالمستودعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form92 f92 = new Form92();
            f92.Show(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form10 f10 = new form10();
            f10.ShowDialog();
        }

        private void panelEx1_Click(object sender, EventArgs e)
        {

        }

        private void saveToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form98 f98 = new Form98();
            f98.Show(this);
        }

        private void printPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void المتاجرةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form99 f99 = new Form99();
            f99.Show(this);

        }

        private void الأرباحوالخسائرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form100 f100 = new Form100();
            f100.Show(this);
        }

        private void bar1_ItemClick(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton12_Click_1(object sender, EventArgs e)
        {
            Form103 f103 = new Form103();
            f103.Show(this);
        }

        private void toolStripMenuItem18_Click(object sender, EventArgs e)
        {
            Form104 f104 = new Form104();
            f104.Show();
        }

        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            Form105 f105 = new Form105();
            f105.Show();
        }

        private void التشغيلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form106 f106 = new Form106();
            f106.Show();
        }
        

        private void button2_Click_1(object sender, EventArgs e)
        {


            string connectionString = "Server=localhost\\SMS;Database=data;Integrated Security=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("تم الاتصال بنجاح!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("خطأ في الاتصال: " + ex.Message);
                }
            }
        }

        private void formToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form113 f113 = new Form113();
            f113.Show();
        }
    }
}
