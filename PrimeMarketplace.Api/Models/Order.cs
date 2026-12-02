namespace PrimeMarketplace.Api.Models;

public enum DeliveryType
{
    Pickup,
    Courier
}

public enum OrderStatus
{
    Created,
    InProcessing,
    InDelivery,
    ReadyForPickup,
    Completed,
    Cancelled
}

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public decimal TotalPrice { get; set; }
    public DeliveryType DeliveryType { get; set; }
    public string? DeliveryAddress { get; set; }
    public int? PickupPointId { get; set; }
    public PickupPoint? PickupPoint { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Created;
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPriceAtPurchase { get; set; }
}
