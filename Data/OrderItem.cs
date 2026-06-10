using System.ComponentModel.DataAnnotations;

namespace CoffeeShopApp.Data
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public virtual Order? Order { get; set; }

        public int CoffeeItemId { get; set; }
        public virtual CoffeeItem? CoffeeItem { get; set; }

        [Range(1, 100, ErrorMessage = "Количество должно быть от 1 до 100")]
        public int Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }
    }
}
