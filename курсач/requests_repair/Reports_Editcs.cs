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
    public partial class Reports_Editcs : Form
    {
        private DataTable dt = new DataTable();
        public Reports_Editcs()
        {
            InitializeComponent();
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select * from Report where id = '" + Main.data.idIndex + "'", con);
            sda.Fill(dt);
            textBox1.Text = dt.Rows[0][1].ToString();
            textBox2.Text = dt.Rows[0][2].ToString();
            textBox3.Text = dt.Rows[0][3].ToString();
            textBox4.Text = dt.Rows[0][4].ToString();
            con.Close();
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
                SqlCommand cmd = new SqlCommand("UPDATE Report SET id_supplier='" + textBox1.Text + "', time = '" + textBox2.Text + "', materials = '" + textBox3.Text + "', price = '" + textBox4.Text + "' WHERE id='" + Main.data.idIndex + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена.");
            }
        }
    }
}
