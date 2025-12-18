using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using hairdressing_salon.Models;

namespace hairdressing_salon.Services
{
    /// <summary>
    /// Сервис для сохранения и загрузки данных в JSON файл
    /// </summary>
    public static class DataPersistence
    {
        private static string DataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HairdressingSalon");
        private static string ProductsFile = Path.Combine(DataFolder, "products.json");

        static DataPersistence()
        {
            // Создаём папку для данных, если её нет
            if (!Directory.Exists(DataFolder))
            {
                Directory.CreateDirectory(DataFolder);
            }
        }

        public static void SaveProducts(List<Product> products)
        {
            try
            {
                SimpleJsonSerializer.SaveProducts(products, ProductsFile);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Ошибка сохранения товаров: {ex.Message}", 
                    "Ошибка", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        public static List<Product> LoadProducts()
        {
            try
            {
                return SimpleJsonSerializer.LoadProducts(ProductsFile);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", 
                    "Ошибка", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
            return new List<Product>();
        }
    }
}

