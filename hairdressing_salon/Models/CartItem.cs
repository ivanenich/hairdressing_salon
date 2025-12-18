namespace hairdressing_salon.Models
{
    /// <summary>
    /// Элемент корзины
    /// </summary>
    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; } // ID пользователя
        public int ProductId { get; set; } // ID товара
        public int Quantity { get; set; } // Количество

        public CartItem()
        {
        }

        public CartItem(int id, int userId, int productId, int quantity)
        {
            Id = id;
            UserId = userId;
            ProductId = productId;
            Quantity = quantity;
        }
    }
}

