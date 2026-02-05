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
    public partial class Requests_Add : Form
    {
        public Requests_Add()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Requests req = new Requests();
            req.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
            con.Open();
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "")
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Request] (date, equipment, type_malfunction, description, client_id, status)" +
                    " values (@date, @equipment, @type_malfunction, @description, @client_id, @status)", con);
                cmd.Parameters.AddWithValue("date", textBox1.Text);
                cmd.Parameters.AddWithValue("equipment", textBox2.Text);
                cmd.Parameters.AddWithValue("type_malfunction", textBox3.Text);
                cmd.Parameters.AddWithValue("description", textBox4.Text);
                cmd.Parameters.AddWithValue("client_id", textBox5.Text);
                cmd.Parameters.AddWithValue("status", textBox6.Text);
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                MessageBox.Show("Запись добавлена.");
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
    }
}
