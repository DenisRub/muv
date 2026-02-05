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
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
        }

        private void Users_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "request_repairDataSet.Users". При необходимости она может быть перемещена или удалена.
            this.usersTableAdapter.Fill(this.request_repairDataSet.Users);


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            String idIndex = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            Main.data.idIndex = idIndex;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Users_Add usr_add = new Users_Add();
            usr_add.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Users_Edit usr_edit = new Users_Edit();
            usr_edit.Show();
            this.Hide();
        }

        private void button_back_Click(object sender, EventArgs e)
        {
            Switch main = new Switch();
            main.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (Main.data.idIndex != "")
            {
                SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
                con.Open();
                DialogResult dialogResult = MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    SqlCommand cmd = new SqlCommand("Delete Users WHERE id = '" + Main.data.idIndex + "'", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись удалена.");
                    this.usersTableAdapter.Fill(this.request_repairDataSet.Users);
                }
                else if (dialogResult == DialogResult.No)
                {
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите пользователя!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
