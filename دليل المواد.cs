using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;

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
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        DataSet vset2 = new DataSet();
        int rowposition = 0;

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
            textBox1.ForeColor = Color.Black;
        }

        private void Form19_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
        //    vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=true";
         //   vcon.Open();
          //  SqlDataAdapter vqry1 = new SqlDataAdapter("Select no,code,name,master From mt", vcon);
           // SqlDataAdapter vqry2 = new SqlDataAdapter("Select code,name,master from gr", vcon);
            //vqry1.Fill(vset, "mt");

            //vqry1.Fill(vTable);
        //    textBox15.Text = vTable.Rows[rowposition]["no"].ToString();
           // this.ShowCurrentRecord();
            //vTable = vset.Tables[0];
            //vqry2.Fill(vset2, "gr");

        //    vcon.Close();
         //   CreateTree();
        }
        public void CreateTree()
        {
            TreeNode MainHeader = new TreeNode("دليل المواد");

            treeView1.BeginUpdate();
            MainHeader.Tag = 0;
            treeView1.Nodes.Add(MainHeader);
            AddSubNode(MainHeader);
            treeView1.EndUpdate();
            treeView1.ExpandAll();
            treeView1.Select();
        }
        public void AddSubNode(TreeNode Node)
        {

            DataView dv1 = vset.Tables["mt"].DefaultView;
            DataView dv2 = vset2.Tables["gr"].DefaultView;
            dv1.RowFilter = (string)("master =" + System.Convert.ToInt32(Node.Tag));
            dv2.RowFilter = (string)("master =" + System.Convert.ToInt32(Node.Tag));

            foreach (DataRowView drLine in dv1)
            {
                TreeNode SubNode = new TreeNode((string)((drLine["code"] + " ".ToString()) + "- " + drLine["Name"].ToString()));

                SubNode.Tag = drLine["code"].ToString();
                textBox15.Text = drLine["no"].ToString();


                Node.Nodes.Add(SubNode);

                SubNode.ImageIndex = Node.Level;
                SubNode.StateImageIndex = Node.Level;
            }
            foreach (DataRowView drLine2 in dv2)
            {
                TreeNode SubNode = new TreeNode((string)((drLine2["code"] + " ".ToString()) + "- " + drLine2["Name"].ToString()));

                SubNode.Tag = drLine2["code"].ToString();

                Node.Nodes.Add(SubNode);

                SubNode.ImageIndex = Node.Level;

               // if (SubNode.Tag != string.Empty)
                {
                    AddSubNode(SubNode);
                    SubNode.ImageIndex = Node.Level;
                    SubNode.StateImageIndex = Node.Level;
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            treeView1.SelectedNode.Expand();
        }

        private void توToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView1.ExpandAll();
        }

        private void توسيعالكلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView1.SelectedNode.Collapse();
        }

        private void طيالكلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView1.CollapseAll();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            vcon.Open();
            SqlDataAdapter vqry = new SqlDataAdapter("Select code,name,master From mt", vcon);
            SqlDataAdapter vqry2 = new SqlDataAdapter("Select code,name,master From gr", vcon);
            vset.Clear();
            vset2.Clear();
            vqry.Fill(vset, "mt");
            vqry2.Fill(vset2, "gr");
            treeView1.Nodes.Clear();
            treeView1.BeginUpdate();

            TreeNode MainHeader = new TreeNode("دليل المواد");
            MainHeader.Tag = 0;
            treeView1.Nodes.Add(MainHeader);

            AddSubNode(MainHeader);
            treeView1.EndUpdate();
            treeView1.ExpandAll();
            treeView1.Select();
            vcon.Close();
        }
        private void ShowCurrentRecord()
        {
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            treeView1.SelectedNode.Remove();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;


            if (!(vTable.Rows.Count == 0))
            {
                try
                {
                    cmd.CommandText = " delete  from mt where no =" + textBox15.Text;
                    vcon.Open();
                    cmd.ExecuteNonQuery();
                    // rowposition = 0;
                    this.ShowCurrentRecord();
                    vcon.Close();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "    حدث خطأ أثناء الحذف     ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            DataView dv1 = vset.Tables["mt"].DefaultView;
            foreach (DataRowView drLine in dv1)
            {
               // TreeNode SubNode = new TreeNode((string)((drLine["no"] + " ".ToString())));
                SqlDataAdapter vqry1 = new SqlDataAdapter("Select no,code,name,master From mt", vcon);
                
                vqry1.Fill(vset, "mt");

                vqry1.Fill(vTable);
                textBox15.Text = vTable.Rows[rowposition]["no"].ToString();
                this.ShowCurrentRecord();
               
                //SubNode.Tag = drLine["no"].ToString();
                textBox15.Text = drLine["no"].ToString();
            }
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            treeView1.CollapseAll();
            treeView1.Select();
        }
        private void buttonX2_Click(object sender, EventArgs e)
        {
            treeView1.ExpandAll();
            treeView1.Select();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            vcon.Open();
            SqlDataAdapter vqry = new SqlDataAdapter("Select code,name,master From mt", vcon);
            SqlDataAdapter vqry2 = new SqlDataAdapter("Select code,name,master From gr", vcon);
            vset.Clear();
            vset2.Clear();
            vqry.Fill(vset, "mt");
            vqry2.Fill(vset2, "gr");
            treeView1.Nodes.Clear();
            treeView1.BeginUpdate();

            TreeNode MainHeader = new TreeNode("دليل المواد");
            MainHeader.Tag = 0;
            treeView1.Nodes.Add(MainHeader);

            AddSubNode(MainHeader);
            treeView1.EndUpdate();
            treeView1.ExpandAll();
            treeView1.Select();
            vcon.Close();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void بطاقةالحسابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form18 f18 = new Form18();
            f18.Show();
        }

    }

}