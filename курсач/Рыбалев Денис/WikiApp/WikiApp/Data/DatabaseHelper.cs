using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using WikiApp.Models;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WikiApp.Data
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = ConfigurationManager.ConnectionStrings["WikiDB"]?.ConnectionString;
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new Exception("Строка подключения к базе данных не найдена в App.config");
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public bool UpdateUser(int userId, string username, string email, string role, bool isActive, string password = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql;

                    if (!string.IsNullOrEmpty(password))
                    {
                        // Используем ту же схему, что и в методе UpdateUser без пароля
                        sql = @"UPDATE Users 
                        SET Username = @Username, 
                            Email = @Email, 
                            Password = @Password, 
                            Role = @Role,
                            IsActive = @IsActive
                        WHERE UserID = @UserID";
                    }
                    else
                    {
                        sql = @"UPDATE Users 
                        SET Username = @Username, 
                            Email = @Email, 
                            Role = @Role,
                            IsActive = @IsActive
                        WHERE UserID = @UserID";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Email", email ?? "");
                        cmd.Parameters.AddWithValue("@Role", role);
                        cmd.Parameters.AddWithValue("@IsActive", isActive);

                        if (!string.IsNullOrEmpty(password))
                        {
                            cmd.Parameters.AddWithValue("@Password", password);
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Метод для добавления пользователя
        public bool AddUser(User user)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Users (Username, Email, Password, Role, CreatedDate, IsActive)
                           VALUES (@Username, @Email, @Password, @Role, GETDATE(), @IsActive)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        cmd.Parameters.AddWithValue("@Email", user.Email ?? "");
                        cmd.Parameters.AddWithValue("@Password", user.Password);
                        cmd.Parameters.AddWithValue("@Role", user.Role ?? "User");
                        cmd.Parameters.AddWithValue("@IsActive", user.IsActive);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #region Аутентификация и пользователи

        public User AuthenticateUser(string username, string password)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT UserID, Username, Email, Role, CreatedDate, IsActive 
                FROM Users 
                WHERE Username = @Username AND Password = @Password AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserID = (int)reader["UserID"],
                                    Username = reader["Username"].ToString(),
                                    Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                                    Role = reader["Role"].ToString(),
                                    CreatedDate = (DateTime)reader["CreatedDate"],
                                    IsActive = (bool)reader["IsActive"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка аутентификации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public List<User> GetUsers()
        {
            var users = new List<User>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT UserID, Username, Email, Role, CreatedDate, IsActive 
                        FROM Users 
                        ORDER BY Username";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserID = (int)reader["UserID"],
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                Role = reader["Role"].ToString(),
                                CreatedDate = (DateTime)reader["CreatedDate"],
                                IsActive = (bool)reader["IsActive"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return users;
        }



        public bool UpdateUser(User user)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                UPDATE Users 
                SET Username = @Username, Email = @Email, Role = @Role, IsActive = @IsActive
                WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", user.UserID);
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        cmd.Parameters.AddWithValue("@Email", user.Email ?? "");
                        cmd.Parameters.AddWithValue("@Role", user.Role);
                        cmd.Parameters.AddWithValue("@IsActive", user.IsActive);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        #endregion

        #region Работа со статьями

        public List<Article> GetArticles(string searchTerm = "", int currentUserId = 0)
        {
            var articles = new List<Article>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            a.ArticleID, 
                            a.Title, 
                            a.Content, 
                            a.CreatedDate, 
                            a.ModifiedDate, 
                            a.Version,
                            c.Name as CategoryName,
                            c.CategoryID,
                            au.AuthorID,
                            au.UserID as CreatedByUserID,
                            ISNULL(au.FirstName + ' ' + au.LastName, 'Неизвестный автор') as AuthorName
                        FROM Articles a
                        LEFT JOIN Categories c ON a.CategoryID = c.CategoryID
                        LEFT JOIN Authors au ON a.AuthorID = au.AuthorID
                        WHERE (@SearchTerm = '' OR a.Title LIKE '%' + @SearchTerm + '%' OR a.Content LIKE '%' + @SearchTerm + '%')
                        ORDER BY a.ModifiedDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? "");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int createdByUserId = reader["CreatedByUserID"] != DBNull.Value ? (int)reader["CreatedByUserID"] : 0;
                                bool canEdit = currentUserId == createdByUserId || currentUserId == 1;
                                bool canDelete = currentUserId == createdByUserId || currentUserId == 1;

                                var article = new Article
                                {
                                    ArticleID = (int)reader["ArticleID"],
                                    Title = reader["Title"].ToString(),
                                    Content = reader["Content"].ToString(),
                                    CreatedDate = (DateTime)reader["CreatedDate"],
                                    ModifiedDate = (DateTime)reader["ModifiedDate"],
                                    Version = (int)reader["Version"],
                                    CategoryID = reader["CategoryID"] != DBNull.Value ? (int)reader["CategoryID"] : 0,
                                    AuthorID = (int)reader["AuthorID"],
                                    CreatedByUserID = createdByUserId,
                                    CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : "Без категории",
                                    AuthorName = reader["AuthorName"] != DBNull.Value ? reader["AuthorName"].ToString() : "Неизвестный автор",
                                    CanEdit = canEdit,
                                    CanDelete = canDelete
                                };

                                articles.Add(article);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return articles;
        }

        public Article GetArticleById(int articleId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            a.ArticleID, 
                            a.Title, 
                            a.Content, 
                            a.CategoryID,
                            a.AuthorID,
                            a.CreatedDate, 
                            a.ModifiedDate, 
                            a.Version,
                            c.Name as CategoryName,
                            au.FirstName + ' ' + au.LastName as AuthorName
                        FROM Articles a
                        LEFT JOIN Categories c ON a.CategoryID = c.CategoryID
                        LEFT JOIN Authors au ON a.AuthorID = au.AuthorID
                        WHERE a.ArticleID = @ArticleID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ArticleID", articleId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Article
                                {
                                    ArticleID = (int)reader["ArticleID"],
                                    Title = reader["Title"].ToString(),
                                    Content = reader["Content"].ToString(),
                                    CategoryID = reader["CategoryID"] != DBNull.Value ? (int)reader["CategoryID"] : 0,
                                    AuthorID = (int)reader["AuthorID"],
                                    CreatedDate = (DateTime)reader["CreatedDate"],
                                    ModifiedDate = (DateTime)reader["ModifiedDate"],
                                    Version = (int)reader["Version"],
                                    CategoryName = reader["CategoryName"].ToString(),
                                    AuthorName = reader["AuthorName"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статьи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public int AddArticle(Article article, int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Получаем AuthorID для пользователя
                    int authorId = GetAuthorIdByUserId(userId);
                    if (authorId == 0)
                    {
                        MessageBox.Show("Ошибка: автор не найден", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return 0;
                    }

                    string query = @"
                        INSERT INTO Articles (Title, Content, CategoryID, AuthorID, CreatedDate, ModifiedDate, Version)
                        VALUES (@Title, @Content, @CategoryID, @AuthorID, GETDATE(), GETDATE(), 1);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", article.Title);
                        cmd.Parameters.AddWithValue("@Content", article.Content);
                        cmd.Parameters.AddWithValue("@CategoryID", article.CategoryID);
                        cmd.Parameters.AddWithValue("@AuthorID", authorId);

                        int newId = Convert.ToInt32(cmd.ExecuteScalar());
                        MessageBox.Show("Статья успешно создана", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return newId;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания статьи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public bool UpdateArticle(Article article, int userId, string changeDescription = "Редактирование статьи")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Сохраняем текущую версию в историю
                            string historyQuery = @"
                                INSERT INTO ArticleHistory (ArticleID, Title, Content, ModifiedBy, ModifiedDate, Version, ChangeDescription)
                                SELECT ArticleID, Title, Content, @ModifiedBy, GETDATE(), Version, @ChangeDescription
                                FROM Articles WHERE ArticleID = @ArticleID";

                            using (SqlCommand cmd = new SqlCommand(historyQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ArticleID", article.ArticleID);
                                cmd.Parameters.AddWithValue("@ModifiedBy", userId);
                                cmd.Parameters.AddWithValue("@ChangeDescription", changeDescription);
                                cmd.ExecuteNonQuery();
                            }

                            // Обновляем статью
                            string updateQuery = @"
                                UPDATE Articles 
                                SET Title = @Title, Content = @Content, CategoryID = @CategoryID, 
                                    ModifiedDate = GETDATE(), Version = Version + 1
                                WHERE ArticleID = @ArticleID";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ArticleID", article.ArticleID);
                                cmd.Parameters.AddWithValue("@Title", article.Title);
                                cmd.Parameters.AddWithValue("@Content", article.Content);
                                cmd.Parameters.AddWithValue("@CategoryID", article.CategoryID);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Статья успешно обновлена", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статьи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteArticle(int articleId, int userId)
        {
            try
            {
                // Проверяем права доступа
                if (!CheckArticlePermission(articleId, userId) && userId != 1)
                {
                    MessageBox.Show("У вас нет прав для удаления этой статьи", "Ошибка прав доступа",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Сначала удаляем историю изменений
                    string deleteHistoryQuery = "DELETE FROM ArticleHistory WHERE ArticleID = @ArticleID";
                    using (SqlCommand cmd = new SqlCommand(deleteHistoryQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ArticleID", articleId);
                        cmd.ExecuteNonQuery();
                    }

                    // Затем удаляем статью
                    string deleteArticleQuery = "DELETE FROM Articles WHERE ArticleID = @ArticleID";
                    using (SqlCommand cmd = new SqlCommand(deleteArticleQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ArticleID", articleId);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Статья успешно удалена", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления статьи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private bool CheckArticlePermission(int articleId, int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Articles a
                        INNER JOIN Authors au ON a.AuthorID = au.AuthorID
                        WHERE a.ArticleID = @ArticleID AND au.UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ArticleID", articleId);
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        int count = (int)cmd.ExecuteScalar();
                        return count > 0 || userId == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в CheckArticlePermission: {ex.Message}");
                return false;
            }
        }

        public List<ArticleHistory> GetArticleHistory(int articleId)
        {
            var history = new List<ArticleHistory>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            h.HistoryID,
                            h.ArticleID,
                            h.Title,
                            h.Content,
                            h.ModifiedBy,
                            h.ModifiedDate,
                            h.Version,
                            h.ChangeDescription,
                            u.Username as ModifiedByName
                        FROM ArticleHistory h
                        INNER JOIN Users u ON h.ModifiedBy = u.UserID
                        WHERE h.ArticleID = @ArticleID
                        ORDER BY h.ModifiedDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ArticleID", articleId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                history.Add(new ArticleHistory
                                {
                                    HistoryID = (int)reader["HistoryID"],
                                    ArticleID = (int)reader["ArticleID"],
                                    Title = reader["Title"].ToString(),
                                    Content = reader["Content"].ToString(),
                                    ModifiedBy = (int)reader["ModifiedBy"],
                                    ModifiedDate = (DateTime)reader["ModifiedDate"],
                                    Version = (int)reader["Version"],
                                    ChangeDescription = reader["ChangeDescription"].ToString(),
                                    ModifiedByName = reader["ModifiedByName"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return history;
        }

        #endregion

        #region Работа с категориями

        public List<Category> GetCategories()
        {
            var categories = new List<Category>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT CategoryID, Name, Description FROM Categories ORDER BY Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Category
                            {
                                CategoryID = (int)reader["CategoryID"],
                                Name = reader["Name"] != DBNull.Value ? reader["Name"].ToString() : "Без названия",
                                Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : ""
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return categories;
        }

        public bool AddCategory(Category category, int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Categories (Name, Description, CreatedBy, CreatedDate)
                        VALUES (@Name, @Description, @CreatedBy, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", category.Name);
                        cmd.Parameters.AddWithValue("@Description", category.Description ?? "");
                        cmd.Parameters.AddWithValue("@CreatedBy", userId);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления категории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        public bool UpdateCategory(Category category)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Categories 
                        SET Name = @Name, Description = @Description
                        WHERE CategoryID = @CategoryID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CategoryID", category.CategoryID);
                        cmd.Parameters.AddWithValue("@Name", category.Name);
                        cmd.Parameters.AddWithValue("@Description", category.Description ?? "");

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления категории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        public bool DeleteCategory(int categoryId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Проверяем, есть ли статьи в этой категории
                    string checkQuery = "SELECT COUNT(*) FROM Articles WHERE CategoryID = @CategoryID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@CategoryID", categoryId);
                        int articleCount = (int)checkCmd.ExecuteScalar();

                        if (articleCount > 0)
                        {
                            MessageBox.Show("Невозможно удалить категорию, так как в ней есть статьи", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    string deleteQuery = "DELETE FROM Categories WHERE CategoryID = @CategoryID";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления категории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        #endregion

        #region Вспомогательные методы

        private int GetAuthorIdByUserId(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT AuthorID FROM Authors WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        var result = cmd.ExecuteScalar();
                        return result != null ? (int)result : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения автора: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        #endregion
    }
}