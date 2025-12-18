using System;

namespace hairdressing_salon.Models
{
    /// <summary>
    /// Модель товара для витрины
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; } // Категория (Шампуни, Уход, Кожа головы и т.д.)
        public string ImageUrl { get; set; } // URL изображения (можно оставить пустым для простоты)

        public Product()
        {
            Name = "";
            Description = "";
            Category = "";
            ImageUrl = "";
        }

        public Product(int id, string name, string description, decimal price, string category, string imageUrl = "")
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            Category = category;
            ImageUrl = imageUrl;
        }

        public override string ToString()
        {
            return $"{Name} - {Price}₽ ({Category})";
        }
    }
}

