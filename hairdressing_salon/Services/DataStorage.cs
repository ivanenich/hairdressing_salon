using System;
using System.Collections.Generic;
using System.Linq;
using hairdressing_salon.Models;

namespace hairdressing_salon.Services
{
    /// <summary>
    /// Простое хранилище данных в памяти
    /// В будущем можно заменить на базу данных или JSON-файл
    /// </summary>
    public static class DataStorage
    {
        // Коллекции для хранения данных
        private static List<Barber> _barbers = new List<Barber>();
        private static List<Service> _services = new List<Service>();
        private static List<Booking> _bookings = new List<Booking>();
        private static List<Product> _products = new List<Product>();
        private static List<Client> _clients = new List<Client>();
        private static List<User> _users = new List<User>();
        private static List<CartItem> _cartItems = new List<CartItem>();

        private static int _nextBarberId = 1;
        private static int _nextServiceId = 1;
        private static int _nextBookingId = 1;
        private static int _nextProductId = 1;
        private static int _nextClientId = 1;
        private static int _nextUserId = 1;
        private static int _nextCartItemId = 1;

        // Инициализация тестовыми данными
        static DataStorage()
        {
            LoadDataFromFiles();
            InitializeTestData(); // Всегда инициализируем тестовые данные (мастера, услуги, пользователи)
        }

        private static void LoadDataFromFiles()
        {
            // Загружаем товары из файла
            var savedProducts = DataPersistence.LoadProducts();
            if (savedProducts.Count > 0)
            {
                _products = savedProducts;
                _nextProductId = _products.Max(p => p.Id) + 1;
            }
        }

        #region Инициализация тестовых данных

        private static void InitializeTestData()
        {
            // Добавляем мастеров (только если их нет)
            if (_barbers.Count == 0)
            {
                AddBarber(new Barber(_nextBarberId++, "Анна Иванова", "Женские стрижки, Окрашивание", 5, 
                    "Опытный мастер по женским стрижкам и окрашиванию. Специализируется на современных техниках."));
                AddBarber(new Barber(_nextBarberId++, "Дмитрий Петров", "Мужские стрижки, Стрижка бороды", 8, 
                    "Мастер мужских стрижек с большим опытом. Классические и современные стили."));
                AddBarber(new Barber(_nextBarberId++, "Мария Сидорова", "Окрашивание, Уход", 3, 
                    "Специалист по окрашиванию и уходу за волосами. Работает с премиальными красками."));
                AddBarber(new Barber(_nextBarberId++, "Сергей Козлов", "SPA для лица, Мужские стрижки", 6, 
                    "Мастер широкого профиля. SPA-процедуры и мужские стрижки."));
            }

            // Добавляем услуги (только если их нет)
            if (_services.Count == 0)
            {
                AddService(new Service(_nextServiceId++, "Женская стрижка", "Стрижка с укладкой", 1500, 60));
                AddService(new Service(_nextServiceId++, "Мужская стрижка", "Классическая или современная стрижка", 800, 30));
                AddService(new Service(_nextServiceId++, "Окрашивание", "Полное окрашивание волос", 3500, 120));
                AddService(new Service(_nextServiceId++, "Стрижка бороды", "Стрижка и укладка бороды", 600, 20));
                AddService(new Service(_nextServiceId++, "SPA для лица", "Очищающая и увлажняющая процедура", 2000, 45));
            }

            // Добавляем товары (только если их нет - если загружены из файла, не добавляем)
            if (_products.Count == 0)
            {
                AddProduct(new Product(_nextProductId++, "Шампунь для сухих волос", 
                    "Увлажняющий шампунь с маслом арганы. Подходит для сухих и повреждённых волос.", 850, "Шампуни"));
                AddProduct(new Product(_nextProductId++, "Шампунь для жирных волос", 
                    "Очищающий шампунь с экстрактом мяты. Контролирует жирность кожи головы.", 750, "Шампуни"));
                AddProduct(new Product(_nextProductId++, "Маска для волос", 
                    "Восстанавливающая маска с кератином. Придаёт блеск и силу волосам.", 1200, "Уход"));
                AddProduct(new Product(_nextProductId++, "Сыворотка для кожи головы", 
                    "Укрепляющая сыворотка с витаминами. Стимулирует рост волос.", 1500, "Кожа головы"));
                AddProduct(new Product(_nextProductId++, "Масло для волос", 
                    "Питательное масло с арганой и кокосом. Защищает от повреждений.", 950, "Уход"));
                AddProduct(new Product(_nextProductId++, "Тоник для кожи головы", 
                    "Охлаждающий тоник с ментолом. Снимает раздражение и зуд.", 650, "Кожа головы"));
            }

            // ВАЖНО: Всегда добавляем тестовых пользователей, если их нет
            if (!_users.Any(u => u.Username == "admin"))
            {
                AddUser(new User(_nextUserId++, "admin", "admin", "Администратор", "admin@salon.ru", "+7 (999) 123-45-67", true));
            }
            if (!_users.Any(u => u.Username == "user"))
            {
                AddUser(new User(_nextUserId++, "user", "user", "Иван Иванов", "user@mail.ru", "+7 (999) 765-43-21", false));
            }
        }

