using System;
using System.Windows.Forms;
using System.Collections.Generic;
using WikiApp.Models;
using WikiApp.Data;

namespace WikiApp.Forms
{
    public partial class MainForm : Form
    {
        private User currentUser;
        private DatabaseHelper dbHelper;
        private List<Article> articles;

        public MainForm(User user)
        {
            try
            {
                InitializeComponent();
                currentUser = user ?? throw new ArgumentNullException(nameof(user));
                dbHelper = new DatabaseHelper();

                // Создаем колонки вручную
                CreateDataGridViewColumns();

                // Добавляем подсказки для кнопок
                AddButtonToolTips();

                // Загружаем данные
                LoadData();
                UpdateUIBasedOnRole();
                UpdateStatusStrip();
                UpdateWelcomeMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации главной формы: {ex.Message}", "Критическая ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void UpdateWelcomeMessage()
        {
            try
            {
                lblWelcome.Text = $"Добро пожаловать, {currentUser.Username}!";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в UpdateWelcomeMessage: {ex.Message}");
                lblWelcome.Text = "Добро пожаловать!";
            }
        }

        private void UpdateUIBasedOnRole()
        {
            try
            {
                bool isAdmin = currentUser?.Role == "Admin";

                usersToolStripMenuItem.Visible = isAdmin;
                categoriesToolStripMenuItem.Visible = isAdmin;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в UpdateUIBasedOnRole: {ex.Message}");
            }
        }

        private void UpdateStatusStrip()
        {
            try
            {
                statusLabel.Text = $"Пользователь: {currentUser?.Username ?? "Неизвестно"} | Роль: {currentUser?.Role ?? "Неизвестно"} | Статей: {articles?.Count ?? 0}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в UpdateStatusStrip: {ex.Message}");
                statusLabel.Text = "Ошибка отображения статуса";
            }
        }

        private void LoadData(string searchTerm = "")
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                // Передаем ID текущего пользователя для проверки прав
                articles = dbHelper?.GetArticles(searchTerm, currentUser?.UserID ?? 0) ?? new List<Article>();

                if (dataGridViewArticles != null)
                {
                    dataGridViewArticles.DataSource = articles;
                    FormatDataGridView();
                    UpdateButtonsState(); // Обновляем состояние кнопок
                }

                UpdateStatusStrip();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в LoadData: {ex.Message}");
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                articles = new List<Article>();
                dataGridViewArticles.DataSource = articles;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void FormatDataGridView()
        {
            try
            {
                if (dataGridViewArticles?.Columns == null || dataGridViewArticles.Columns.Count == 0)
                    return;

                // Скрываем технические колонки
                var columnsToHide = new string[] { "ArticleID", "Content", "CategoryID", "AuthorID", "IsPublished", "CreatedByUserID", "CanEdit", "CanDelete" };
                foreach (string columnName in columnsToHide)
                {
                    if (dataGridViewArticles.Columns.Contains(columnName))
                    {
                        dataGridViewArticles.Columns[columnName].Visible = false;
                    }
                }

                // Настраиваем видимые колонки
                if (dataGridViewArticles.Columns.Contains("Title"))
                {
                    dataGridViewArticles.Columns["Title"].HeaderText = "Заголовок";
                    dataGridViewArticles.Columns["Title"].Width = 250;
                }

                if (dataGridViewArticles.Columns.Contains("CategoryName"))
                {
                    dataGridViewArticles.Columns["CategoryName"].HeaderText = "Категория";
                    dataGridViewArticles.Columns["CategoryName"].Width = 150;
                }

                if (dataGridViewArticles.Columns.Contains("AuthorName"))
                {
                    dataGridViewArticles.Columns["AuthorName"].HeaderText = "Автор";
                    dataGridViewArticles.Columns["AuthorName"].Width = 150;
                }

                if (dataGridViewArticles.Columns.Contains("CreatedDate"))
                {
                    dataGridViewArticles.Columns["CreatedDate"].HeaderText = "Дата создания";
                    dataGridViewArticles.Columns["CreatedDate"].Width = 120;
                    dataGridViewArticles.Columns["CreatedDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }

                if (dataGridViewArticles.Columns.Contains("ModifiedDate"))
                {
                    dataGridViewArticles.Columns["ModifiedDate"].HeaderText = "Последнее изменение";
                    dataGridViewArticles.Columns["ModifiedDate"].Width = 120;
                    dataGridViewArticles.Columns["ModifiedDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }

                if (dataGridViewArticles.Columns.Contains("Version"))
                {
                    dataGridViewArticles.Columns["Version"].HeaderText = "Версия";
                    dataGridViewArticles.Columns["Version"].Width = 60;
                    dataGridViewArticles.Columns["Version"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в FormatDataGridView: {ex.Message}");
            }
        }

        private void UpdateButtonsState()
        {
            try
            {
                if (dataGridViewArticles?.CurrentRow != null)
                {
                    Article selectedArticle = dataGridViewArticles.CurrentRow.DataBoundItem as Article;
                    if (selectedArticle != null)
                    {
                        // Кнопка просмотра всегда активна
                        btnViewArticle.Enabled = true;
                        btnViewArticle.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
                        btnViewArticle.ForeColor = System.Drawing.Color.White;

                        // Кнопка истории всегда активна
                        btnViewHistory.Enabled = true;
                        btnViewHistory.BackColor = System.Drawing.Color.FromArgb(111, 66, 193);
                        btnViewHistory.ForeColor = System.Drawing.Color.White;

                        // Кнопки редактирования и удаления - только для своих статей
                        btnEditArticle.Enabled = selectedArticle.CanEdit;
                        btnDeleteArticle.Enabled = selectedArticle.CanDelete;

                        // Визуальные подсказки для кнопок редактирования/удаления
                        if (!selectedArticle.CanEdit)
                        {
                            btnEditArticle.BackColor = System.Drawing.Color.LightGray;
                            btnEditArticle.ForeColor = System.Drawing.Color.DarkGray;
                        }
                        else
                        {
                            btnEditArticle.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
                            btnEditArticle.ForeColor = System.Drawing.Color.Black;
                        }

                        if (!selectedArticle.CanDelete)
                        {
                            btnDeleteArticle.BackColor = System.Drawing.Color.LightGray;
                            btnDeleteArticle.ForeColor = System.Drawing.Color.DarkGray;
                        }
                        else
                        {
                            btnDeleteArticle.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
                            btnDeleteArticle.ForeColor = System.Drawing.Color.White;
                        }

                        return;
                    }
                }

                // Если нет выбранной статьи, отключаем все кнопки кроме добавления
                btnViewArticle.Enabled = false;
                btnEditArticle.Enabled = false;
                btnDeleteArticle.Enabled = false;
                btnViewHistory.Enabled = false;

                btnViewArticle.BackColor = System.Drawing.Color.LightGray;
                btnViewArticle.ForeColor = System.Drawing.Color.DarkGray;
                btnEditArticle.BackColor = System.Drawing.Color.LightGray;
                btnEditArticle.ForeColor = System.Drawing.Color.DarkGray;
                btnDeleteArticle.BackColor = System.Drawing.Color.LightGray;
                btnDeleteArticle.ForeColor = System.Drawing.Color.DarkGray;
                btnViewHistory.BackColor = System.Drawing.Color.LightGray;
                btnViewHistory.ForeColor = System.Drawing.Color.DarkGray;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в UpdateButtonsState: {ex.Message}");
            }
        }

        private void AddButtonToolTips()
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(btnViewArticle, "Просмотреть выбранную статью (доступно для всех)");
            toolTip.SetToolTip(btnAddArticle, "Создать новую статью");
            toolTip.SetToolTip(btnEditArticle, "Редактировать выбранную статью (только свои статьи)");
            toolTip.SetToolTip(btnDeleteArticle, "Удалить выбранную статью (только свои статьи)");
            toolTip.SetToolTip(btnViewHistory, "Просмотреть историю изменений статьи");
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Автопоиск при вводе (с задержкой можно добавить Timer)
            if (txtSearch.Text.Length > 2 || txtSearch.Text.Length == 0)
            {
                LoadData(txtSearch.Text.Trim());
            }
        }

        private void btnAddArticle_Click(object sender, EventArgs e)
        {
            ArticleForm articleForm = new ArticleForm(null, currentUser);
            if (articleForm.ShowDialog() == DialogResult.OK)
            {
                LoadData(txtSearch.Text.Trim());
            }
        }

        private void btnViewArticle_Click(object sender, EventArgs e)
        {
            ViewSelectedArticle();
        }

        private void btnEditArticle_Click(object sender, EventArgs e)
        {
            EditSelectedArticle();
        }

        private void btnDeleteArticle_Click(object sender, EventArgs e)
        {
            DeleteSelectedArticle();
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            ViewArticleHistory();
        }

        private void dataGridViewArticles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ViewSelectedArticle();
            }
        }

        private void dataGridViewArticles_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonsState();
        }


        private void ViewSelectedArticle()
        {
            try
            {
                if (dataGridViewArticles?.CurrentRow != null)
                {
                    Article selectedArticle = dataGridViewArticles.CurrentRow.DataBoundItem as Article;
                    if (selectedArticle != null)
                    {
                        // Загружаем полные данные статьи
                        Article fullArticle = dbHelper.GetArticleById(selectedArticle.ArticleID);
                        if (fullArticle != null)
                        {
                            // Открываем форму просмотра (только чтение)
                            ArticleViewForm viewForm = new ArticleViewForm(fullArticle);
                            viewForm.ShowDialog();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите статью для просмотра", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии статьи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditSelectedArticle()
        {
            if (dataGridViewArticles.CurrentRow != null)
            {
                Article selectedArticle = dataGridViewArticles.CurrentRow.DataBoundItem as Article;
                if (selectedArticle != null)
                {
                    // Проверяем права доступа
                    if (!selectedArticle.CanEdit)
                    {
                        MessageBox.Show("У вас нет прав для редактирования этой статьи", "Ошибка прав доступа",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Загружаем полные данные статьи
                    Article fullArticle = dbHelper.GetArticleById(selectedArticle.ArticleID);
                    if (fullArticle != null)
                    {
                        ArticleForm articleForm = new ArticleForm(fullArticle, currentUser);
                        if (articleForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadData(txtSearch.Text.Trim());
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите статью для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteSelectedArticle()
        {
            if (dataGridViewArticles.CurrentRow != null)
            {
                Article selectedArticle = dataGridViewArticles.CurrentRow.DataBoundItem as Article;
                if (selectedArticle != null)
                {
                    // Проверяем права доступа
                    if (!selectedArticle.CanDelete)
                    {
                        MessageBox.Show("У вас нет прав для удаления этой статьи", "Ошибка прав доступа",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult result = MessageBox.Show(
                        $"Вы уверены, что хотите удалить статью \"{selectedArticle.Title}\"?\n\nЭто действие нельзя отменить.",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        if (dbHelper.DeleteArticle(selectedArticle.ArticleID, currentUser.UserID))
                        {
                            LoadData(txtSearch.Text.Trim());
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите статью для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ViewArticleHistory()
        {
            try
            {
                // Проверяем, что есть выбранная строка
                if (dataGridViewArticles?.CurrentRow == null)
                {
                    MessageBox.Show("Пожалуйста, выберите статью для просмотра истории", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Получаем выбранную статью
                Article selectedArticle = dataGridViewArticles.CurrentRow.DataBoundItem as Article;
                if (selectedArticle == null)
                {
                    MessageBox.Show("Не удалось получить данные выбранной статьи", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Проверяем ArticleID
                if (selectedArticle.ArticleID <= 0)
                {
                    MessageBox.Show("Неверный идентификатор статьи", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Открываем форму истории
                ArticleHistoryForm historyForm = new ArticleHistoryForm(selectedArticle.ArticleID);
                historyForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии истории изменений: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                UsersForm usersForm = new UsersForm();
                usersForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии формы пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void categoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                CategoriesForm categoriesForm = new CategoriesForm(currentUser);
                if (categoriesForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData(); // Перезагружаем данные, т.к. могли измениться категории
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии формы категорий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Wiki Knowledge Base\n\n" +
                "Версия 1.0\n" +
                "Система управления базой знаний\n\n" +
                "Функции:\n" +
                "- Создание и редактирование статей\n" +
                "- Версионность с историей изменений\n" +
                "- Поиск по содержимому\n" +
                "- Управление пользователями и категориями",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }


        private void MainForm_FormClosed(object sender, FormClosingEventArgs e)
        {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    DialogResult result = MessageBox.Show(
                        "Вы точно хотите выйти из приложения?",
                        "Подтверждение выхода",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        Environment.Exit(0); ; // Закрываем всё приложение
                    }
                    else
                    {
                        e.Cancel = true; // Отменяем закрытие формы
                    }
                }
        }

        private void CreateDataGridViewColumns()
        {
            try
            {
                dataGridViewArticles.AutoGenerateColumns = false;
                dataGridViewArticles.Columns.Clear();

                // Создаем колонки вручную
                dataGridViewArticles.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Title",
                    DataPropertyName = "Title",
                    HeaderText = "Заголовок",
                    Width = 250
                });

                dataGridViewArticles.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "CategoryName",
                    DataPropertyName = "CategoryName",
                    HeaderText = "Категория",
                    Width = 150
                });

                dataGridViewArticles.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "AuthorName",
                    DataPropertyName = "AuthorName",
                    HeaderText = "Автор",
                    Width = 150
                });

                dataGridViewArticles.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "CreatedDate",
                    DataPropertyName = "CreatedDate",
                    HeaderText = "Дата создания",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd.MM.yyyy" }
                });

                dataGridViewArticles.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "ModifiedDate",
                    DataPropertyName = "ModifiedDate",
                    HeaderText = "Последнее изменение",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd.MM.yyyy HH:mm" }
                });

                dataGridViewArticles.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Version",
                    DataPropertyName = "Version",
                    HeaderText = "Версия",
                    Width = 60,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в CreateDataGridViewColumns: {ex.Message}");
            }
        }
    }
}