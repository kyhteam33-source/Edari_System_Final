using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form26 : Form
    {
        private string strConn = @"Data Source=.\SQLEXPRESS;Initial Catalog=data;Integrated Security=True;TrustServerCertificate=True";

        public Form26()
        {
            InitializeComponent();
        }

        // --- زرار Excel (button5) ---
        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel Files|*.xls;*.xlsx" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string excelConn = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties='Excel 12.0 Xml;HDR=YES;'", ofd.FileName);
                    using (OleDbConnection exConn = new OleDbConnection(excelConn))
                    {
                        exConn.Open();
                        OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [Sheet1$]", exConn);
                        DataTable dt = new DataTable();
                        oda.Fill(dt);
                        using (SqlConnection sConn = new SqlConnection(strConn))
                        {
                            sConn.Open();
                            new SqlCommand("DELETE FROM acc", sConn).ExecuteNonQuery();
                            foreach (DataRow r in dt.Rows)
                            {
                                if (r["الرقم"] == DBNull.Value) continue;
                                SqlCommand cmd = new SqlCommand("INSERT INTO acc (code, name, master) VALUES (@c, @n, @m)", sConn);
                                cmd.Parameters.AddWithValue("@c", r["الرقم"].ToString());
                                cmd.Parameters.AddWithValue("@n", r["الاسم"].ToString());
                                cmd.Parameters.AddWithValue("@m", r["يرحل الى"].ToString());
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    MessageBox.Show("تم الاستيراد بنجاح! دوس تحديث.");
                }
                catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
            }
        }

        // --- زرار إغلاق (button7) اللى كان عامل المشكلة ---
        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- زرار تحديث (button8) ---
        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection c = new SqlConnection(strConn))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT code as [الرقم], name as [الاسم], master as [يرحل إلى] FROM acc", c);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dataGridViewX1 != null) dataGridViewX1.DataSource = dt;
                }
            }
            catch { }
        }

        // --- باقى الـ Events عشان الـ Designer م يمسحش نفسه تانى ---
        private void button1_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button6_Click_1(object sender, EventArgs e) { }
        private void Form26_Load(object sender, EventArgs e) { button8_Click(null, null); }
        private void Form26_Shown(object sender, EventArgs e) { }
        private void Form26_Click(object sender, EventArgs e) { }
        private void panelEx1_Click(object sender, EventArgs e) { }
        private void panel1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox1_Click(object sender, EventArgs e) { }
        private void textBox1_Enter(object sender, EventArgs e) { }
        private void vScrollBarAdv1_ValueChanged_1(object sender, EventArgs e) { }
        private void hScrollBarAdv1_ValueChanged(object sender, EventArgs e) { }
        private void dataGridViewX1_SelectionChanged_1(object sender, EventArgs e) { }
        private void dataGridViewX1_Click(object sender, EventArgs e) { }
        private void dataGridViewX1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void دفترالاستاذToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void بطاقةالحسابToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void toolStripMenuItem6_Click(object sender, EventArgs e) { }
        private void توسيعالجدولToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void خطوطالجدولToolStripMenuItem_Click(object sender, EventArgs e) { }
    }
}