using System;
using System.Windows.Forms;
using System.Collections.Generic;
using WikiApp.Models;
using WikiApp.Data;

namespace WikiApp.Forms
{
    public partial class UsersForm : Form
    {
        private DatabaseHelper dbHelper;
        private List<User> users;

        public UsersForm()
        {
            try
            {
                InitializeComponent();
                dbHelper = new DatabaseHelper();

                // Настраиваем DataGridView перед загрузкой данных
                ConfigureDataGridView();

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации формы пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            try
            {
                // Создаем колонки вручную
                dataGridViewUsers.AutoGenerateColumns = false;
                dataGridViewUsers.Columns.Clear();

                // Добавляем колонки с правильными именами свойств
                dataGridViewUsers.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "UserID",
                    DataPropertyName = "UserID",
                    HeaderText = "ID",
                    Width = 60,
                    Visible = false // Скрываем техническое поле
                });

                dataGridViewUsers.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Username",
                    DataPropertyName = "Username",
                    HeaderText = "Имя пользователя",
                    Width = 150
                });

                dataGridViewUsers.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Email",
                    DataPropertyName = "Email",
                    HeaderText = "Email",
                    Width = 200
                });

                dataGridViewUsers.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Role",
                    DataPropertyName = "Role",
                    HeaderText = "Роль",
                    Width = 100
                });

                dataGridViewUsers.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "CreatedDate",
                    DataPropertyName = "CreatedDate",
                    HeaderText = "Дата регистрации",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd.MM.yyyy HH:mm" }
                });

                dataGridViewUsers.Columns.Add(new DataGridViewCheckBoxColumn()
                {
                    Name = "IsActive",
                    DataPropertyName = "IsActive",
                    HeaderText = "Активен",
                    Width = 80
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в ConfigureDataGridView: {ex.Message}");
            }
        }

        private void LoadUsers()
        {
            try
            {
                if (dbHelper == null)
                {
                    dbHelper = new DatabaseHelper();
                }

                users = dbHelper.GetUsers();

                if (dataGridViewUsers != null)
                {
                    dataGridViewUsers.DataSource = null;
                    dataGridViewUsers.DataSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Остальной код без изменений...
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                UserEditForm editForm = new UserEditForm(null);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers?.CurrentRow != null)
                {
                    User selectedUser = dataGridViewUsers.CurrentRow.DataBoundItem as User;
                    if (selectedUser != null)
                    {
                        UserEditForm editForm = new UserEditForm(selectedUser);
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadUsers();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите пользователя для редактирования", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers?.CurrentRow != null)
                {
                    User selectedUser = dataGridViewUsers.CurrentRow.DataBoundItem as User;
                    if (selectedUser != null)
                    {
                        // Не позволяем удалить самого себя
                        if (selectedUser.Username == "admin")
                        {
                            MessageBox.Show("Нельзя удалить администратора системы", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        DialogResult result = MessageBox.Show(
                            $"Вы уверены, что хотите {(selectedUser.IsActive ? "деактивировать" : "активировать")} пользователя \"{selectedUser.Username}\"?",
                            "Подтверждение",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            selectedUser.IsActive = !selectedUser.IsActive;
                            if (dbHelper?.UpdateUser(selectedUser) == true)
                            {
                                LoadUsers();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите пользователя", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при изменении статуса пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }
    }
}