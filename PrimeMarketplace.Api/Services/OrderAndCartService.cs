using Microsoft.EntityFrameworkCore;
using PrimeMarketplace.Api.Data;
using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Models;

namespace PrimeMarketplace.Api.Services;

public class OrderAndCartService : IOrderAndCartService
{
    private readonly AppDbContext _context;

    public OrderAndCartService(AppDbContext context)
    {
        _context = context;
    }

    private async Task<Cart> GetOrCreateUserCartAsync(int userId)
    {
        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateUserCartAsync(userId);
        var items = cart.Items.Select(i => new CartItemResponseDto(
            i.ProductId,
            i.Product?.Name ?? "Товар",
            i.Product?.ImagePath ?? string.Empty,
            i.Product?.Price ?? 0m,
            i.Quantity,
            (i.Product?.Price ?? 0m) * i.Quantity
        )).ToList();

        return new CartResponseDto(items, items.Sum(x => x.TotalItemPrice));
    }

    public async Task<(bool Success, string Message)> AddToCartAsync(int userId, AddToCartDto dto)
    {
        if (dto.Quantity <= 0)
            return (false, "Количество должно быть больше нуля");

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null || !product.IsAvailable)
            return (false, "Товар недоступен для покупки");

        var cart = await GetOrCreateUserCartAsync(userId);
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        int newQuantity = (existingItem?.Quantity ?? 0) + dto.Quantity;

        if (newQuantity > product.StockQuantity)
            return (false, $"На складе доступно только {product.StockQuantity} шт.");

        if (existingItem != null)
            existingItem.Quantity = newQuantity;
        else
            cart.Items.Add(new CartItem { CartId = cart.Id, ProductId = dto.ProductId, Quantity = dto.Quantity });

