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
    public partial class EducationAE : Form
    {
        private SqlConnection sqlConnection = null;
        private DataTable dt = new DataTable();
        public EducationAE()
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
                SqlDataAdapter sda = new SqlDataAdapter("Select * From Education where Id_education = '" + data.idIndex + "'", sqlConnection);
                sda.Fill(dt);
                textBox4.Text = dt.Rows[0][1].ToString();
                textBox3.Text = dt.Rows[0][2].ToString();
                comboBox1.Text = dt.Rows[0][3].ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" || textBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("insert into [Education] (Num_diploma, Speciality, Type)" +
                    " values (@Num_diploma, @Speciality, @Type)", sqlConnection);
                cmd.Parameters.AddWithValue("Num_diploma", textBox2.Text);
                cmd.Parameters.AddWithValue("Speciality", textBox1.Text);
                cmd.Parameters.AddWithValue("Type", comboBox2.Text);
                cmd.ExecuteNonQuery();

                textBox2.Text = "";
                textBox1.Text = "";
                comboBox2.Text = "";

                MessageBox.Show("Запись отправлена");

            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Education ed = new Education();
            ed.Show();
            this.Close();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (textBox4.Text == "" || textBox3.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("Пожалуйста заполните все поля!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("UPDATE Education SET Num_diploma = N'" + textBox4.Text + "', Speciality = N'" + textBox3.Text + 
                    "',Type = N'" + comboBox1.Text + "' WHERE Id_education = '" + data.idIndex + "'", sqlConnection);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Запись изменена");
                Education ed = new Education();
                ed.Show();
                this.Close();
            }
        }
    }
}