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
    public partial class Requests_Edit : Form
    {
        private DataTable dt = new DataTable();
        public Requests_Edit()
        {
            InitializeComponent();
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select * from Request where id = '" + Main.data.idIndex + "'", con);
            sda.Fill(dt);
            textBox1.Text = dt.Rows[0][1].ToString();
            textBox2.Text = dt.Rows[0][2].ToString();
            textBox3.Text = dt.Rows[0][3].ToString();
            textBox4.Text = dt.Rows[0][4].ToString();
            textBox5.Text = dt.Rows[0][5].ToString();
            textBox6.Text = dt.Rows[0][6].ToString();
            con.Close();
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
                SqlCommand cmd = new SqlCommand("UPDATE Request SET date='" + textBox1.Text + "', equipment = '" + textBox2.Text + "', type_malfunction = '" + textBox3.Text + "', description = '" + textBox4.Text + "', client_id = '" + textBox5.Text + "', status = '" + textBox6.Text + "' WHERE id='" + Main.data.idIndex + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Requests req = new Requests();
            req.Show();
            this.Close();
        }
    }
}