        #endregion

        #region Методы для работы с мастерами

        public static List<Barber> GetAllBarbers()
        {
            return _barbers.ToList();
        }

        public static Barber GetBarber(int id)
        {
            return _barbers.FirstOrDefault(b => b.Id == id);
        }

        public static void AddBarber(Barber barber)
        {
            if (barber.Id == 0)
                barber.Id = _nextBarberId++;
            _barbers.Add(barber);
        }

        public static void UpdateBarber(Barber barber)
        {
            var existing = _barbers.FirstOrDefault(b => b.Id == barber.Id);
            if (existing != null)
            {
                _barbers.Remove(existing);
                _barbers.Add(barber);
            }
        }

        public static void DeleteBarber(int id)
        {
            _barbers.RemoveAll(b => b.Id == id);
        }

        #endregion

        #region Методы для работы с услугами

        public static List<Service> GetAllServices()
        {
            return _services.ToList();
        }

        public static Service GetService(int id)
        {
            return _services.FirstOrDefault(s => s.Id == id);
        }

        public static void AddService(Service service)
        {
            if (service.Id == 0)
                service.Id = _nextServiceId++;
            _services.Add(service);
        }

        public static void UpdateService(Service service)
        {
            var existing = _services.FirstOrDefault(s => s.Id == service.Id);
            if (existing != null)
            {
                _services.Remove(existing);
                _services.Add(service);
            }
        }

        public static void DeleteService(int id)
        {
            _services.RemoveAll(s => s.Id == id);
        }

        #endregion

        #region Методы для работы с записями

        public static List<Booking> GetAllBookings()
        {
            return _bookings.OrderBy(b => b.DateTime).ToList();
        }

        public static List<Booking> GetBookingsByBarber(int barberId)
        {
            return _bookings.Where(b => b.BarberId == barberId && b.Status == "Запланировано")
                           .OrderBy(b => b.DateTime)
                           .ToList();
        }

        public static Booking GetBooking(int id)
        {
            return _bookings.FirstOrDefault(b => b.Id == id);
        }

        public static void AddBooking(Booking booking)
        {
            if (booking.Id == 0)
                booking.Id = _nextBookingId++;
            _bookings.Add(booking);
        }

        public static void UpdateBooking(Booking booking)
        {
            var existing = _bookings.FirstOrDefault(b => b.Id == booking.Id);
            if (existing != null)
            {
                _bookings.Remove(existing);
                _bookings.Add(booking);
            }
        }

        public static void DeleteBooking(int id)
        {
            _bookings.RemoveAll(b => b.Id == id);
        }

        #endregion

        #region Методы для работы с товарами

        public static List<Product> GetAllProducts()
        {
            return _products.ToList();
        }

        public static List<Product> GetProductsByCategory(string category)
        {
            return _products.Where(p => p.Category == category).ToList();
        }

        public static List<string> GetAllCategories()
        {
            return _products.Select(p => p.Category).Distinct().ToList();
        }

        public static Product GetProduct(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public static void AddProduct(Product product)
        {
            if (product.Id == 0)
                product.Id = _nextProductId++;
            _products.Add(product);
            SaveProducts(); // Сохраняем после добавления
        }

        public static void UpdateProduct(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                _products.Remove(existing);
                _products.Add(product);
                SaveProducts(); // Сохраняем после обновления
            }
        }

