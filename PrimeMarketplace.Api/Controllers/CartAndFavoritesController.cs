using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Services;

namespace PrimeMarketplace.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class CartAndFavoritesController : ControllerBase
{
    private readonly IOrderAndCartService _service;

    public CartAndFavoritesController(IOrderAndCartService service)
    {
        _service = service;
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet("cart")]
    public async Task<IActionResult> GetCart() => Ok(await _service.GetCartAsync(GetUserId()));

    [HttpPost("cart")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
    {
        var res = await _service.AddToCartAsync(GetUserId(), dto);
        return res.Success ? Ok(new { message = res.Message }) : BadRequest(new { message = res.Message });
    }

    [HttpPut("cart")]
    public async Task<IActionResult> UpdateCartQuantity([FromBody] UpdateCartQuantityDto dto)
    {
        var res = await _service.UpdateCartItemQuantityAsync(GetUserId(), dto);
        return res.Success ? Ok(new { message = res.Message }) : BadRequest(new { message = res.Message });
    }

    [HttpDelete("cart/{productId:int}")]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        return await _service.RemoveFromCartAsync(GetUserId(), productId)
            ? Ok(new { message = "Товар удалён из корзины" })
            : NotFound(new { message = "Товар не найден в корзине" });
    }

    [HttpGet("favorites")]
    public async Task<IActionResult> GetFavorites() => Ok(await _service.GetFavoritesAsync(GetUserId()));

    [HttpPost("favorites/{productId:int}")]
    public async Task<IActionResult> AddToFavorites(int productId)
    {
        var res = await _service.AddToFavoritesAsync(GetUserId(), productId);
        return res.Success ? Ok(new { message = res.Message }) : BadRequest(new { message = res.Message });
    }

    [HttpDelete("favorites/{productId:int}")]
    public async Task<IActionResult> RemoveFromFavorites(int productId)
    {
        return await _service.RemoveFromFavoritesAsync(GetUserId(), productId)
            ? Ok(new { message = "Удалено из избранного" })
            : NotFound(new { message = "Товар не найден в избранном" });
    }

    [HttpPost("favorites/{productId:int}/move-to-cart")]
    public async Task<IActionResult> MoveFavoriteToCart(int productId)
    {
        var res = await _service.MoveFavoriteToCartAsync(GetUserId(), productId);
        return res.Success ? Ok(new { message = res.Message }) : BadRequest(new { message = res.Message });
    }
}
