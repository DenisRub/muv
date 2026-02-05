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
    public partial class Passport : Form
    {
        private SqlConnection sqlConnection = null;
        public Passport()
        {
            InitializeComponent();
            sqlConnection = new SqlConnection(@"Data Source=""192.168.6.254, 1433"";Initial Catalog=BD_Cadr;User ID=Student;Password=zasde445.;TrustServerCertificate=True");
            sqlConnection.Open();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (data.str == "admin")
            {
                MainA m = new MainA();
                m.Show();
                this.Close();
            }
            else
            {
                Main m = new Main();
                m.Show();
                this.Close();
            }
        }

        private void changeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (data.idIndex != "")
            {
                data.buf = "edit";
                PassportAE p = new PassportAE();
                p.Show();
                Close();
            }
            else
            {
                MessageBox.Show("Пожалуйста выберите продукт!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Passport_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "bD_CadrDataSet1.Passport". При необходимости она может быть перемещена или удалена.
            this.passportTableAdapter.Fill(this.bD_CadrDataSet1.Passport);

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (data.idIndex != "")
            {
                DialogResult dialogResult = MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    SqlCommand cmd = new SqlCommand("DELETE Passport WHERE Id_passport = '" + data.idIndex + "'", sqlConnection);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запись удалена");
                    this.passportTableAdapter.Fill(this.bD_CadrDataSet1.Passport);
                }
                else if (dialogResult == DialogResult.No)
                { }
            }
            else
            {
                MessageBox.Show("Пожалуйста выберите продукт!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            data.buf = "add";
            PassportAE p = new PassportAE();
            p.Show();
            Close();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex+1].Value != null)
            {
                String str = dataGridView.Rows[e.RowIndex].Cells[3].Value.ToString();
                String idIndex = dataGridView.Rows[e.RowIndex].Cells[0].Value.ToString();
                data.idIndex = idIndex;
            }
        }
    }
}
