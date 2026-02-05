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
    public partial class Clients_Edit : Form
    {
        private DataTable dt = new DataTable();
        public Clients_Edit()
        {
            InitializeComponent();
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select * from Clients where id = '" + Main.data.idIndex + "'", con);
            sda.Fill(dt);
            textBox1.Text = dt.Rows[0][1].ToString();
            textBox2.Text = dt.Rows[0][2].ToString();
            textBox3.Text = dt.Rows[0][3].ToString();
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clients clients = new Clients();
            clients.Show();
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
                SqlCommand cmd = new SqlCommand("UPDATE Clients SET name='" + textBox1.Text + "', surname = '" + textBox2.Text + "', phone_number = '" + textBox3.Text + "' WHERE id='" + Main.data.idIndex + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена.");
            }
        }
    }
}
