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
using static requests_repair.Main;

namespace requests_repair
{
    public partial class Clients : Form
    {
        public Clients()
        {
            InitializeComponent();
        }

        private void Clients_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "request_repairDataSet.Clients". При необходимости она может быть перемещена или удалена.
            this.clientsTableAdapter.Fill(this.request_repairDataSet.Clients);

        }

        private void button_back_Click(object sender, EventArgs e)
        {
            Switch sw = new Switch();
            sw.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clients_Add clients_add = new Clients_Add();
            clients_add.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clients_Edit clients_edit = new Clients_Edit();
            clients_edit.Show();
            this.Hide();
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
                    SqlCommand cmd = new SqlCommand("Delete Clients WHERE id = '" + Main.data.idIndex + "'", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись удалена.");
                    this.clientsTableAdapter.Fill(this.request_repairDataSet.Clients);
                }
                else if (dialogResult == DialogResult.No)
                {
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите заявку!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            String idIndex = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            Main.data.idIndex = idIndex;
        }
    }
}
