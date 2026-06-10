using System.ComponentModel.DataAnnotations;

namespace CoffeeShopApp.Data
{
    public class CoffeeItem
    {
        public int CoffeeItemId { get; set; }

        [Required(ErrorMessage = "Укажите название напитка!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Длина строки должна быть от 2 до 100 символов")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Укажите описание!")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Длина строки должна быть от 5 до 500 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Укажите цену!")]
        [Range(0.01, 100000, ErrorMessage = "Цена должна быть положительной")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Укажите категорию!")]
        public int CategoryId { get; set; }

        public string? ImagePath { get; set; }

        public virtual Category? Category { get; set; }
        public virtual ICollection<OrderItem>? OrderItems { get; set; }

        public string GetFormattedPrice() => Price.ToString("0.00");
    }
}
