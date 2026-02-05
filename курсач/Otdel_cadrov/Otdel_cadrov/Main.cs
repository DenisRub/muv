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
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
            data.str = "user";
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
public class data
{
    public static String buf;
    public static String str;
    public static int sum;
    public static int idEmployee;
    public static String newPath;
    public static String tempFolder;
    public static string idIndex = "";
}
