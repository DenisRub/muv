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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace requests_repair
{
    public partial class Reports_Add : Form
    {
        public Reports_Add()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reports rep = new Reports();
            rep.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
            con.Open();
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Report] (id_supplier, time, materials, price)" +
                    " values (@id_supplier, @time, @materials, @price)", con);
                cmd.Parameters.AddWithValue("id_supplier", textBox1.Text);
                cmd.Parameters.AddWithValue("time", textBox2.Text);
                cmd.Parameters.AddWithValue("materials", textBox3.Text);
                cmd.Parameters.AddWithValue("price", textBox4.Text);
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                MessageBox.Show("Запись добавлена.");
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
    }
}
