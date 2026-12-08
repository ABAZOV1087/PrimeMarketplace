using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Services;

namespace PrimeMarketplace.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public ProductsController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int? categoryId, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] bool includeHidden = false)
    {
        bool canSeeHidden = includeHidden && User.IsInRole("Admin");
        var products = await _catalogService.GetProductsAsync(search, categoryId, minPrice, maxPrice, canSeeHidden);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _catalogService.GetProductByIdAsync(id);
        if (product == null) return NotFound(new { message = "Товар не найден" });
        return Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateOrUpdateProductDto dto)
    {
        var created = await _catalogService.CreateProductAsync(dto);
        return Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateOrUpdateProductDto dto)
    {
        if (!await _catalogService.UpdateProductAsync(id, dto))
            return NotFound(new { message = "Товар не найден" });

        return Ok(new { message = "Товар обновлён" });
    }

    [HttpPatch("{id:int}/availability")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetAvailability(int id, [FromQuery] bool isAvailable)
    {
        if (!await _catalogService.SetProductAvailabilityAsync(id, isAvailable))
            return NotFound(new { message = "Товар не найден" });

        return Ok(new { message = isAvailable ? "Товар возвращён в продажу" : "Товар снят с продажи" });
    }
}
