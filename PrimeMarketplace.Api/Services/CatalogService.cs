using Microsoft.EntityFrameworkCore;
using PrimeMarketplace.Api.Data;
using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Models;

namespace PrimeMarketplace.Api.Services;

public class CatalogService : ICatalogService
{
    private readonly AppDbContext _context;

    public CatalogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductResponseDto>> GetProductsAsync(string? search, int? categoryId, decimal? minPrice, decimal? maxPrice, bool includeHidden = false)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .AsQueryable();

        if (!includeHidden)
            query = query.Where(p => p.IsAvailable);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        var products = await query.ToListAsync();

        return products.Select(p => new ProductResponseDto(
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

    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var p = await _context.Products
            .Include(x => x.Category)
            .Include(x => x.Reviews)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null) return null;

        return new ProductResponseDto(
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
        );
    }

    public async Task<ProductResponseDto> CreateProductAsync(CreateOrUpdateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            ImagePath = dto.ImagePath,
            StockQuantity = dto.StockQuantity,
            PackQuantity = dto.PackQuantity,
            IsAvailable = dto.IsAvailable
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return (await GetProductByIdAsync(product.Id))!;
    }

    public async Task<bool> UpdateProductAsync(int id, CreateOrUpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Description = dto.Description;
        product.CategoryId = dto.CategoryId;
        product.ImagePath = dto.ImagePath;
        product.StockQuantity = dto.StockQuantity;
        product.PackQuantity = dto.PackQuantity;
        product.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetProductAvailabilityAsync(int id, bool isAvailable)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.IsAvailable = isAvailable;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        return await _context.Categories
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync();
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Category { Name = dto.Name };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return new CategoryDto(category.Id, category.Name);
    }

    public async Task<bool> UpdateCategoryAsync(int id, CreateCategoryDto dto)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return false;

        category.Name = dto.Name;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<PickupPointDto>> GetPickupPointsAsync()
    {
        return await _context.PickupPoints
            .Select(p => new PickupPointDto(p.Id, p.Address, p.WorkingHours))
            .ToListAsync();
    }

    public async Task<PickupPointDto> CreatePickupPointAsync(CreatePickupPointDto dto)
    {
        var point = new PickupPoint { Address = dto.Address, WorkingHours = dto.WorkingHours };
        _context.PickupPoints.Add(point);
        await _context.SaveChangesAsync();
        return new PickupPointDto(point.Id, point.Address, point.WorkingHours);
    }

    public async Task<List<ReviewDto>> GetProductReviewsAsync(int productId)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Id, r.User != null ? r.User.Login : "Пользователь", r.Rating, r.Comment, r.CreatedAt))
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> AddReviewAsync(int userId, CreateReviewDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return (false, "Оценка должна быть от 1 до 5");

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null)
            return (false, "Товар не найден");

        var review = new Review
        {
            ProductId = dto.ProductId,
            UserId = userId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        return (true, "Отзыв добавлен");
    }

    public async Task<bool> DeleteReviewAsync(int reviewId)
    {
        var review = await _context.Reviews.FindAsync(reviewId);
        if (review == null) return false;

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return true;
    }
}
