using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form90 : Form
    {
        public Form90()
        {
            InitializeComponent();
        }
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
      

        private void ShowCurrentRecord()
        {
        }
        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }

       
        private void Form90_Load(object sender, EventArgs e)
        {
            string connectionString = "Server=DESKTOP-6F5NP8I\\SMS;Database=data;Integrated Security=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            // TODO: This line of code loads data into the 'dataDataSet.acc' table. You can move, or remove it, as needed.
            this.accTableAdapter.Fill(this.dataDataSet.acc);
            
        }
        
        private void Form90_Shown(object sender, EventArgs e)
        {
            string connectionString = "Server=DESKTOP-6F5NP8I\\SMS;Database=data;Integrated Security=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            
            }
            if (dataGridViewX1.RowCount == 0) label1.Show();
            if (dataGridViewX1.RowCount != 0) label1.Hide();
            comboBox1.Text = "رمز الحساب";
            if (dataGridViewX1.Rows.Count >= 10) vScrollBarAdv1.Enabled = true;
            if (dataGridViewX1.Rows.Count <= 9) vScrollBarAdv1.Enabled = false;
        
            
            DataTable dataTable = new DataTable();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            this.Close();
            f13.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

          
        }

        private void button9_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            
         }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewColumn column in dataGridViewX1.Columns)
            {

                column.SortMode = DataGridViewColumnSortMode.Automatic;
        }

        }

        private void dataGridViewX1_SelectionChanged(object sender, EventArgs e)
        {
            vScrollBarAdv1.Value = dataGridViewX1.FirstDisplayedScrollingRowIndex;
        }

        private void dataGridViewX1_Enter(object sender, EventArgs e)
        {
            
            
        }

        private void dataGridViewX1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            
              
        }

        private void dataGridViewX1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}


       

