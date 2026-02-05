using System;
using System.Drawing;
using System.Windows.Forms;
using WikiApp.Models;

namespace WikiApp.Forms
{
    public partial class ArticleViewForm : Form
    {
        private Article article;

        public ArticleViewForm(Article article)
        {
            try
            {
                InitializeComponent();

                if (article == null)
                {
                    throw new ArgumentNullException(nameof(article), "Статья не может быть null");
                }

                this.article = article;
                InitializeForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации формы просмотра: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void InitializeForm()
        {
            try
            {
                this.Text = $"Просмотр статьи: {article.Title}";
                lblTitle.Text = article.Title;
                lblCategory.Text = $"Категория: {article.CategoryName}";
                lblAuthor.Text = $"Автор: {article.AuthorName}";
                lblCreatedDate.Text = $"Создана: {article.CreatedDate:dd.MM.yyyy HH:mm}";
                lblModifiedDate.Text = $"Изменена: {article.ModifiedDate:dd.MM.yyyy HH:mm}";
                lblVersion.Text = $"Версия: {article.Version}";

                txtContent.Text = article.Content ?? "Содержание отсутствует";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных статьи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}