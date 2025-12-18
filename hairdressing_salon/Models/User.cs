using System;

namespace hairdressing_salon.Models
{
    /// <summary>
    /// Модель пользователя для авторизации
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } // Логин
        public string Password { get; set; } // Пароль (в реальном приложении должен быть хеширован!)
        public string Name { get; set; } // Имя пользователя
        public string Email { get; set; } // Email
        public string Phone { get; set; } // Телефон
        public bool IsAdmin { get; set; } // Является ли администратором

        public User()
        {
            Username = "";
            Password = "";
            Name = "";
            Email = "";
            Phone = "";
            IsAdmin = false;
        }

        public User(int id, string username, string password, string name, string email, string phone, bool isAdmin = false)
        {
            Id = id;
            Username = username;
            Password = password;
            Name = name;
            Email = email;
            Phone = phone;
            IsAdmin = isAdmin;
        }

        public override string ToString()
        {
            return $"{Name} ({Username})";
        }
    }
}

