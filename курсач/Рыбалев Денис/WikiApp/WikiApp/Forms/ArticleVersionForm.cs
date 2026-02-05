using System;
using System.Windows.Forms;
using WikiApp.Models;

namespace WikiApp.Forms
{
    public partial class ArticleVersionForm : Form
    {
        private ArticleHistory history;

        public ArticleVersionForm(ArticleHistory history)
        {
            InitializeComponent();
            this.history = history;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = $"Версия статьи: {history.Title} (v{history.Version})";
            lblVersion.Text = $"Версия: {history.Version}";
            lblDate.Text = $"Дата: {history.ModifiedDate:dd.MM.yyyy HH:mm}";
            lblAuthor.Text = $"Автор изменения: {history.ModifiedByName}";
            lblDescription.Text = $"Описание изменения: {history.ChangeDescription}";
            lblTitle.Text = history.Title;
            txtContent.Text = history.Content;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}