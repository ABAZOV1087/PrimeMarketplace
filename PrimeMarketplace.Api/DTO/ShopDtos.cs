using PrimeMarketplace.Api.Models;

namespace PrimeMarketplace.Api.DTO;

public record CategoryDto(int Id, string Name);
public record CreateCategoryDto(string Name);

public record PickupPointDto(int Id, string Address, string WorkingHours);
public record CreatePickupPointDto(string Address, string WorkingHours);

public record ReviewDto(int Id, string UserLogin, int Rating, string Comment, DateTime CreatedAt);
public record CreateReviewDto(int ProductId, int Rating, string Comment);

public record ProductResponseDto(
    int Id,
    string Name,
    decimal Price,
    string Description,
    int CategoryId,
    string CategoryName,
    string ImagePath,
    double AverageRating,
    int StockQuantity,
    int PackQuantity,
    bool IsAvailable
);

public record CreateOrUpdateProductDto(
    string Name,
    decimal Price,
    string Description,
    int CategoryId,
    string ImagePath,
    int StockQuantity,
    int PackQuantity,
    bool IsAvailable
);

public record CartItemResponseDto(
    int ProductId,
    string ProductName,
    string ImagePath,
    decimal UnitPrice,
    int Quantity,
    decimal TotalItemPrice
);

public record CartResponseDto(
    List<CartItemResponseDto> Items,
    decimal TotalCartPrice
);

public record AddToCartDto(int ProductId, int Quantity);
public record UpdateCartQuantityDto(int ProductId, int Quantity);

public record CreateOrderDto(
    DeliveryType DeliveryType,
    string? DeliveryAddress,
    int? PickupPointId,
    int? DirectProductId,
    int? DirectQuantity
);

public record OrderItemResponseDto(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPriceAtPurchase,
    decimal TotalItemPrice
);

public record OrderResponseDto(
    int Id,
    DateTime CreatedAt,
    string Status,
    decimal TotalPrice,
    string DeliveryType,
    string? DeliveryAddress,
    string? PickupPointAddress,
    List<OrderItemResponseDto> Items
);
