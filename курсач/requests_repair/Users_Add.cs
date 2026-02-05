using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace requests_repair
{
    public partial class Users_Add : Form
    {
        public Users_Add()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Users users = new Users();
            users.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
            con.Open();
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Users] (login, password, role)" +
                    " values (@login, @password, @role)", con);
                cmd.Parameters.AddWithValue("login", textBox1.Text);
                cmd.Parameters.AddWithValue("password", textBox2.Text);
                cmd.Parameters.AddWithValue("role", textBox3.Text);
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                MessageBox.Show("Запись добавлена.");
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
    }
}
