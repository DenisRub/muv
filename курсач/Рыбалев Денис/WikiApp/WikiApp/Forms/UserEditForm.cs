using System;
using System.Windows.Forms;
using WikiApp.Models;
using WikiApp.Data;

namespace WikiApp.Forms
{
    public partial class UserEditForm : Form
    {
        private User user;
        private DatabaseHelper dbHelper;
        private bool isEditMode;
        private bool passwordChanged = false;

        public UserEditForm(User user)
        {
            InitializeComponent();
            this.user = user;
            dbHelper = new DatabaseHelper();
            isEditMode = user != null;
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Заполняем комбобкс ролями
            cmbRole.Items.AddRange(new string[] { "User", "Editor", "Admin" });

            if (isEditMode)
            {
                this.Text = $"Редактирование пользователя: {user.Username}";
                txtUsername.Text = user.Username;
                txtEmail.Text = user.Email;
                cmbRole.SelectedItem = user.Role;
                chkActive.Checked = user.IsActive;

                // В режиме редактирования показываем placeholder вместо пароля
                txtPassword.Text = "********";
                txtPassword.ForeColor = System.Drawing.Color.Gray;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                this.Text = "Добавление нового пользователя";
                user = new User();
                cmbRole.SelectedIndex = 0; // User по умолчанию
                chkActive.Checked = true;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (isEditMode && txtPassword.Text == "********")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = System.Drawing.Color.Black;
                txtPassword.PasswordChar = '*';
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (isEditMode && string.IsNullOrEmpty(txtPassword.Text))
            {
                txtPassword.Text = "********";
                txtPassword.ForeColor = System.Drawing.Color.Gray;
                txtPassword.PasswordChar = '\0';
                passwordChanged = false;
            }
            else if (isEditMode && !string.IsNullOrEmpty(txtPassword.Text))
            {
                passwordChanged = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    // Сначала получаем все данные
                    string username = txtUsername.Text.Trim();
                    string email = txtEmail.Text.Trim();
                    string role = cmbRole.SelectedItem?.ToString();
                    bool isActive = chkActive.Checked;
                    string password = txtPassword.Text;

                    bool success;

                    if (isEditMode)
                    {
                        if (password != "********" && password != "")
                        {
                            // Если пароль изменили - обновляем с паролем
                            success = dbHelper.UpdateUser(
                                userId: user.UserID,
                                username: username,
                                email: email,
                                role: role,
                                isActive: isActive,
                                password: password);
                        }
                        else
                        {
                            // Если пароль не меняли - обновляем без пароля
                            success = dbHelper.UpdateUser(
                                userId: user.UserID,
                                username: username,
                                email: email,
                                role: role,
                                isActive: isActive);
                        }
                    }
                    else
                    {
                        // Для нового пользователя
                        if (string.IsNullOrEmpty(password) || password == "********")
                        {
                            MessageBox.Show("Введите пароль для нового пользователя", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Создаем нового пользователя
                        user = new User
                        {
                            Username = username,
                            Email = email,
                            Role = role,
                            IsActive = isActive,
                            Password = password
                        };

                        success = dbHelper.AddUser(user);
                    }

                    if (success)
                    {
                        MessageBox.Show(isEditMode ? "Пользователь успешно обновлен!" : "Пользователь успешно добавлен!",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить пользователя", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения пользователя: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            // Проверка имени пользователя
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите имя пользователя", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (txtUsername.Text.Trim().Length < 3)
            {
                MessageBox.Show("Имя пользователя должно содержать至少 3 символа", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            // Проверка email (опционально)
            if (!string.IsNullOrEmpty(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Проверка пароля для нового пользователя
            if (!isEditMode)
            {
                string password = txtPassword.Text;
                if (string.IsNullOrEmpty(password) || password == "********")
                {
                    MessageBox.Show("Введите пароль для нового пользователя", "Ошибка валидации",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }

                if (password.Length < 4)
                {
                    MessageBox.Show("Пароль должен содержать至少 4 символа", "Ошибка валидации",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }
            }

            // Проверка роли
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль пользователя", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                passwordChanged = txtPassword.Text != "********" && !string.IsNullOrEmpty(txtPassword.Text);
            }
        }
    }
}