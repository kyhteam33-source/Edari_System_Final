using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data.SqlClient;

using System.Linq;
using System.Data;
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
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();

         public void CreateTree()
        {
            TreeNode MainHeader = new TreeNode("دليل الحسابات");
            
            treeView1.BeginUpdate();
            MainHeader.Tag =0;
            treeView1.Nodes.Add(MainHeader);
            AddSubNode(MainHeader);
            treeView1.EndUpdate();
            treeView1.ExpandAll();
            treeView1.Select();
        }
         public void AddSubNode(TreeNode Node)
         {

             DataView dv1 = vset.Tables["acc"].DefaultView;
             dv1.RowFilter = (string)("master =" + System.Convert.ToInt32(Node.Tag));

             foreach (DataRowView drLine in dv1)
             {
                 TreeNode SubNode = new TreeNode((string)((drLine["code"].ToString()) + "- " + drLine["Name"].ToString()));

                 SubNode.Tag = drLine["code"].ToString();

                 Node.Nodes.Add(SubNode);

                 SubNode.ImageIndex = Node.Level;


                // if (SubNode.Tag != string.Empty)
                 {
                     AddSubNode(SubNode);
                 }
             }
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

       

        private void treeView1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            vcon.Open();
            SqlDataAdapter vqry = new SqlDataAdapter("Select code,name,master,adress From acc", vcon);
            vset.Clear();
            vqry.Fill(vset, "acc");
            treeView1.Nodes.Clear();
            treeView1.BeginUpdate();

            TreeNode MainHeader = new TreeNode();

            MainHeader.Tag = 0;
            treeView1.Nodes.Add(MainHeader);
            AddSubNode(MainHeader);
            treeView1.EndUpdate();
            treeView1.ExpandAll();
            treeView1.Select();

            vcon.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //treeView1.Nodes.RemoveAt(treeView1.Nodes.IndexOf(treeView1.SelectedNode));
            treeView1.SelectedNode.Remove();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            treeView1.SelectedNode.Remove();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            vcon.Open();
            SqlDataAdapter vqry = new SqlDataAdapter("Select code,name,master From acc", vcon);
            vset.Clear();
            vqry.Fill(vset, "acc");
            treeView1.Nodes.Clear();
            treeView1.BeginUpdate();

            TreeNode MainHeader = new TreeNode("دليل الحسابات");

            MainHeader.Tag = 0;
            treeView1.Nodes.Add(MainHeader);

            AddSubNode(MainHeader);
            treeView1.EndUpdate();
            treeView1.ExpandAll();
            treeView1.Select();
            vcon.Close();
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

        private void دفترالاستاذToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show(this);
            f23.textBox1.Text = treeView1.SelectedNode.Text;
        }

        private void بطاقةالحسابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show(this);
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            treeView1.ExpandAll();
            treeView1.Select();
        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            Form23 f23 = new Form23();
            f23.Show(this);
            f23.textBox1.Text = treeView1.SelectedNode.Text;
        }

        private void buttonX1_Click_1(object sender, EventArgs e)
        {
            treeView1.CollapseAll();
            treeView1.Select();
        }

        private void Form14_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0) textBox1.Text = ("أدخل هنا ما تريد البحث عنه.");
            if (textBox1.Text == ("أدخل هنا ما تريد البحث عنه."))
                textBox1.ForeColor = Color.DarkGray;
        }

        private void Form14_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
         //   vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
          //  vcon.Open();
           // SqlDataAdapter vqry1 = new SqlDataAdapter("Select code,name,master,adress From acc", vcon);
            //vqry1.Fill(vset, "acc");
            // vqry1.Fill(vTable);
           // vcon.Close();
            //CreateTree();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Close();
        }
        //للحذف

        //tvMenu.Nodes.RemoveAt(tvMenu.Nodes.IndexOf(tvMenu.SelectedNode));  //Deletes selected node 

        //للاضافة : 

        //TreeNode newNode = new TreeNode();newNode.Text = "New Node"; 
        //tvMenu.Nodes.Add(newNode);  //Adds to root 
        //tvMenu.Nodes[tvMenu.Nodes.IndexOf(tvMenu.SelectedNode)].ChildNodes.Add(newNode);  //Adds as child to selected node 

        //للتحرير : 

        //tvMenu.Nodes[tvMenu.Nodes.IndexOf(tvMenu.SelectedNode)].Text = "NewText";  //Changes text of selected node  

    }
}
