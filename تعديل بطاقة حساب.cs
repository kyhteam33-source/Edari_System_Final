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
    public partial class Form57 : Form
    {
        public Form57()
        {
            InitializeComponent();
        }
        SqlCommand cmd = new SqlCommand();
        SqlConnection vcon = new SqlConnection();
        DataTable vTable = new DataTable();
        DataSet vset = new DataSet();
        SqlDataAdapter vqry = new SqlDataAdapter();
        int rowposition = 0;
        private void button1_Click(object sender, EventArgs e)
        {
          
          /*  Form13 f13 = new Form13();
            SqlConnection vcon = new SqlConnection("Data Source=.;Initial Catalog=data;Integrated Security=True");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = vcon;
            if (f13.textBox7.Text == "") f13.textBox7.Text = "0";
            if (!(vTable.Rows.Count == 0))
            {
                cmd.CommandText = @" update acc set
                   
code = '" + f13.textBox1.Text + @"',
name = '" + f13.textBox2.Text + @"',
latin = '" + f13.textBox3.Text + @"', 
notes = '" + f13.textBox4.Text + @"',
tel = '" +f13. textBox5.Text + @"',
mail = '" +f13. textBox6.Text + @"',
master = '" +f13.textBox7.Text + @"',
final = '" + f13.textBox8.Text + @"',
adress = '" + f13.textBox9.Text + @"',
max = '" + f13.textBox10.Text + @"',
CVal= '" + f13.textBox11.Text + @"',
debit= '" + f13.textBox12.Text + @"',
credit= '" + f13.textBox13.Text + @"',
balance= '" + f13.textBox14.Text + @"',
tel1= '" + f13.textBox16.Text + @"',
tel2 = '" + f13.textBox17.Text + @"',
mobile = '" + f13.textBox18.Text + @"',
fax = '" + f13.textBox19.Text + @"', 
telex = '" + f13.textBox20.Text + @"',
mail2 = '" + f13.textBox21.Text + @"',
plase = '" + f13.textBox22.Text + @"',
street = '" + f13.textBox23.Text + @"',
boxcod = '" + f13.textBox24.Text + @"',
box = '" + f13.textBox25.Text + @"',
work = '" + f13.textBox26.Text + @"',
datils= '" + f13.textBox27.Text + @"',
path= '" + f13.textBox28.Text + @"',
type= '" + f13.comboBox1.Text + @"',
ctype= '" + f13.comboBox2.Text + @"',
price= '" + f13.comboBox3.Text + @"',
contry = '" + f13.comboBox4.Text + @"',
city = '" + f13.comboBox5.Text + @"', 
dep = '" + f13.radioButton1.Checked + @"', 
cre = '" + f13.radioButton2.Checked + @"', 
decr = '" + f13.radioButton3.Checked + @"', 
image = '" + f13.pictureBox1.Image + @"'

where no = " + f13.textBox15.Text;

                vcon.Open();

                int reff = cmd.ExecuteNonQuery();
                DataRow drNewRow = vTable.NewRow();
                try
                {
                    //                    vqry.Fill(vTable);
                    drNewRow = vTable.Rows.Add();
                    rowposition = vTable.Rows.Count - 1;
                //   this.ShowCurrentRecord();
                    vcon.Close();
                    MessageBox.Show(reff + "        تم تعديل البطاقة         ");
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message, "       حدث خطأ أثناء التعديل        ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
       */ }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
