using System;

namespace WikiApp.Models
{
    /// <summary>
    /// Модель пользователя системы
    /// </summary>
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        public User()
        {
            Role = "User"; // По умолчанию обычный пользователь
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}