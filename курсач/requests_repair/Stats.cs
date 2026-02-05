using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace requests_repair
{
    public partial class Stats : Form
    {
        public Stats()
        {
            InitializeComponent();
        }

        private void Stats_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=KOMPUTER\SQLEXPRESS; Initial Catalog = request_repair; Integrated Security = True; TrustServerCertificate = True");
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Request WHERE status = 'Готов                                             '", con);
            SqlCommand cmd2 = new SqlCommand("SELECT AVG(time) FROM Report", con);
            SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Request WHERE type_malfunction = 'механическое                                                          '", con);
            SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Request WHERE type_malfunction = 'системное                                                             '", con);
            try
            { 
                con.Open(); 
                label1.Text = "Количество выполненных заявок: " + cmd.ExecuteScalar().ToString();
                label2.Text = "Среднее время выполнения заявки: " + cmd2.ExecuteScalar().ToString() + " часов.";
                label3.Text = "Количество механических несправностей: " + cmd3.ExecuteScalar().ToString();
                label4.Text = "Количество системных несправностей: " + cmd4.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
