using PrimeMarketplace.Api.DTO;

namespace PrimeMarketplace.Api.Services;

public interface ICatalogService
{
    Task<List<ProductResponseDto>> GetProductsAsync(string? search, int? categoryId, decimal? minPrice, decimal? maxPrice, bool includeHidden = false);
    Task<ProductResponseDto?> GetProductByIdAsync(int id);
    Task<ProductResponseDto> CreateProductAsync(CreateOrUpdateProductDto dto);
    Task<bool> UpdateProductAsync(int id, CreateOrUpdateProductDto dto);
    Task<bool> SetProductAvailabilityAsync(int id, bool isAvailable);
    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);
    Task<bool> UpdateCategoryAsync(int id, CreateCategoryDto dto);
    Task<List<PickupPointDto>> GetPickupPointsAsync();
    Task<PickupPointDto> CreatePickupPointAsync(CreatePickupPointDto dto);
    Task<List<ReviewDto>> GetProductReviewsAsync(int productId);
    Task<(bool Success, string Message)> AddReviewAsync(int userId, CreateReviewDto dto);
    Task<bool> DeleteReviewAsync(int reviewId);
}
