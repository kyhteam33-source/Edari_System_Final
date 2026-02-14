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
    public partial class Form92 : Form
    {
        public Form92()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();

        public void CreateTree()
        {
            TreeNode MainHeader = new TreeNode("دليل المستودعات");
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

            DataView dv1 = vset.Tables["store"].DefaultView;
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

        private void Form92_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.InstalledInputLanguages[1];
         //   vcon.ConnectionString = "Data Source=.;Initial Catalog=data;Integrated Security=True";
          //  vcon.Open();
           // SqlDataAdapter vqry = new SqlDataAdapter("Select code,name,master From store", vcon);
            //vqry.Fill(vset, "store");
            // vqry1.Fill(vTable);
            //vcon.Close();
           // CreateTree();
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

        private void Form92_Click(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
        {
            vcon.Open();
            SqlDataAdapter vqry = new SqlDataAdapter("Select code,name,master From store", vcon);
            vset.Clear();
            vqry.Fill(vset, "store");
            treeView1.Nodes.Clear();
            treeView1.BeginUpdate();

            TreeNode MainHeader = new TreeNode("دليل المستودعات");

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
            treeView1.SelectedNode.Remove();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            treeView1.SelectedNode.Remove();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            vcon.Open();
            SqlDataAdapter vqry = new SqlDataAdapter("Select code,name,master From store", vcon);
            vset.Clear();
            vqry.Fill(vset, "store");
            treeView1.Nodes.Clear();
            treeView1.BeginUpdate();

            TreeNode MainHeader = new TreeNode("دليل المستودعات");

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

        
        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Form91 f91 = new Form91();
            f91.Show(this);
        }

        private void بطاقةالحسابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form91 f91 = new Form91();
            f91.Show(this);
            f91.textBox1.Text = treeView1.SelectedNode.Text;
        }

        private void buttonX2_Click(object sender, EventArgs e)
        {
            treeView1.ExpandAll();
            treeView1.Select();
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            treeView1.CollapseAll();
            treeView1.Select();
        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            Form91 f91 = new Form91();
            f91.Show(this);
            f91.textBox1.Text = treeView1.SelectedNode.Text;
        }

         private void button1_Click(object sender, EventArgs e)
        {
            Form91 f91 = new Form91();
            f91.Show(this);
        }
    }
}
