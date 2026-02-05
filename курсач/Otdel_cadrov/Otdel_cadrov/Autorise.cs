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
    public partial class Autorise : Form
    {
        private SqlConnection sqlConnection = null;
        private DataTable dt = new DataTable();
        public Autorise()
        {
            InitializeComponent();
            sqlConnection = new SqlConnection(@"Data Source=""192.168.6.254, 1433"";Initial Catalog=BD_Cadr;User ID=Student;Password=zasde445.;TrustServerCertificate=True");
            sqlConnection.Open();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            SqlDataAdapter sda = new SqlDataAdapter("SELECT Role FROM Users WHERE Login = '" + tbLog.Text + "'and Password = '" + tbPas.Text + "'", sqlConnection);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            try
            {
                if (dt.Rows[0][0].ToString() != "0")
                {
                    if (dt.Rows[0][0].ToString().StartsWith("Administrator"))
                    {

                        this.Hide();
                        Admin a = new Admin();
                        a.Show();
                    }
                    else
                    {
                        this.Hide();
                        Main m = new Main();
                        m.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Пожалуста введите логин и пароль или проверьте правильность ввода", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
