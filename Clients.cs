using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace najm_project
{
    public partial class Clients : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\a\Desktop\najm_project\najm_project\Database1.mdf;
              Integrated Security=True");

        public Clients()
        {
            InitializeComponent();
        }

        // ==================== LOAD ====================
        private void Clients_Load(object sender, EventArgs e)
        {
            InitializeDataGridView();
            DisplayData();
        }

        // ==================== INITIALIZE DATAGRIDVIEW COLUMNS ====================
        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Clear(); // تنظيف أي أعمدة موجودة

            // إضافة الأعمدة
            dataGridView1.Columns.Add("C_Id", "ID");        // اسم العمود والنص المعروض
            dataGridView1.Columns.Add("fname", "First Name");
            dataGridView1.Columns.Add("lname", "Last Name");
            dataGridView1.Columns.Add("phone", "Phone");
            dataGridView1.Columns.Add("name", "Room Name");

            // ضبط عرض الأعمدة
            dataGridView1.Columns["C_Id"].Width = 50;
            dataGridView1.Columns["fname"].Width = 100;
            dataGridView1.Columns["lname"].Width = 100;
            dataGridView1.Columns["phone"].Width = 100;
            dataGridView1.Columns["name"].Width = 120;

            // منع المستخدم من إضافة صفوف مباشرة
            dataGridView1.AllowUserToAddRows = false;
            DisplayData();
        }


        // ==================== DISPLAY DATA ====================
        public void DisplayData()
        {
            try
            {
                dataGridView1.Rows.Clear(); // الآن لن يعطي خطأ
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM client", con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    dataGridView1.Rows.Add(
                        dr["C_Id"].ToString(),
                        dr["fname"].ToString(),
                        dr["lname"].ToString(),
                        dr["phone"].ToString(),
                        dr["name"].ToString()
                    );
                }

                dr.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Display Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }


        // ==================== CLEAR FIELDS ====================
        public void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.Text = "";
        }

        // ==================== INSERT ====================
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("All fields are required", "Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                int id = int.Parse(textBox1.Text);

                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "INSERT INTO client VALUES (" + id + ", '" + textBox2.Text + "', '" + textBox3.Text + "', '" + textBox4.Text + "', '" + comboBox1.Text + "')";
                cmd.ExecuteNonQuery();
                con.Close();

                DisplayData();
                ClearFields();
                MessageBox.Show("Record Inserted Successfully ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        // ==================== UPDATE ====================
        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
                return;

            try
            {
                int id = int.Parse(textBox1.Text);

                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "UPDATE client SET fname='" + textBox2.Text + "', lname='" + textBox3.Text + "', phone='" + textBox4.Text + "', name='" + comboBox1.Text + "' WHERE C_Id=" + id;
                cmd.ExecuteNonQuery();
                con.Close();

                DisplayData();
                ClearFields();
                MessageBox.Show("Record Updated Successfully ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        // ==================== DELETE ====================
        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
                return;

            try
            {
                int id = int.Parse(textBox1.Text);

                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "DELETE FROM client WHERE C_Id=" + id;
                cmd.ExecuteNonQuery();
                con.Close();

                DisplayData();
                ClearFields();
                MessageBox.Show("Record Deleted Successfully ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        // ==================== DATA GRID VIEW CELL CLICK ====================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["C_Id"].Value.ToString();
                textBox2.Text = row.Cells["fname"].Value.ToString();
                textBox3.Text = row.Cells["lname"].Value.ToString();
                textBox4.Text = row.Cells["phone"].Value.ToString();
                comboBox1.Text = row.Cells["name"].Value.ToString();
            }
        }

        // ==================== NAVIGATION ====================
        private void button5_Click(object sender, EventArgs e)
        {
            Rooms r = new Rooms();
            r.Show();
            this.Hide();
        }

        // ==================== FORM CLOSING ====================
        private void Clients_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // ==================== EMPTY EVENTS ====================
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { } // إذا كان زر إضافي

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