        public static void DeleteProduct(int id)
        {
            _products.RemoveAll(p => p.Id == id);
            SaveProducts(); // Сохраняем после удаления
        }

        private static void SaveProducts()
        {
            DataPersistence.SaveProducts(_products);
        }

        #endregion

        #region Методы для работы с клиентами

        public static List<Client> GetAllClients()
        {
            return _clients.ToList();
        }

        public static Client GetClientByContact(string contact)
        {
            return _clients.FirstOrDefault(c => c.Contact == contact);
        }

        public static Client GetOrCreateClient(string name, string contact)
        {
            var client = _clients.FirstOrDefault(c => c.Contact == contact);
            if (client == null)
            {
                client = new Client(_nextClientId++, name, contact);
                _clients.Add(client);
            }
            else
            {
                // Обновляем имя, если оно изменилось
                if (client.Name != name)
                    client.Name = name;
            }
            return client;
        }

        public static void IncrementClientVisitCount(int clientId)
        {
            var client = _clients.FirstOrDefault(c => c.Id == clientId);
            if (client != null)
            {
                client.VisitCount++;
                client.LastVisitDate = DateTime.Now;
            }
        }

        public static List<Booking> GetBookingsByUserId(int userId)
        {
            // Находим клиента по контакту пользователя
            var user = GetUser(userId);
            if (user == null) return new List<Booking>();

            // Ищем записи по контакту (телефон или email)
            return _bookings.Where(b => 
                b.ClientContact == user.Phone || b.ClientContact == user.Email)
                .OrderByDescending(b => b.DateTime)
                .ToList();
        }

        #endregion

        #region Методы для работы с пользователями

        public static List<User> GetAllUsers()
        {
            return _users.ToList();
        }

        public static User GetUser(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public static User GetUserByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }

        public static User Login(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            return user;
        }

        public static bool Register(User user)
        {
            // Проверяем, не существует ли уже пользователь с таким логином
            if (_users.Any(u => u.Username == user.Username))
            {
                return false; // Пользователь уже существует
            }

            if (user.Id == 0)
                user.Id = _nextUserId++;
            _users.Add(user);
            return true;
        }

        public static void AddUser(User user)
        {
            if (user.Id == 0)
                user.Id = _nextUserId++;
            _users.Add(user);
        }

        public static void UpdateUser(User user)
        {
            var existing = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existing != null)
            {
                _users.Remove(existing);
                _users.Add(user);
            }
        }

        public static void DeleteUser(int id)
        {
            _users.RemoveAll(u => u.Id == id);
        }

        #endregion

        #region Методы для работы с корзиной

        public static List<CartItem> GetCartItems(int userId)
        {
            return _cartItems.Where(c => c.UserId == userId).ToList();
        }

        public static CartItem GetCartItem(int userId, int productId)
        {
            return _cartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
        }

        public static void AddToCart(int userId, int productId, int quantity = 1)
        {
            var existingItem = GetCartItem(userId, productId);
            if (existingItem != null)
            {
                // Если товар уже в корзине, увеличиваем количество
                existingItem.Quantity += quantity;
            }
            else
            {
                // Создаём новый элемент корзины
                var cartItem = new CartItem(_nextCartItemId++, userId, productId, quantity);
                _cartItems.Add(cartItem);
            }
        }

        public static void UpdateCartItem(CartItem cartItem)
        {
            var existing = _cartItems.FirstOrDefault(c => c.Id == cartItem.Id);
            if (existing != null)
            {
                _cartItems.Remove(existing);
                _cartItems.Add(cartItem);
            }
        }

        public static void RemoveFromCart(int userId, int productId)
        {
            _cartItems.RemoveAll(c => c.UserId == userId && c.ProductId == productId);
        }

        public static void ClearCart(int userId)
        {
            _cartItems.RemoveAll(c => c.UserId == userId);
        }

        public static decimal GetCartTotal(int userId)
        {
            decimal total = 0;
            foreach (var item in GetCartItems(userId))
            {
                var product = GetProduct(item.ProductId);
                if (product != null)
                {
                    total += product.Price * item.Quantity;
                }
            }
            return total;
        }

        #endregion
    }
}

