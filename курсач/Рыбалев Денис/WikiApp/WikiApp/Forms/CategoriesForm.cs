using System;
using System.Windows.Forms;
using System.Collections.Generic;
using WikiApp.Models;
using WikiApp.Data;

namespace WikiApp.Forms
{
    public partial class CategoriesForm : Form
    {
        private DatabaseHelper dbHelper;
        private User currentUser;
        private List<Category> categories;

        public CategoriesForm(User user)
        {
            try
            {
                InitializeComponent();
                dbHelper = new DatabaseHelper();
                currentUser = user;

                // Настраиваем DataGridView перед загрузкой данных
                ConfigureDataGridView();

                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации формы категорий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            try
            {
                // Создаем колонки вручную
                dataGridViewCategories.AutoGenerateColumns = false;
                dataGridViewCategories.Columns.Clear();

                // Добавляем колонки с правильными именами свойств
                dataGridViewCategories.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "CategoryID",
                    DataPropertyName = "CategoryID",
                    HeaderText = "ID",
                    Width = 60,
                    Visible = false
                });

                dataGridViewCategories.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Name",
                    DataPropertyName = "Name",
                    HeaderText = "Название",
                    Width = 200
                });

                dataGridViewCategories.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Description",
                    DataPropertyName = "Description",
                    HeaderText = "Описание",
                    Width = 300
                });

                // Если в модели Category есть эти свойства, добавляем их тоже
                dataGridViewCategories.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "CreatedBy",
                    DataPropertyName = "CreatedBy",
                    HeaderText = "Создал",
                    Width = 100,
                    Visible = false // Скрываем технические поля
                });

                dataGridViewCategories.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "CreatedDate",
                    DataPropertyName = "CreatedDate",
                    HeaderText = "Дата создания",
                    Width = 120,
                    Visible = false, // Скрываем технические поля
                    DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd.MM.yyyy" }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в ConfigureDataGridView: {ex.Message}");
            }
        }

        private void LoadCategories()
        {
            try
            {
                if (dbHelper == null)
                {
                    dbHelper = new DatabaseHelper();
                }

                categories = dbHelper.GetCategories();

                if (dataGridViewCategories != null)
                {
                    dataGridViewCategories.DataSource = null;
                    dataGridViewCategories.DataSource = categories;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Остальной код остается без изменений...
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            try
            {
                CategoryEditForm editForm = new CategoryEditForm(null, currentUser);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCategories();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении категории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewCategories?.CurrentRow != null)
                {
                    Category selectedCategory = dataGridViewCategories.CurrentRow.DataBoundItem as Category;
                    if (selectedCategory != null)
                    {
                        CategoryEditForm editForm = new CategoryEditForm(selectedCategory, currentUser);
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadCategories();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите категорию для редактирования", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании категории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewCategories?.CurrentRow != null)
                {
                    Category selectedCategory = dataGridViewCategories.CurrentRow.DataBoundItem as Category;
                    if (selectedCategory != null)
                    {
                        DialogResult result = MessageBox.Show(
                            $"Вы уверены, что хотите удалить категорию \"{selectedCategory.Name}\"?",
                            "Подтверждение удаления",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (result == DialogResult.Yes)
                        {
                            if (dbHelper?.DeleteCategory(selectedCategory.CategoryID) == true)
                            {
                                LoadCategories();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите категорию для удаления", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении категории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }
    }
}