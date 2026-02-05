using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace requests_repair
{
    public partial class Switch : Form
    {
        public Switch()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Users users = new Users();
            users.Show();
            this.Hide();
        }

        private void Switch_Load(object sender, EventArgs e)
        {
            Loaded();
        }
        public void Loaded()
        {
            if (Main.data.role.StartsWith("user"))
            {
                button6.Visible = false;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Suppliers sup = new Suppliers();
            sup.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Requests req = new Requests();
            req.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Reports rep = new Reports();
            rep.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clients clients = new Clients();
            clients.Show();
            this.Hide();
        }

        private void статистикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stats stat = new Stats();
            stat.Show();
        }
    }
}
