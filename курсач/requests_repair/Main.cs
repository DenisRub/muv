using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace requests_repair
{

    public partial class Main : Form
    {
        public static class data
        {
            public static String buf;
            public static String tempFolder;
            public static String newPath;
            public static String idIndex = "";
            public static String role;
        }

        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");

            SqlDataAdapter sda = new SqlDataAdapter("Select Role From Users where Username = @login and Password = @password", con);

            sda.SelectCommand.Parameters.AddWithValue("@login", textBox1.Text);
            sda.SelectCommand.Parameters.AddWithValue("@password", textBox2.Text);

            DataTable dt = new DataTable();
            sda.Fill(dt);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    data.role = dt.Rows[0]["role"].ToString();
                    if (data.role.StartsWith("admin"))
                    {
                        this.Hide();
                        Switch f = new Switch();
                        f.Show();
                    }
                    else
                    {
                        this.Hide();
                        Switch f = new Switch();
                        f.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, введите правильный логин и пароль", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
