using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using hairdressing_salon.Models;

namespace hairdressing_salon.Services
{
    /// <summary>
    /// Простой сериализатор JSON без внешних зависимостей
    /// </summary>
    public static class SimpleJsonSerializer
    {
        public static void SaveProducts(List<Product> products, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[");
            for (int i = 0; i < products.Count; i++)
            {
                var p = products[i];
                sb.AppendLine("  {");
                sb.AppendLine($"    \"Id\": {p.Id},");
                sb.AppendLine($"    \"Name\": \"{EscapeJson(p.Name)}\",");
                sb.AppendLine($"    \"Description\": \"{EscapeJson(p.Description)}\",");
                sb.AppendLine($"    \"Price\": {p.Price},");
                sb.AppendLine($"    \"Category\": \"{EscapeJson(p.Category)}\",");
                sb.AppendLine($"    \"ImageUrl\": \"{EscapeJson(p.ImageUrl)}\"");
                sb.Append(i < products.Count - 1 ? "  }," : "  }");
                sb.AppendLine();
            }
            sb.AppendLine("]");
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static List<Product> LoadProducts(string filePath)
        {
            var products = new List<Product>();
            if (!File.Exists(filePath)) return products;

            try
            {
                string content = File.ReadAllText(filePath, Encoding.UTF8);
                // Простой парсер JSON - ищем объекты между { и }
                int pos = 0;
                while (pos < content.Length)
                {
                    int startObj = content.IndexOf('{', pos);
                    if (startObj == -1) break;
                    
                    int endObj = FindMatchingBrace(content, startObj);
                    if (endObj == -1) break;
                    
                    string objContent = content.Substring(startObj, endObj - startObj + 1);
                    Product product = ParseProduct(objContent);
                    if (product != null)
                    {
                        products.Add(product);
                    }
                    
                    pos = endObj + 1;
                }
            }
            catch
            {
                // Если ошибка парсинга, возвращаем пустой список
            }

            return products;
        }

        private static int FindMatchingBrace(string content, int start)
        {
            int depth = 1;
            for (int i = start + 1; i < content.Length; i++)
            {
                if (content[i] == '{') depth++;
                else if (content[i] == '}') depth--;
                if (depth == 0) return i;
            }
            return -1;
        }

        private static Product ParseProduct(string json)
        {
            try
            {
                var product = new Product();
                
                // Извлекаем Id
                var idMatch = Regex.Match(json, @"""Id""\s*:\s*(\d+)");
                if (idMatch.Success) product.Id = int.Parse(idMatch.Groups[1].Value);
                
                // Извлекаем Name
                var nameMatch = Regex.Match(json, @"""Name""\s*:\s*""([^""]*)""");
                if (nameMatch.Success) product.Name = UnescapeJson(nameMatch.Groups[1].Value);
                
                // Извлекаем Description
                var descMatch = Regex.Match(json, @"""Description""\s*:\s*""([^""]*)""");
                if (descMatch.Success) product.Description = UnescapeJson(descMatch.Groups[1].Value);
                
                // Извлекаем Price
                var priceMatch = Regex.Match(json, @"""Price""\s*:\s*([\d.]+)");
                if (priceMatch.Success) product.Price = decimal.Parse(priceMatch.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                
                // Извлекаем Category
                var catMatch = Regex.Match(json, @"""Category""\s*:\s*""([^""]*)""");
                if (catMatch.Success) product.Category = UnescapeJson(catMatch.Groups[1].Value);
                
                // Извлекаем ImageUrl
                var imgMatch = Regex.Match(json, @"""ImageUrl""\s*:\s*""([^""]*)""");
                if (imgMatch.Success) product.ImageUrl = UnescapeJson(imgMatch.Groups[1].Value);
                
                return product;
            }
            catch
            {
                return null;
            }
        }

        private static string ExtractStringValue(string line)
        {
            int start = line.IndexOf('"', line.IndexOf(':')) + 1;
            int end = line.LastIndexOf('"');
            if (start > 0 && end > start)
            {
                return UnescapeJson(line.Substring(start, end - start));
            }
            return "";
        }

        private static string EscapeJson(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }

        private static string UnescapeJson(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value
                .Replace("\\\"", "\"")
                .Replace("\\\\", "\\")
                .Replace("\\n", "\n")
                .Replace("\\r", "\r")
                .Replace("\\t", "\t");
        }
    }
}

