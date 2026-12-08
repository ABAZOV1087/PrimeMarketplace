using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Models;
using PrimeMarketplace.Api.Services;

namespace PrimeMarketplace.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderAndCartService _service;

    public OrdersController(IOrderAndCartService service)
    {
        _service = service;
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var res = await _service.CreateOrderAsync(GetUserId(), dto);
        if (!res.Success) return BadRequest(new { message = res.Message });
        return Ok(new { message = res.Message, orderId = res.OrderId });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders([FromQuery] bool sortAsc = false)
    {
        return Ok(await _service.GetMyOrdersAsync(GetUserId(), sortAsc));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        return Ok(await _service.GetAllOrdersAsync());
    }

    [HttpPatch("{orderId:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int orderId, [FromQuery] OrderStatus status)
    {
        if (!await _service.UpdateOrderStatusAsync(orderId, status))
            return NotFound(new { message = "Заказ не найден" });

        return Ok(new { message = "Статус заказа обновлён" });
    }
}
