using System;
using System.Windows.Forms;
using System.Collections.Generic;
using WikiApp.Models;
using WikiApp.Data;

namespace WikiApp.Forms
{
    public partial class ArticleHistoryForm : Form
    {
        private int articleId;
        private DatabaseHelper dbHelper;
        private List<ArticleHistory> history;

        public ArticleHistoryForm(int articleId)
        {
            try
            {
                InitializeComponent();

                if (articleId <= 0)
                {
                    throw new ArgumentException("Неверный идентификатор статьи");
                }

                this.articleId = articleId;
                dbHelper = new DatabaseHelper();

                // Настраиваем таблицу перед загрузкой данных
                ConfigureDataGridView();

                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации формы истории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void ConfigureDataGridView()
        {
            try
            {
                // Создаем колонки вручную с русскими названиями
                CreateDataGridViewColumns();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в ConfigureDataGridView: {ex.Message}");
            }
        }

        private void CreateDataGridViewColumns()
        {
            dataGridViewHistory.AutoGenerateColumns = false;
            dataGridViewHistory.Columns.Clear();

            // Создаем колонки вручную с русскими названиями
            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Title",
                DataPropertyName = "Title",
                HeaderText = "Заголовок",
                Width = 200
            });

            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ModifiedDate",
                DataPropertyName = "ModifiedDate",
                HeaderText = "Дата изменения",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd.MM.yyyy HH:mm" }
            });

            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Version",
                DataPropertyName = "Version",
                HeaderText = "Версия",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ChangeDescription",
                DataPropertyName = "ChangeDescription",
                HeaderText = "Описание изменения",
                Width = 200
            });

            dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ModifiedByName",
                DataPropertyName = "ModifiedByName",
                HeaderText = "Кто изменил",
                Width = 150
            });
        }

        private void LoadHistory()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                if (dbHelper == null)
                {
                    dbHelper = new DatabaseHelper();
                }

                history = dbHelper.GetArticleHistory(articleId);

                if (history == null)
                {
                    history = new List<ArticleHistory>();
                    MessageBox.Show("История изменений не найдена", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (dataGridViewHistory != null)
                {
                    dataGridViewHistory.DataSource = history;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                history = new List<ArticleHistory>();
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnViewVersion_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewHistory?.CurrentRow != null)
                {
                    ArticleHistory selectedHistory = dataGridViewHistory.CurrentRow.DataBoundItem as ArticleHistory;
                    if (selectedHistory != null)
                    {
                        ArticleVersionForm versionForm = new ArticleVersionForm(selectedHistory);
                        versionForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось получить данные выбранной версии", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите версию для просмотра", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии версии: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewHistory?.SelectedRows != null && dataGridViewHistory.SelectedRows.Count == 2)
                {
                    ArticleHistory version1 = dataGridViewHistory.SelectedRows[0].DataBoundItem as ArticleHistory;
                    ArticleHistory version2 = dataGridViewHistory.SelectedRows[1].DataBoundItem as ArticleHistory;

                    if (version1 != null && version2 != null)
                    {
                        ArticleCompareForm compareForm = new ArticleCompareForm(version1, version2);
                        compareForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось получить данные выбранных версий", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите две версии для сравнения (удерживайте Ctrl для выбора нескольких)",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сравнении версий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}