using System.ComponentModel.DataAnnotations;

namespace CoffeeShopApp.Data
{
    public class Order
    {
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Укажите имя клиента!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Длина строки должна быть от 2 до 100 символов")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Укажите номер телефона!")]
        [StringLength(20, MinimumLength = 7, ErrorMessage = "Длина строки должна быть от 7 до 20 символов")]
        public string? Phone { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Укажите статус заказа!")]
        [StringLength(50, MinimumLength = 2)]
        public string? Status { get; set; } = "Новый";

        public decimal TotalPrice { get; set; }

        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<OrderItem>? OrderItems { get; set; }
    }
}
