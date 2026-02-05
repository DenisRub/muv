using System;
using System.Windows.Forms;
using WikiApp.Models;
using WikiApp.Data;
using System.Xml.Linq;

namespace WikiApp.Forms
{
    public partial class CategoryEditForm : Form
    {
        private Category category;
        private User currentUser;
        private DatabaseHelper dbHelper;
        private bool isEditMode;

        public CategoryEditForm(Category category, User user)
        {
            InitializeComponent();
            this.category = category;
            this.currentUser = user;
            dbHelper = new DatabaseHelper();
            isEditMode = category != null;
            InitializeForm();
        }

        private void InitializeForm()
        {
            if (isEditMode)
            {
                this.Text = $"Редактирование категории: {category.Name}";
                txtName.Text = category.Name;
                txtDescription.Text = category.Description;
            }
            else
            {
                this.Text = "Добавление новой категории";
                category = new Category();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    category.Name = txtName.Text.Trim();
                    category.Description = txtDescription.Text.Trim();

                    bool success;
                    if (isEditMode)
                    {
                        success = dbHelper.UpdateCategory(category);
                    }
                    else
                    {
                        success = dbHelper.AddCategory(category, currentUser.UserID);
                    }

                    if (success)
                    {
                        MessageBox.Show("Категория успешно сохранена", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения категории: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название категории", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (txtName.Text.Trim().Length < 2)
            {
                MessageBox.Show("Название категории должно содержать至少 2 символа", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}