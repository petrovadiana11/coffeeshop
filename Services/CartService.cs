using CoffeeShopApp.Data;

namespace CoffeeShopApp.Services;

public class CartItemDto
{
    public int CoffeeItemId { get; set; }
    public string Name { get; set; } = "";
    public string? ImagePath { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public class CartService
{
    private readonly List<CartItemDto> _items = [];

    public event Action? OnChange;

    public IReadOnlyList<CartItemDto> Items => _items.AsReadOnly();

    public int TotalCount => _items.Sum(i => i.Quantity);

    public decimal TotalPrice => _items.Sum(i => i.Quantity * i.UnitPrice);

    public bool IsEmpty => _items.Count == 0;

    public void AddItem(CoffeeItem item)
    {
        var existing = _items.FirstOrDefault(i => i.CoffeeItemId == item.CoffeeItemId);
        if (existing is not null)
            existing.Quantity++;
        else
            _items.Add(new CartItemDto
            {
                CoffeeItemId = item.CoffeeItemId,
                Name = item.Name ?? "",
                ImagePath = item.ImagePath,
                UnitPrice = item.Price,
                Quantity = 1
            });
        NotifyStateChanged();
    }

    public void RemoveItem(int coffeeItemId)
    {
        _items.RemoveAll(i => i.CoffeeItemId == coffeeItemId);
        NotifyStateChanged();
    }

    public void UpdateQuantity(int coffeeItemId, int quantity)
    {
        var item = _items.FirstOrDefault(i => i.CoffeeItemId == coffeeItemId);
        if (item is null) return;
        if (quantity < 1)
            _items.Remove(item);
        else
            item.Quantity = quantity;
        NotifyStateChanged();
    }

    public void Clear()
    {
        _items.Clear();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
