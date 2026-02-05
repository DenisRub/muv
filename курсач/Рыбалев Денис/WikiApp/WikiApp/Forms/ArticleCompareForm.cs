using System;
using System.Windows.Forms;
using WikiApp.Models;

namespace WikiApp.Forms
{
    public partial class ArticleCompareForm : Form
    {
        private ArticleHistory version1;
        private ArticleHistory version2;

        public ArticleCompareForm(ArticleHistory version1, ArticleHistory version2)
        {
            InitializeComponent();
            this.version1 = version1;
            this.version2 = version2;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = $"Сравнение версий: v{version1.Version} vs v{version2.Version}";

            lblVersion1.Text = $"Версия {version1.Version} от {version1.ModifiedDate:dd.MM.yyyy HH:mm}";
            lblVersion2.Text = $"Версия {version2.Version} от {version2.ModifiedDate:dd.MM.yyyy HH:mm}";

            txtContent1.Text = version1.Content;
            txtContent2.Text = version2.Content;

            // Простое сравнение - можно улучшить с использованием библиотек diff
            if (version1.Content != version2.Content)
            {
                lblChanges.Text = "Обнаружены различия в содержании";
                lblChanges.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblChanges.Text = "Содержание идентично";
                lblChanges.ForeColor = System.Drawing.Color.Green;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}