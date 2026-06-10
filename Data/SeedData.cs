using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopApp.Data;

public class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        var factory = serviceProvider.GetRequiredService<IDbContextFactory<CoffeeShopContext>>();
        using var context = factory.CreateDbContext();

        EnsureRoles(context);
        EnsureAdmin(context);

        if (context.Cities.Any())
            return;

        context.Cities.AddRange(
            new City { CityName = "Москва" },
            new City { CityName = "Санкт-Петербург" },
            new City { CityName = "Казань" },
            new City { CityName = "Новосибирск" }
        );
        context.SaveChanges();

        context.Categories.AddRange(
            new Category { CategoryName = "Кофе" },
            new Category { CategoryName = "Чай" },
            new Category { CategoryName = "Десерты" },
            new Category { CategoryName = "Холодные напитки" }
        );
        context.SaveChanges();

        var catCoffee  = context.Categories.First(c => c.CategoryName == "Кофе").CategoryId;
        var catTea     = context.Categories.First(c => c.CategoryName == "Чай").CategoryId;
        var catDessert = context.Categories.First(c => c.CategoryName == "Десерты").CategoryId;
        var catCold    = context.Categories.First(c => c.CategoryName == "Холодные напитки").CategoryId;

        context.CoffeeItems.AddRange(
            new CoffeeItem { Name = "Эспрессо",       Description = "Классический крепкий кофе, 30 мл",          Price = 150, CategoryId = catCoffee },
            new CoffeeItem { Name = "Американо",      Description = "Эспрессо с горячей водой, 200 мл",           Price = 200, CategoryId = catCoffee },
            new CoffeeItem { Name = "Капучино",       Description = "Эспрессо с молочной пенкой, 300 мл",         Price = 280, CategoryId = catCoffee },
            new CoffeeItem { Name = "Латте",          Description = "Мягкий кофе с молоком, 400 мл",              Price = 320, CategoryId = catCoffee },
            new CoffeeItem { Name = "Флэт Уайт",     Description = "Двойной эспрессо с молоком, 200 мл",          Price = 300, CategoryId = catCoffee },
            new CoffeeItem { Name = "Раф кофе",      Description = "Эспрессо с кедровыми орехами и сливками",     Price = 350, CategoryId = catCoffee },
            new CoffeeItem { Name = "Чай чёрный",    Description = "Классический чёрный чай, 300 мл",             Price = 150, CategoryId = catTea },
            new CoffeeItem { Name = "Матча латте",   Description = "Японский зелёный чай с молоком, 300 мл",      Price = 310, CategoryId = catTea },
            new CoffeeItem { Name = "Чизкейк",       Description = "Нежный сливочный чизкейк на песочном корже",  Price = 280, CategoryId = catDessert },
            new CoffeeItem { Name = "Тирамису",      Description = "Итальянский десерт с маскарпоне и кофе",      Price = 300, CategoryId = catDessert },
            new CoffeeItem { Name = "Лимонад",       Description = "Свежий лимонад с клубникой, 400 мл",          Price = 250, CategoryId = catCold },
            new CoffeeItem { Name = "Холодный кофе", Description = "Айс-кофе с молоком, 400 мл",                  Price = 290, CategoryId = catCold }
        );
        context.SaveChanges();
    }

    public static void EnsureRoles(CoffeeShopContext context)
    {
        EnsureRole(context, "Administrator");
        EnsureRole(context, "User");
    }

    private static void EnsureRole(CoffeeShopContext context, string roleName)
    {
        if (context.Roles.Any(r => r.NormalizedName == roleName.ToUpperInvariant()))
            return;

        context.Roles.Add(new IdentityRole(roleName));
        context.SaveChanges();
    }

    private static void EnsureAdmin(CoffeeShopContext context)
    {
        const string adminEmail = "admin@coffeeshop.ru";

        if (context.Users.Any(u => u.NormalizedEmail == adminEmail.ToUpperInvariant()))
            return;

        if (!context.Cities.Any())
            return;

        var adminRole = context.Roles.FirstOrDefault(r => r.NormalizedName == "ADMINISTRATOR");
        if (adminRole is null)
            return;

        var adminUser = new ApplicationUser
        {
            UserName           = adminEmail,
            Email              = adminEmail,
            NormalizedEmail    = adminEmail.ToUpperInvariant(),
            NormalizedUserName = adminEmail.ToUpperInvariant(),
            EmailConfirmed     = true,
            LockoutEnabled     = true,
            Surname            = "Иванов",
            FirstName          = "Иван",
            Patronymic         = "Иванович",
            CityId             = context.Cities.First().CityId
        };

        var hasher = new PasswordHasher<ApplicationUser>();
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin123!");

        context.Users.Add(adminUser);
        context.SaveChanges();

        context.UserRoles.Add(new IdentityUserRole<string>
        {
            RoleId = adminRole.Id,
            UserId = adminUser.Id
        });
        context.SaveChanges();
    }
}
