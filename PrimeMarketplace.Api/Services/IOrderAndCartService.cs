using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Models;

namespace PrimeMarketplace.Api.Services;

public interface IOrderAndCartService
{
    Task<CartResponseDto> GetCartAsync(int userId);
    Task<(bool Success, string Message)> AddToCartAsync(int userId, AddToCartDto dto);
    Task<(bool Success, string Message)> UpdateCartItemQuantityAsync(int userId, UpdateCartQuantityDto dto);
    Task<bool> RemoveFromCartAsync(int userId, int productId);
    Task<List<ProductResponseDto>> GetFavoritesAsync(int userId);
    Task<(bool Success, string Message)> AddToFavoritesAsync(int userId, int productId);
    Task<bool> RemoveFromFavoritesAsync(int userId, int productId);
    Task<(bool Success, string Message)> MoveFavoriteToCartAsync(int userId, int productId);
    Task<(bool Success, string Message, int? OrderId)> CreateOrderAsync(int userId, CreateOrderDto dto);
    Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId, bool sortAsc = false);
    Task<List<OrderResponseDto>> GetAllOrdersAsync();
    Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
}
