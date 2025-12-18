using System;
using System.Collections.Generic;

namespace hairdressing_salon.Models
{
    /// <summary>
    /// Модель мастера парикмахерской
    /// </summary>
    public class Barber
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; } // Специализация (например, "Женские стрижки", "Окрашивание")
        public int ExperienceYears { get; set; } // Опыт работы в годах
        public string Description { get; set; } // Описание мастера

        // Конструктор для удобства создания
        public Barber()
        {
            Name = "";
            Specialization = "";
            Description = "";
        }

        public Barber(int id, string name, string specialization, int experienceYears, string description)
        {
            Id = id;
            Name = name;
            Specialization = specialization;
            ExperienceYears = experienceYears;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Name} ({Specialization}, опыт {ExperienceYears} лет)";
        }
    }
}

