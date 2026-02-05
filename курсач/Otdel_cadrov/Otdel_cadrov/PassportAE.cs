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
    public partial class PassportAE : Form
    {
        private SqlConnection sqlConnection = null;
        private DataTable dt = new DataTable();
        public PassportAE()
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
                SqlDataAdapter sda = new SqlDataAdapter("Select * From Passport where Id_passport = '" + data.idIndex + "'", sqlConnection);
                sda.Fill(dt);
                maskedTextBox2.Text = Convert.ToDateTime(dt.Rows[0][1]).ToString();
                textBox3.Text = dt.Rows[0][2].ToString();
                textBox2.Text = dt.Rows[0][3].ToString();
                textBox4.Text = dt.Rows[0][4].ToString();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Passport p = new Passport();
            p.Show();
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text == "" || textBox6.Text == "" || textBox5.Text == "" || textBox1.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Passport] (Date_of_birth, Number, Series, Address)" +
                    " values (@Date_of_birth, @Number, @Series, @Address)", sqlConnection);
                cmd.Parameters.AddWithValue("Date_of_birth", maskedTextBox1.Text);
                cmd.Parameters.AddWithValue("Number", textBox6.Text);
                cmd.Parameters.AddWithValue("Series", textBox5.Text);
                cmd.Parameters.AddWithValue("Address", textBox1.Text);
                cmd.ExecuteNonQuery();

                maskedTextBox1.Text = "";
                textBox6.Text = "";
                textBox5.Text = "";
                textBox1.Text = "";

                MessageBox.Show("Запись отправлена");

            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (maskedTextBox2.Text == "" || textBox3.Text == "" || textBox2.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("UPDATE Passport SET Date_of_birth = '" + maskedTextBox2.Text + "', Number = N'" + textBox3.Text + 
                    "',Series = N'" + textBox2.Text + "',Address = N'" + textBox4.Text + "' WHERE Id_passport = '" + data.idIndex + "'", sqlConnection);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена");
                Passport p = new Passport();
                p.Show();
                this.Close();
            }
        }
    }
}
