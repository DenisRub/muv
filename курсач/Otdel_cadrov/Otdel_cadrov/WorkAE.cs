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

namespace Otdel_cadrov
{
    public partial class WorkAE : Form
    {
        private SqlConnection sqlConnection = null;
        private DataTable dt = new DataTable();
        public WorkAE()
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
                SqlDataAdapter sda = new SqlDataAdapter("Select * From Work where Id_work = '" + data.idIndex + "'", sqlConnection);
                sda.Fill(dt);
                textBox3.Text = dt.Rows[0][1].ToString();
                textBox2.Text = dt.Rows[0][2].ToString();
                maskedTextBox2.Text = Convert.ToDateTime(dt.Rows[0][3]).ToString();
                textBox4.Text = dt.Rows[0][4].ToString();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Work w = new Work();
            w.Show();
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "" || textBox5.Text == "" || maskedTextBox1.Text == "" || textBox1.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Work] (Post, Subdivision, Date_of_employment, Salary)" +
                    " values (@Post, @Subdivision, @Date_of_employment, @Salary)", sqlConnection);
                cmd.Parameters.AddWithValue("Post", textBox6.Text);
                cmd.Parameters.AddWithValue("Subdivision", textBox5.Text);
                cmd.Parameters.AddWithValue("Date_of_employment", maskedTextBox1.Text);
                cmd.Parameters.AddWithValue("Salary", textBox1.Text);
                cmd.ExecuteNonQuery();

                textBox6.Text = "";
                textBox5.Text = "";
                maskedTextBox1.Text = "";
                textBox1.Text = "";

                MessageBox.Show("Запись отправлена");

            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "" || textBox2.Text == "" || maskedTextBox2.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("UPDATE Work SET Post = N'" + textBox3.Text + "', Subdivision = N'" + textBox2.Text +
                    "',Date_of_employment = '" + maskedTextBox2.Text + "', Salary = N'" + textBox4.Text + "' WHERE Id_work = '" + data.idIndex + "'", sqlConnection);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена");
                Work w = new Work();
                w.Show();
                this.Close();
            }
        }
    }
}
