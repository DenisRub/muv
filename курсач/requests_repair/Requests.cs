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
    public partial class Requests : Form
    {
        public Requests()
        {
            InitializeComponent();
        }

        private void Requests_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "request_repairDataSet.Request". При необходимости она может быть перемещена или удалена.
            this.requestTableAdapter.Fill(this.request_repairDataSet.Request);

        }

        private void button_back_Click(object sender, EventArgs e)
        {
            Switch sw = new Switch();
            sw.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Requests_Add req_add = new Requests_Add();
            req_add.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Requests_Edit req_edit = new Requests_Edit();
            req_edit.Show();
            this.Hide();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            String idIndex = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            Main.data.idIndex = idIndex;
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
                    SqlCommand cmd = new SqlCommand("Delete Request WHERE id = '" + Main.data.idIndex + "'", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись удалена.");
                    this.requestTableAdapter.Fill(this.request_repairDataSet.Request);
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
    }
}
