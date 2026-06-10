using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CoffeeShopApp.Data;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Укажите фамилию!")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Длина строки должна быть от 3 до 50 символов")]
    public string? Surname { get; set; }

    [Required(ErrorMessage = "Укажите имя!")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Длина строки должна быть от 2 до 50 символов")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "Укажите отчество!")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Длина строки должна быть от 3 до 50 символов")]
    public string? Patronymic { get; set; }

    [Required(ErrorMessage = "Укажите город!")]
    public int? CityId { get; set; }

    public virtual City? City { get; set; }
    public virtual ICollection<Order>? Orders { get; set; }
}
