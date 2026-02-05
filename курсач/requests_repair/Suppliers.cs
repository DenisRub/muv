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
    public partial class Suppliers : Form
    {
        public Suppliers()
        {
            InitializeComponent();
        }

        private void Suppliers_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "request_repairDataSet.Suppliers". При необходимости она может быть перемещена или удалена.
            this.suppliersTableAdapter.Fill(this.request_repairDataSet.Suppliers);

        }

        private void button_back_Click(object sender, EventArgs e)
        {
            Switch main = new Switch();
            main.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Suppliers_Add sup_add = new Suppliers_Add();
            sup_add.Show();
            this.Hide();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            String idIndex = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            Main.data.idIndex = idIndex;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Suppliers_Edit sup_edit = new Suppliers_Edit();
            sup_edit.Show();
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
                    SqlCommand cmd = new SqlCommand("Delete Suppliers WHERE id = '" + Main.data.idIndex + "'", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись удалена.");
                    this.suppliersTableAdapter.Fill(this.request_repairDataSet.Suppliers);
                }
                else if (dialogResult == DialogResult.No)
                {
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
