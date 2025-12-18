using System;
using System.Collections.Generic;

namespace hairdressing_salon.Models
{
    /// <summary>
    /// Модель клиента (для отслеживания истории посещений)
    /// </summary>
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Contact { get; set; } // Телефон или email
        public int VisitCount { get; set; } // Счётчик посещений (изюминка!)
        public DateTime LastVisitDate { get; set; } // Дата последнего посещения

        public Client()
        {
            Name = "";
            Contact = "";
            VisitCount = 0;
        }

        public Client(int id, string name, string contact)
        {
            Id = id;
            Name = name;
            Contact = contact;
            VisitCount = 0;
            LastVisitDate = DateTime.MinValue;
        }

        public override string ToString()
        {
            return $"{Name} ({Contact}) - посещений: {VisitCount}";
        }
    }
}

