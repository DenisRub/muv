using System;
using System.Windows.Forms;
using System.Collections.Generic;
using WikiApp.Models;
using WikiApp.Data;

namespace WikiApp.Forms
{
    public partial class ArticleForm : Form
    {
        private Article article;
        private User currentUser;
        private DatabaseHelper dbHelper;
        private bool isEditMode;

        public ArticleForm(Article article, User user)
        {
            InitializeComponent();
            this.article = article;
            this.currentUser = user;
            dbHelper = new DatabaseHelper();
            isEditMode = article != null;
            InitializeForm();
        }

        private void InitializeForm()
        {
            LoadCategories();

            if (isEditMode)
            {
                this.Text = $"Редактирование статьи: {article.Title}";
                txtTitle.Text = article.Title;
                txtContent.Text = article.Content;

                if (article.CategoryID > 0)
                {
                    cmbCategory.SelectedValue = article.CategoryID;
                }

                // Показываем информацию о версии
                this.Text += $" (Версия {article.Version})";
            }
            else
            {
                this.Text = "Создание новой статьи";
                article = new Article();
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = dbHelper.GetCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "CategoryID";

                // Добавляем пустой элемент, если нет категорий
                if (categories.Count == 0)
                {
                    MessageBox.Show("Нет доступных категорий. Пожалуйста, сначала создайте категорию.",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    btnSave.Enabled = false;

                    article.Title = txtTitle.Text.Trim();
                    article.Content = txtContent.Text.Trim();
                    article.CategoryID = cmbCategory.SelectedValue != null ? (int)cmbCategory.SelectedValue : 0;
                    article.IsPublished = true;

                    bool success;
                    if (isEditMode)
                    {
                        string changeDescription = "Редактирование статьи";
                        success = dbHelper.UpdateArticle(article, currentUser.UserID, changeDescription);
                    }
                    else
                    {
                        success = dbHelper.AddArticle(article, currentUser.UserID) > 0;
                    }

                    if (success)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения статьи: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                    btnSave.Enabled = true;
                }
            }
        }

        private bool ValidateForm()
        {
            // Проверка заголовка
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите заголовок статьи", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (txtTitle.Text.Trim().Length < 3)
            {
                MessageBox.Show("Заголовок статьи должен содержать至少 3 символа", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            // Проверка содержания
            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Введите содержание статьи", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContent.Focus();
                return false;
            }

            if (txtContent.Text.Trim().Length < 10)
            {
                MessageBox.Show("Содержание статьи должно содержать至少 10 символов", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContent.Focus();
                return false;
            }

            // Проверка категории
            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию для статьи", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (IsFormDirty())
            {
                DialogResult result = MessageBox.Show(
                    "Есть несохраненные изменения. Вы уверены, что хотите отменить?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Заполните заголовок и содержание для предпросмотра", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ArticlePreviewForm previewForm = new ArticlePreviewForm(txtTitle.Text, txtContent.Text);
            previewForm.ShowDialog();
        }

        private bool IsFormDirty()
        {
            if (!isEditMode)
            {
                return !string.IsNullOrWhiteSpace(txtTitle.Text) || !string.IsNullOrWhiteSpace(txtContent.Text);
            }
            else
            {
                return txtTitle.Text != article.Title || txtContent.Text != article.Content;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (this.DialogResult != DialogResult.OK && IsFormDirty())
            {
                DialogResult result = MessageBox.Show(
                    "Есть несохраненные изменения. Вы уверены, что хотите закрыть форму?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}