namespace PrimeMarketplace.Wpf.Models;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = "Guest";
}

public class CategoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class PickupPointItem
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
}

public class ProductItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int StockQuantity { get; set; }
    public int PackQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public string FullImagePath => System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", ImagePath);
}

public class ReviewItem
{
    public int Id { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CartLineItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalItemPrice { get; set; }
}

public class CartData
{
    public List<CartLineItem> Items { get; set; } = [];
    public decimal TotalCartPrice { get; set; }
}

public class OrderLineItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPriceAtPurchase { get; set; }
    public decimal TotalItemPrice { get; set; }
}

public class OrderItemData
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public string DeliveryType { get; set; } = string.Empty;
    public string? DeliveryAddress { get; set; }
    public string? PickupPointAddress { get; set; }
    public List<OrderLineItem> Items { get; set; } = [];
}
