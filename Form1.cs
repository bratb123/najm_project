using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace najm_project
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(100, 0, 0, 0);   //شفافية البانيل
            button1.BackColor = Color.FromArgb(100, 0, 0, 0);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox2.PasswordChar == '*')
            {
                button3.BringToFront();
                textBox2.PasswordChar = '\0';

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
           

            if (textBox2.PasswordChar == '\0')      //اظهار كلمة المرور
            {
                button4.BringToFront();
                textBox2.PasswordChar = '*';

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\a\Desktop\najm_project\najm_project\Database1.mdf;Integrated Security=True");
            SqlDataAdapter sdt = new SqlDataAdapter(" select count(*) from login where UserName ='" + textBox1.Text + "' and Password ='" + textBox2.Text + "'", con);
            DataTable dt = new DataTable();
            sdt.Fill(dt);
            if (dt.Rows[0][0].ToString() == "1")
            {

                Clients C = new Clients();
                C.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please Enter Correct username and password", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
            con.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
