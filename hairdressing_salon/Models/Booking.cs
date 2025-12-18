using System;

namespace hairdressing_salon.Models
{
    /// <summary>
    /// Модель записи клиента на услугу
    /// </summary>
    public class Booking
    {
        public int Id { get; set; }
        public int ClientId { get; set; } // ID клиента
        public string ClientName { get; set; } // Имя клиента
        public string ClientContact { get; set; } // Контакт (телефон или email)
        public int BarberId { get; set; } // ID мастера
        public int ServiceId { get; set; } // ID услуги
        public DateTime DateTime { get; set; } // Дата и время записи
        public string Status { get; set; } // Статус (например, "Запланировано", "Завершено", "Отменено")

        public Booking()
        {
            ClientName = "";
            ClientContact = "";
            Status = "Запланировано";
        }

        public Booking(int id, int clientId, string clientName, string clientContact, 
                       int barberId, int serviceId, DateTime dateTime)
        {
            Id = id;
            ClientId = clientId;
            ClientName = clientName;
            ClientContact = clientContact;
            BarberId = barberId;
            ServiceId = serviceId;
            DateTime = dateTime;
            Status = "Запланировано";
        }

        public override string ToString()
        {
            return $"{ClientName} - {DateTime:dd.MM.yyyy HH:mm}";
        }
    }
}