        await _context.SaveChangesAsync();
        return (true, "Товар добавлен в корзину");
    }

    public async Task<(bool Success, string Message)> UpdateCartItemQuantityAsync(int userId, UpdateCartQuantityDto dto)
    {
        var cart = await GetOrCreateUserCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (item == null)
            return (false, "Товар не найден в корзине");

        if (dto.Quantity <= 0)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            return (true, "Товар удалён из корзины");
        }

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null || dto.Quantity > product.StockQuantity)
            return (false, $"На складе доступно только {product?.StockQuantity ?? 0} шт.");

        item.Quantity = dto.Quantity;
        await _context.SaveChangesAsync();
        return (true, "Количество обновлено");
    }

    public async Task<bool> RemoveFromCartAsync(int userId, int productId)
    {
        var cart = await GetOrCreateUserCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null) return false;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ProductResponseDto>> GetFavoritesAsync(int userId)
    {
        var favorites = await _context.Favorites
            .Include(f => f.Product)
                .ThenInclude(p => p!.Category)
            .Include(f => f.Product)
                .ThenInclude(p => p!.Reviews)
            .Where(f => f.UserId == userId && f.Product != null)
            .Select(f => f.Product!)
            .ToListAsync();

        return favorites.Select(p => new ProductResponseDto(
            p.Id,
            p.Name,
            p.Price,
            p.Description,
            p.CategoryId,
            p.Category?.Name ?? "Без категории",
            p.ImagePath,
            p.Reviews.Count > 0 ? Math.Round(p.Reviews.Average(r => r.Rating), 1) : 0.0,
            p.StockQuantity,
            p.PackQuantity,
            p.IsAvailable
        )).ToList();
    }

    public async Task<(bool Success, string Message)> AddToFavoritesAsync(int userId, int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            return (false, "Товар не найден");

        if (await _context.Favorites.AnyAsync(f => f.UserId == userId && f.ProductId == productId))
            return (false, "Товар уже в избранном");

        _context.Favorites.Add(new Favorite { UserId = userId, ProductId = productId });
        await _context.SaveChangesAsync();
        return (true, "Добавлено в избранное");
    }

    public async Task<bool> RemoveFromFavoritesAsync(int userId, int productId)
    {
        var fav = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);
        if (fav == null) return false;

        _context.Favorites.Remove(fav);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> MoveFavoriteToCartAsync(int userId, int productId)
    {
        var addResult = await AddToCartAsync(userId, new AddToCartDto(productId, 1));
        if (!addResult.Success)
            return addResult;

        await RemoveFromFavoritesAsync(userId, productId);
        return (true, "Товар перенесён из избранного в корзину");
    }

    public async Task<(bool Success, string Message, int? OrderId)> CreateOrderAsync(int userId, CreateOrderDto dto)
    {
        var itemsToOrder = new List<(Product Product, int Quantity)>();
        Cart? userCart = null;

        if (dto.DirectProductId.HasValue)
        {
            int qty = dto.DirectQuantity ?? 1;
            if (qty <= 0)
                return (false, "Некорректное количество товара", null);

            var product = await _context.Products.FindAsync(dto.DirectProductId.Value);
            if (product == null || !product.IsAvailable)
                return (false, "Товар недоступен для покупки", null);

            if (product.StockQuantity < qty)
                return (false, $"Недостаточно товара '{product.Name}' на складе", null);

            itemsToOrder.Add((product, qty));
        }
        else
        {
            userCart = await GetOrCreateUserCartAsync(userId);
            if (userCart.Items.Count == 0)
                return (false, "Корзина пуста", null);

            foreach (var cartItem in userCart.Items)
            {
                var product = await _context.Products.FindAsync(cartItem.ProductId);
                if (product == null || !product.IsAvailable)
                    return (false, $"Товар '{cartItem.Product?.Name}' больше не продаётся", null);

                if (product.StockQuantity < cartItem.Quantity)
                    return (false, $"Недостаточно товара '{product.Name}' на складе (доступно: {product.StockQuantity})", null);

                itemsToOrder.Add((product, cartItem.Quantity));
            }
        }

        decimal totalPrice = itemsToOrder.Sum(x => x.Product.Price * x.Quantity);

        if (totalPrice < 600m && dto.DeliveryType == DeliveryType.Courier)
            return (false, "Доставка курьером доступна только для заказов от 600 рублей. Выберите самовывоз из ПВЗ", null);

        if (dto.DeliveryType == DeliveryType.Courier && string.IsNullOrWhiteSpace(dto.DeliveryAddress))
            return (false, "Укажите адрес доставки", null);

        if (dto.DeliveryType == DeliveryType.Pickup)
        {
            if (!dto.PickupPointId.HasValue || !await _context.PickupPoints.AnyAsync(p => p.Id == dto.PickupPointId.Value))
                return (false, "Выберите существующий пункт выдачи заказов (ПВЗ)", null);
        }

        var order = new Order
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            TotalPrice = totalPrice,
            DeliveryType = dto.DeliveryType,
            DeliveryAddress = dto.DeliveryType == DeliveryType.Courier ? dto.DeliveryAddress : null,
            PickupPointId = dto.DeliveryType == DeliveryType.Pickup ? dto.PickupPointId : null,
            Status = OrderStatus.Created
        };

        foreach (var (product, quantity) in itemsToOrder)
        {
            product.StockQuantity -= quantity;
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = quantity,
                UnitPriceAtPurchase = product.Price
            });
        }

        _context.Orders.Add(order);

        if (userCart != null)
            _context.CartItems.RemoveRange(userCart.Items);

        await _context.SaveChangesAsync();
        return (true, "Заказ успешно оформлен", order.Id);
    }

    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId, bool sortAsc = false)
    {
        var query = _context.Orders
            .Include(o => o.PickupPoint)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .Where(o => o.UserId == userId);

        query = sortAsc ? query.OrderBy(o => o.CreatedAt) : query.OrderByDescending(o => o.CreatedAt);

        var orders = await query.ToListAsync();
        return MapOrders(orders);
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _context.Orders
            .Include(o => o.PickupPoint)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return MapOrders(orders);
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return false;

        order.Status = status;
        await _context.SaveChangesAsync();
        return true;
    }

    private static List<OrderResponseDto> MapOrders(List<Order> orders)
    {
        return orders.Select(o => new OrderResponseDto(
            o.Id,
            o.CreatedAt,
            o.Status.ToString(),
            o.TotalPrice,
            o.DeliveryType.ToString(),
            o.DeliveryAddress,
            o.PickupPoint?.Address,
            o.Items.Select(i => new OrderItemResponseDto(
                i.ProductId,
                i.Product?.Name ?? "Товар",
                i.Quantity,
                i.UnitPriceAtPurchase,
                i.UnitPriceAtPurchase * i.Quantity
            )).ToList()
        )).ToList();
    }
}
