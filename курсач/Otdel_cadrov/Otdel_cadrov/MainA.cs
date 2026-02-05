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
    public partial class MainA : Form
    {
        public MainA()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.Show();
            Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            Employees em = new Employees();
            em.Show();
            Hide();
        }

        private void btnEducation_Click(object sender, EventArgs e)
        {
            Education ed = new Education();
            ed.Show();
            Hide();
        }

        private void btnPassport_Click(object sender, EventArgs e)
        {
            Passport p = new Passport();
            p.Show();
            Hide();
        }

        private void btnWork_Click(object sender, EventArgs e)
        {
            Work w = new Work();
            w.Show();
            Hide();
        }
    }
}
