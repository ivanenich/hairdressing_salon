using System;
using System.Collections.Generic;
using System.Linq;
using hairdressing_salon.Models;
using hairdressing_salon.Services;

namespace hairdressing_salon.Services
{
    /// <summary>
    /// Сервис для работы с записями
    /// Содержит бизнес-логику проверки занятости мастера
    /// </summary>
    public static class BookingService
    {
        /// <summary>
        /// Проверяет, свободен ли мастер в указанное время
        /// </summary>
        /// <param name="barberId">ID мастера</param>
        /// <param name="dateTime">Дата и время записи</param>
        /// <param name="serviceDurationMinutes">Длительность услуги в минутах</param>
        /// <returns>true, если мастер свободен; false, если занят</returns>
        public static bool IsBarberAvailable(int barberId, DateTime dateTime, int serviceDurationMinutes)
        {
            // Получаем все записи мастера на этот день
            var barberBookings = DataStorage.GetBookingsByBarber(barberId)
                .Where(b => b.DateTime.Date == dateTime.Date && b.Status == "Запланировано")
                .ToList();

            // Вычисляем время окончания новой записи
            var newBookingEnd = dateTime.AddMinutes(serviceDurationMinutes);

            // Проверяем пересечения с существующими записями
            foreach (var existingBooking in barberBookings)
            {
                var service = DataStorage.GetService(existingBooking.ServiceId);
                if (service == null) continue;

                var existingStart = existingBooking.DateTime;
                var existingEnd = existingStart.AddMinutes(service.DurationMinutes);

                // Проверяем пересечение интервалов
                // Новое время не должно пересекаться с существующим
                if (dateTime < existingEnd && newBookingEnd > existingStart)
                {
                    return false; // Мастер занят
                }
            }

            return true; // Мастер свободен
        }

        /// <summary>
        /// Получает доступные временные слоты для мастера в указанный день
        /// </summary>
        /// <param name="barberId">ID мастера</param>
        /// <param name="date">Дата</param>
        /// <param name="serviceDurationMinutes">Длительность услуги в минутах</param>
        /// <returns>Список доступных временных слотов</returns>
        public static List<DateTime> GetAvailableTimeSlots(int barberId, DateTime date, int serviceDurationMinutes)
        {
            var availableSlots = new List<DateTime>();

            // Рабочие часы: с 9:00 до 18:00
            var startTime = date.Date.AddHours(9);
            var endTime = date.Date.AddHours(18);

            // Слоты по 30 минут
            var currentTime = startTime;
            while (currentTime.AddMinutes(serviceDurationMinutes) <= endTime)
            {
                if (IsBarberAvailable(barberId, currentTime, serviceDurationMinutes))
                {
                    availableSlots.Add(currentTime);
                }
                currentTime = currentTime.AddMinutes(30); // Следующий слот через 30 минут
            }

            return availableSlots;
        }

        /// <summary>
        /// Создаёт новую запись с проверкой занятости
        /// </summary>
        /// <param name="clientName">Имя клиента</param>
        /// <param name="clientContact">Контакт клиента</param>
        /// <param name="barberId">ID мастера</param>
        /// <param name="serviceId">ID услуги</param>
        /// <param name="dateTime">Дата и время</param>
        /// <returns>Созданная запись или null, если мастер занят</returns>
        public static Booking CreateBooking(string clientName, string clientContact, 
                                           int barberId, int serviceId, DateTime dateTime)
        {
            var service = DataStorage.GetService(serviceId);
            if (service == null)
                throw new ArgumentException("Услуга не найдена");

            // Проверяем занятость
            if (!IsBarberAvailable(barberId, dateTime, service.DurationMinutes))
            {
                return null; // Мастер занят
            }

            // Получаем или создаём клиента
            var client = DataStorage.GetOrCreateClient(clientName, clientContact);

            // Создаём запись
            var booking = new Booking(0, client.Id, clientName, clientContact, 
                                     barberId, serviceId, dateTime);
            DataStorage.AddBooking(booking);

            // Увеличиваем счётчик посещений клиента (изюминка!)
            DataStorage.IncrementClientVisitCount(client.Id);

            return booking;
        }

        /// <summary>
        /// Получает рекомендации товаров на основе выбранной услуги
        /// Это одна из "изюминок" приложения
        /// </summary>
        /// <param name="serviceId">ID услуги</param>
        /// <returns>Список рекомендованных товаров</returns>
        public static List<Product> GetRecommendedProducts(int serviceId)
        {
            var service = DataStorage.GetService(serviceId);
            if (service == null)
                return new List<Product>();

            var recommendations = new List<Product>();
            var allProducts = DataStorage.GetAllProducts();

            // Простая логика рекомендаций на основе названия услуги
            if (service.Name.Contains("Окрашивание"))
            {
                // Для окрашивания рекомендуем уходовые средства
                recommendations.AddRange(allProducts.Where(p => 
                    p.Category == "Уход" || p.Name.Contains("маска")));
            }
            else if (service.Name.Contains("Стрижка"))
            {
                // Для стрижки рекомендуем шампуни и средства для кожи головы
                recommendations.AddRange(allProducts.Where(p => 
                    p.Category == "Шампуни" || p.Category == "Кожа головы"));
            }
            else if (service.Name.Contains("SPA"))
            {
                // Для SPA рекомендуем уходовые средства
                recommendations.AddRange(allProducts.Where(p => 
                    p.Category == "Уход" || p.Category == "Кожа головы"));
            }

            // Если рекомендаций нет, возвращаем популярные товары (первые 3)
            if (recommendations.Count == 0)
            {
                recommendations = allProducts.Take(3).ToList();
            }

            return recommendations.Distinct().Take(3).ToList(); // Максимум 3 рекомендации
        }
    }
}

