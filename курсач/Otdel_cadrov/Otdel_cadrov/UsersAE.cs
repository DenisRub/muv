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

namespace Otdel_cadrov
{
    public partial class UsersAE : Form
    {
        private SqlConnection sqlConnection = null;
        private DataTable dt = new DataTable();
        public UsersAE()
        {
            InitializeComponent();
            sqlConnection = new SqlConnection(@"Data Source=""192.168.6.254, 1433"";Initial Catalog=BD_Cadr;User ID=Student;Password=zasde445.;TrustServerCertificate=True");
            sqlConnection.Open();
            if (data.buf == "add")
            {
                panelAdd.Visible = true;
            }
            else if (data.buf == "edit")
            {
                panelChange.Visible = true;

                SqlDataAdapter sda = new SqlDataAdapter("Select * From Users where ID = '" + data.idIndex + "'", sqlConnection);
                sda.Fill(dt);
                textBox3.Text = dt.Rows[0][1].ToString();
                textBox1.Text = dt.Rows[0][2].ToString();
                comboBox1.Text = dt.Rows[0][3].ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (textBox5.Text == "" || textBox2.Text == "" || comboBox7.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Users] (Login, Password, Role)" +
                    " values (@Login, @Password, @Role)", sqlConnection);
                cmd.Parameters.AddWithValue("Login", textBox5.Text);
                cmd.Parameters.AddWithValue("Password", textBox2.Text);
                cmd.Parameters.AddWithValue("Role", comboBox7.Text);
                cmd.ExecuteNonQuery();

                textBox5.Text = "";
                textBox2.Text = "";
                comboBox7.Text = "";

                MessageBox.Show("Запись отправлена");

            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "" || textBox1.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("UPDATE Users SET Login = N'" + textBox3.Text + "', Password = N'" + textBox1.Text +
                    "',Role = N'" + comboBox1.Text + "' WHERE ID = '" + data.idIndex + "'", sqlConnection);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена");
                Users u = new Users();
                u.Show();
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Users u = new Users();
            u.Show();
            this.Close();
        }
    }
}
