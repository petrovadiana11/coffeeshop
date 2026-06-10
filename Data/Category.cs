namespace CoffeeShopApp.Data
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public virtual ICollection<CoffeeItem>? CoffeeItems { get; set; }
    }
}
