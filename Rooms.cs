using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace najm_project
{
    public partial class Rooms : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\a\Desktop\najm_project\najm_project\Database1.mdf;
              Integrated Security=True");

        string radio = "";

        public Rooms()
        {
            InitializeComponent();
        }

        private void Rooms_Load(object sender, EventArgs e)
        {
            InitializeDataGridView();
            display();

            // شفافية البانيل
            panel4.BackColor = Color.FromArgb(100, 0, 0, 0);

            
        }

        // ==================== INITIALIZE DATAGRIDVIEW ====================
        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("r_num", "Room Number");
            dataGridView1.Columns.Add("type", "Room Type");
            dataGridView1.Columns.Add("phone", "Phone");
            dataGridView1.Columns.Add("state", "Status");

            dataGridView1.Columns["r_num"].Width = 80;
            dataGridView1.Columns["type"].Width = 120;
            dataGridView1.Columns["phone"].Width = 120;
            dataGridView1.Columns["state"].Width = 100;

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
                cmm.CommandText = "SELECT * FROM room";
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
            comboBox1.Text = "";
            textBox2.Text = "";
        }

        // ==================== INSERT ====================
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || comboBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("One of the boxes is empty, data is required", "Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                radio = radioButton1.Checked ? "Avaliable" : "Booked";
                int id = int.Parse(textBox1.Text);

                con.Open();
                SqlCommand cmm = con.CreateCommand();
                cmm.CommandType = CommandType.Text;
                cmm.CommandText = "INSERT INTO room VALUES (" + id + " , '" + comboBox1.Text + "' , '" + textBox2.Text + "' , '" + radio + "' )";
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
                int id = int.Parse(textBox1.Text);
                radio = radioButton1.Checked ? "Avaliable" : "Booked";

                con.Open();
                SqlCommand cmm = con.CreateCommand();
                cmm.CommandType = CommandType.Text;
                cmm.CommandText = "UPDATE room SET type = '" + comboBox1.Text + "' , phone = '" + textBox2.Text + "' , state = '" + radio + "' WHERE r_num = " + id;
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
            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter Room Number", "Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                con.Open();
                SqlCommand cmm = con.CreateCommand();
                cmm.CommandType = CommandType.Text;
                cmm.CommandText = "DELETE FROM room WHERE r_num = '" + textBox1.Text + "'";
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
        private void button5_Click(object sender, EventArgs e)
        {
            Reservation re = new Reservation();
            re.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Clients c = new Clients();
            c.Show();
            this.Hide();
        }

        private void Rooms_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // ==================== EMPTY EVENTS ====================
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}
