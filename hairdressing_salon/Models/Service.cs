using System;

namespace hairdressing_salon.Models
{
    /// <summary>
    /// Модель услуги парикмахерской
    /// </summary>
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; } // Цена услуги
        public int DurationMinutes { get; set; } // Длительность в минутах

        public Service()
        {
            Name = "";
            Description = "";
        }

        public Service(int id, string name, string description, decimal price, int durationMinutes)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            DurationMinutes = durationMinutes;
        }

        public override string ToString()
        {
            return $"{Name} - {Price}₽ ({DurationMinutes} мин.)";
        }
    }
}

