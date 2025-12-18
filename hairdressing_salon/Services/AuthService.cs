using hairdressing_salon.Models;

namespace hairdressing_salon.Services
{
    /// <summary>
    /// Сервис для управления текущим пользователем (сессия)
    /// </summary>
    public static class AuthService
    {
        private static User _currentUser = null;

        /// <summary>
        /// Текущий авторизованный пользователь
        /// </summary>
        public static User CurrentUser
        {
            get { return _currentUser; }
        }

        /// <summary>
        /// Проверяет, авторизован ли пользователь
        /// </summary>
        public static bool IsLoggedIn
        {
            get { return _currentUser != null; }
        }

        /// <summary>
        /// Проверяет, является ли текущий пользователь администратором
        /// </summary>
        public static bool IsAdmin
        {
            get { return _currentUser != null && _currentUser.IsAdmin; }
        }

        /// <summary>
        /// Вход в систему
        /// </summary>
        public static bool Login(string username, string password)
        {
            var user = DataStorage.Login(username, password);
            if (user != null)
            {
                _currentUser = user;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Регистрация нового пользователя
        /// </summary>
        public static bool Register(string username, string password, string name, string email, string phone)
        {
            var user = new User(0, username, password, name, email, phone, false);
            if (DataStorage.Register(user))
            {
                _currentUser = user;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        public static void Logout()
        {
            _currentUser = null;
        }
    }
}

