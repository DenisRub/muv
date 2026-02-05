using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Otdel_cadrov
{
    public partial class EmployeesAE : Form
    {
        private SqlConnection sqlConnection = null;
        private DataTable dt = new DataTable();
        public EmployeesAE()
        {
            InitializeComponent();
            sqlConnection = new SqlConnection(@"Data Source=""192.168.6.254, 1433"";Initial Catalog=BD_Cadr;User ID=Student;Password=zasde445.;TrustServerCertificate=True");
            sqlConnection.Open();
            if (data.buf == "add")
            {
                SqlCommand comC = new SqlCommand("SELECT Id_education FROM Education", sqlConnection);
                SqlDataReader read = comC.ExecuteReader();
                comboBox8.Items.Clear();
                while (read.Read())
                {
                    comboBox8.Items.Add(read[0].ToString());
                }
                read.Close();
                SqlCommand comE = new SqlCommand("SELECT Id_work FROM Work", sqlConnection);
                SqlDataReader readE = comE.ExecuteReader();
                comboBox6.Items.Clear();
                while (readE.Read())
                {
                    comboBox6.Items.Add(readE[0].ToString());
                }
                readE.Close();
                SqlCommand com = new SqlCommand("SELECT Id_passport FROM Passport", sqlConnection);
                SqlDataReader r = com.ExecuteReader();
                comboBox5.Items.Clear();
                while (r.Read())
                {
                    comboBox5.Items.Add(r[0].ToString());
                }
                r.Close();
                panelAdd.Visible = true;
            }
            else if (data.buf == "edit")
            {
                panelChange.Visible = true;
                SqlDataAdapter sda = new SqlDataAdapter("Select * From Employees where Id_employee = '" + data.idIndex + "'", sqlConnection);
                sda.Fill(dt);
                string countEd = "SELECT COUNT(*) FROM Education";
                string countW = "SELECT COUNT(*) FROM Work";
                string countP = "SELECT COUNT(*) FROM Passport";
                int count = 0;
                int countWork = 0;
                int countPasp = 0;
                SqlCommand cm = new SqlCommand(countEd, sqlConnection);
                SqlCommand cmW = new SqlCommand(countW, sqlConnection);
                SqlCommand cmP = new SqlCommand(countP, sqlConnection);
                count = (int)cm.ExecuteScalar();
                countWork = (int)cmW.ExecuteScalar();
                countPasp = (int)cmP.ExecuteScalar();
                comboBox3.Text = dt.Rows[0][6].ToString();
                comboBox1.Text = dt.Rows[0][7].ToString();
                comboBox9.Text = dt.Rows[0][8].ToString();
                maskedTextBox1.Text = dt.Rows[0][5].ToString();
                comboBox2.Text = dt.Rows[0][4].ToString();
                textBox3.Text = dt.Rows[0][1].ToString();
                textBox4.Text = dt.Rows[0][2].ToString();
                textBox6.Text = dt.Rows[0][3].ToString();
                for (int i = 1; i < count + 1; i++)
                {
                    comboBox3.Items.Add(i+100);
                }
                for (int i = 1; i < countWork + 1; i++)
                {
                    comboBox1.Items.Add(i+1000);
                }
                for (int i = 1; i < countPasp + 1; i++)
                {
                    comboBox9.Items.Add(i+10000);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Employees em = new Employees();
            em.Show();
            this.Close();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "" || textBox4.Text == "" || textBox6.Text == "" || comboBox2.Text == "" || maskedTextBox1.Text == "" || comboBox3.Text == "" || comboBox1.Text == "" || comboBox9.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("UPDATE Employees SET Last_name = N'" + textBox3.Text + "', Name = N'" + textBox4.Text + "',Surname = N'" + textBox6.Text
                    + "', Gender = N'" + comboBox2.Text + "', Phone = N'" + maskedTextBox1.Text + "', Id_education = N'" + comboBox3.Text + "', Id_work = N'" + comboBox1.Text + "', Id_passport = N'" + comboBox9.Text + "' WHERE Id_employee = '" + data.idIndex + "'", sqlConnection);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена");
                Employees em = new Employees();
                em.Show();
                this.Close();


            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (textBox8.Text == "" || textBox2.Text == "" || textBox2.Text == "" || comboBox7.Text =="" || maskedTextBox2.Text == "" || comboBox8.Text == "" || comboBox6.Text == "" || comboBox5.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Employees] (Last_name, Name, Surname, Gender, Phone, Id_education, Id_work, Id_passport)" +
                    " values (@Last_name, @Name, @Surname, @Gender, @Phone, @Id_education, @Id_work, @Id_passport)", sqlConnection);
                cmd.Parameters.AddWithValue("Last_name", textBox8.Text);
                cmd.Parameters.AddWithValue("Name", textBox5.Text);
                cmd.Parameters.AddWithValue("Surname", textBox2.Text);
                cmd.Parameters.AddWithValue("Gender", comboBox7.Text);
                cmd.Parameters.AddWithValue("Phone", maskedTextBox2.Text);
                cmd.Parameters.AddWithValue("Id_education", comboBox8.Text);
                cmd.Parameters.AddWithValue("Id_work", comboBox6.Text);
                cmd.Parameters.AddWithValue("Id_passport", comboBox5.Text);
                cmd.ExecuteNonQuery();

                textBox8.Text = "";
                textBox5.Text = "";
                textBox2.Text = "";
                comboBox7.Text = "";
                maskedTextBox2.Text = "";
                comboBox8.Text = "";
                comboBox6.Text = "";
                comboBox5.Text = "";

                MessageBox.Show("Запись отправлена");

            }
        }
    }
}
