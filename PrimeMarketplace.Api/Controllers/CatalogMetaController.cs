using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Services;

namespace PrimeMarketplace.Api.Controllers;

[ApiController]
[Route("api")]
public class CatalogMetaController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogMetaController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() => Ok(await _catalogService.GetCategoriesAsync());

    [HttpPost("categories")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto) => Ok(await _catalogService.CreateCategoryAsync(dto));

    [HttpPut("categories/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] CreateCategoryDto dto)
    {
        if (!await _catalogService.UpdateCategoryAsync(id, dto))
            return NotFound(new { message = "Категория не найдена" });
        return Ok(new { message = "Категория обновлена" });
    }

    [HttpGet("pickup-points")]
    public async Task<IActionResult> GetPickupPoints() => Ok(await _catalogService.GetPickupPointsAsync());

    [HttpPost("pickup-points")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreatePickupPoint([FromBody] CreatePickupPointDto dto) => Ok(await _catalogService.CreatePickupPointAsync(dto));

    [HttpGet("products/{productId:int}/reviews")]
    public async Task<IActionResult> GetReviews(int productId) => Ok(await _catalogService.GetProductReviewsAsync(productId));

    [HttpPost("reviews")]
    [Authorize]
    public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
    {
        if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId))
            return Unauthorized();

        var result = await _catalogService.AddReviewAsync(userId, dto);
        if (!result.Success) return BadRequest(new { message = result.Message });
        return Ok(new { message = result.Message });
    }

    [HttpDelete("reviews/{reviewId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteReview(int reviewId)
    {
        if (!await _catalogService.DeleteReviewAsync(reviewId))
            return NotFound(new { message = "Отзыв не найден" });
        return Ok(new { message = "Отзыв удалён" });
    }
}
