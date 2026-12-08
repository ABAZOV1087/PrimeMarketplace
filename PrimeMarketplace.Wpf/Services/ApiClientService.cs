using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using PrimeMarketplace.Wpf.Models;

namespace PrimeMarketplace.Wpf.Services;

public class ApiClientService
{
    private static readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:5129/")
    };

    public static string? Token { get; private set; }
    public static string CurrentLogin { get; private set; } = "Гость";
    public static string CurrentRole { get; private set; } = "Guest";
    public static bool IsAuthorized => !string.IsNullOrEmpty(Token);
    public static bool IsAdmin => CurrentRole == "Admin";

    private static void AttachToken()
    {
        if (!string.IsNullOrEmpty(Token))
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        else
            _http.DefaultRequestHeaders.Authorization = null;
    }

    public static void Logout()
    {
        Token = null;
        CurrentLogin = "Гость";
        CurrentRole = "Guest";
        AttachToken();
    }

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        var raw = await response.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("message", out var msg))
                return msg.GetString() ?? "Ошибка сервера";
        }
        catch { }
        return $"Ошибка HTTP {(int)response.StatusCode}";
    }

    public static async Task<(bool Ok, string Message)> LoginAsync(string login, string password)
    {
        var resp = await _http.PostAsJsonAsync("api/auth/login", new { login, password });
        if (!resp.IsSuccessStatusCode)
            return (false, await ReadErrorMessageAsync(resp));

        var data = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        if (data == null) return (false, "Пустой ответ сервера");

        Token = data.Token;
        CurrentLogin = data.Login;
        CurrentRole = data.Role;
        AttachToken();
        return (true, "Вход выполнен");
    }

    public static async Task<(bool Ok, string Message)> RegisterAsync(string login, string password, string confirmPassword)
    {
        var resp = await _http.PostAsJsonAsync("api/auth/register", new { login, password, confirmPassword });
        if (!resp.IsSuccessStatusCode)
            return (false, await ReadErrorMessageAsync(resp));

        return (true, "Регистрация прошла успешно");
    }

    public static async Task<List<CategoryItem>> GetCategoriesAsync()
    {
        return await _http.GetFromJsonAsync<List<CategoryItem>>("api/categories") ?? [];
    }

    public static async Task<List<PickupPointItem>> GetPickupPointsAsync()
    {
        return await _http.GetFromJsonAsync<List<PickupPointItem>>("api/pickup-points") ?? [];
    }

    public static async Task<List<ProductItem>> GetProductsAsync(string? search = null, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null, bool includeHidden = false)
    {
        AttachToken();
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (categoryId.HasValue && categoryId.Value > 0) query.Add($"categoryId={categoryId.Value}");
        if (minPrice.HasValue) query.Add($"minPrice={minPrice.Value}");
        if (maxPrice.HasValue) query.Add($"maxPrice={maxPrice.Value}");
        if (includeHidden) query.Add("includeHidden=true");

        string url = "api/products" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
        return await _http.GetFromJsonAsync<List<ProductItem>>(url) ?? [];
    }

    public static async Task<List<ReviewItem>> GetReviewsAsync(int productId)
    {
        return await _http.GetFromJsonAsync<List<ReviewItem>>($"api/products/{productId}/reviews") ?? [];
    }

    public static async Task<(bool Ok, string Message)> AddReviewAsync(int productId, int rating, string comment)
    {
        AttachToken();
        var resp = await _http.PostAsJsonAsync("api/reviews", new { productId, rating, comment });
        return resp.IsSuccessStatusCode ? (true, "Отзыв добавлен") : (false, await ReadErrorMessageAsync(resp));
    }

    public static async Task<bool> DeleteReviewAsync(int reviewId)
    {
        AttachToken();
        var resp = await _http.DeleteAsync($"api/reviews/{reviewId}");
        return resp.IsSuccessStatusCode;
    }

    public static async Task<CartData> GetCartAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<CartData>("api/cart") ?? new CartData();
    }

    public static async Task<(bool Ok, string Message)> AddToCartAsync(int productId, int quantity = 1)
    {
        AttachToken();
        var resp = await _http.PostAsJsonAsync("api/cart", new { productId, quantity });
        return resp.IsSuccessStatusCode ? (true, "Добавлено в корзину") : (false, await ReadErrorMessageAsync(resp));
    }

    public static async Task<(bool Ok, string Message)> UpdateCartQuantityAsync(int productId, int quantity)
    {
        AttachToken();
        var resp = await _http.PutAsJsonAsync("api/cart", new { productId, quantity });
        return resp.IsSuccessStatusCode ? (true, "Обновлено") : (false, await ReadErrorMessageAsync(resp));
    }

    public static async Task<bool> RemoveFromCartAsync(int productId)
    {
        AttachToken();
        var resp = await _http.DeleteAsync($"api/cart/{productId}");
        return resp.IsSuccessStatusCode;
    }

    public static async Task<List<ProductItem>> GetFavoritesAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<ProductItem>>("api/favorites") ?? [];
    }

    public static async Task<(bool Ok, string Message)> AddToFavoritesAsync(int productId)
    {
        AttachToken();
        var resp = await _http.PostAsync($"api/favorites/{productId}", null);
        return resp.IsSuccessStatusCode ? (true, "Добавлено в избранное") : (false, await ReadErrorMessageAsync(resp));
    }

    public static async Task<bool> RemoveFromFavoritesAsync(int productId)
    {
        AttachToken();
        var resp = await _http.DeleteAsync($"api/favorites/{productId}");
        return resp.IsSuccessStatusCode;
    }

    public static async Task<(bool Ok, string Message)> MoveFavoriteToCartAsync(int productId)
    {
        AttachToken();
        var resp = await _http.PostAsync($"api/favorites/{productId}/move-to-cart", null);
        return resp.IsSuccessStatusCode ? (true, "Перенесено в корзину") : (false, await ReadErrorMessageAsync(resp));
    }

    public static async Task<(bool Ok, string Message)> CreateOrderAsync(int deliveryType, string? deliveryAddress, int? pickupPointId, int? directProductId = null, int? directQuantity = null)
    {
        AttachToken();
        var resp = await _http.PostAsJsonAsync("api/orders", new { deliveryType, deliveryAddress, pickupPointId, directProductId, directQuantity });
        return resp.IsSuccessStatusCode ? (true, "Заказ оформлен") : (false, await ReadErrorMessageAsync(resp));
    }

    public static async Task<List<OrderItemData>> GetMyOrdersAsync(bool sortAsc = false)
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<OrderItemData>>($"api/orders/my?sortAsc={sortAsc}") ?? [];
    }

    public static async Task<List<OrderItemData>> GetAllOrdersAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<OrderItemData>>("api/orders/all") ?? [];
    }

    public static async Task<bool> UpdateOrderStatusAsync(int orderId, int statusIndex)
    {
        AttachToken();
        var resp = await _http.PatchAsync($"api/orders/{orderId}/status?status={statusIndex}", null);
        return resp.IsSuccessStatusCode;
    }

    public static async Task<bool> CreateProductAsync(object dto)
    {
        AttachToken();
        var resp = await _http.PostAsJsonAsync("api/products", dto);
        return resp.IsSuccessStatusCode;
    }

    public static async Task<bool> UpdateProductAsync(int id, object dto)
    {
        AttachToken();
        var resp = await _http.PutAsJsonAsync($"api/products/{id}", dto);
        return resp.IsSuccessStatusCode;
    }

    public static async Task<bool> SetProductAvailabilityAsync(int id, bool isAvailable)
    {
        AttachToken();
        var resp = await _http.PatchAsync($"api/products/{id}/availability?isAvailable={isAvailable}", null);
        return resp.IsSuccessStatusCode;
    }

    public static async Task<bool> CreateCategoryAsync(string name)
    {
        AttachToken();
        var resp = await _http.PostAsJsonAsync("api/categories", new { name });
        return resp.IsSuccessStatusCode;
    }

    public static async Task<bool> CreatePickupPointAsync(string address, string workingHours)
    {
        AttachToken();
        var resp = await _http.PostAsJsonAsync("api/pickup-points", new { address, workingHours });
        return resp.IsSuccessStatusCode;
    }
}
