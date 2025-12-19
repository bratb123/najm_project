using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace najm_project
{
    public partial class Reservation : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\a\Desktop\najm_project\najm_project\Database1.mdf;
              Integrated Security=True");

        public Reservation()
        {
            InitializeComponent();
        }

        private void Reservation_Load(object sender, EventArgs e)
        {
            InitializeDataGridView(); // تهيئة الأعمدة أولاً
            display();                // عرض البيانات
        }

        // ==================== INITIALIZE DATAGRIDVIEW COLUMNS ====================
        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Clear(); // تنظيف أي أعمدة موجودة

            // إضافة الأعمدة مع العناوين المناسبة
            dataGridView1.Columns.Add("reserv_id", "Reservation ID");
            dataGridView1.Columns.Add("C_Id", "Client ID");
            dataGridView1.Columns.Add("r_num", "Room Number");
            dataGridView1.Columns.Add("cost", "Cost");
            dataGridView1.Columns.Add("date_in", "Date In");
            dataGridView1.Columns.Add("date_out", "Date Out");
            dataGridView1.Columns.Add("total", "Total");

            // ضبط عرض الأعمدة
            dataGridView1.Columns["reserv_id"].Width = 80;
            dataGridView1.Columns["C_Id"].Width = 80;
            dataGridView1.Columns["r_num"].Width = 80;
            dataGridView1.Columns["cost"].Width = 100;
            dataGridView1.Columns["date_in"].Width = 100;
            dataGridView1.Columns["date_out"].Width = 100;
            dataGridView1.Columns["total"].Width = 100;

            // منع المستخدم من إضافة صفوف جديدة مباشرة
            dataGridView1.AllowUserToAddRows = false;
        }

        // ==================== DISPLAY DATA ====================
        public void display()
        {
            try
            {
                con.Open();
                SqlCommand cmm = con.CreateCommand();
                cmm.CommandType = CommandType.Text;
                cmm.CommandText = "SELECT * FROM reserv";
                cmm.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmm);
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Display Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        // ==================== CLEAR FIELDS ====================
        public void clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            // يمكن إعادة ضبط التاريخ إذا أردت
            // dateTimePicker1.Value = DateTime.Now;
            // dateTimePicker2.Value = DateTime.Now;
        }

        // ==================== INSERT ====================
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || dateTimePicker1.Text == "" || dateTimePicker2.Text == "")
            {
                MessageBox.Show("One of the boxes is empty, data is required", "Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                int rese_id = int.Parse(textBox1.Text);
                int C_id = int.Parse(textBox2.Text);
                int R_id = int.Parse(textBox3.Text);

                con.Open();
                SqlCommand cmm = con.CreateCommand();
                cmm.CommandType = CommandType.Text;
                cmm.CommandText = "INSERT INTO [reserv] VALUES (" + rese_id + " , " + C_id + " , " + R_id + " , '" + textBox4.Text + "' , '" + dateTimePicker1.Text + "' , '" + dateTimePicker2.Text + "' , '" + textBox5.Text + "' )";
                cmm.ExecuteNonQuery();
                con.Close();

                display();
                MessageBox.Show("Record Inserted Successfully ✅");
                clear();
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
            try
            {
                int rese_id = int.Parse(textBox1.Text);
                int C_id = int.Parse(textBox2.Text);
                int R_id = int.Parse(textBox3.Text);

                con.Open();
                SqlCommand cmm = con.CreateCommand();
                cmm.CommandType = CommandType.Text;
                cmm.CommandText = "UPDATE reserv SET C_Id = " + C_id + " , r_num = " + R_id + " , cost = '" + textBox4.Text + "' , date_in = '" + dateTimePicker1.Text + "' , date_out = '" + dateTimePicker2.Text + "' , total = '" + textBox5.Text + "' WHERE reserv_id = " + rese_id;
                cmm.ExecuteNonQuery();
                con.Close();

                display();
                MessageBox.Show("Record Updated Successfully ✅");
                clear();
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
            try
            {
                int rese_id = int.Parse(textBox1.Text);

                con.Open();
                SqlCommand cmm = con.CreateCommand();
                cmm.CommandType = CommandType.Text;
                cmm.CommandText = "DELETE FROM reserv WHERE reserv_id = " + rese_id;
                cmm.ExecuteNonQuery();
                con.Close();

                display();
                MessageBox.Show("Record Deleted Successfully ✅");
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        // ==================== NAVIGATION ====================
        private void button6_Click(object sender, EventArgs e)
        {
            Rooms r = new Rooms();
            r.Show();
            this.Hide();
        }

        private void Reservation_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // ==================== EMPTY EVENTS ====================
        private void button4_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}
