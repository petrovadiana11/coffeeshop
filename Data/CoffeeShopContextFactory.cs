using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CoffeeShopApp.Data;

public class CoffeeShopContextFactory : IDesignTimeDbContextFactory<CoffeeShopContext>
{
    public CoffeeShopContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CoffeeShopContext>()
            .UseSqlite("Data Source=coffeeshop.db")
            .UseLazyLoadingProxies()
            .Options;

        return new CoffeeShopContext(options);
    }
}
