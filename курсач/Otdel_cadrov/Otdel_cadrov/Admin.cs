using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otdel_cadrov
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            data.str = "admin";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            Users u = new Users();
            u.Show();
            Hide();
        }

        private void btnTables_Click(object sender, EventArgs e)
        {
            MainA ma = new MainA();
            ma.Show();
            Hide();
        }
    }
}
