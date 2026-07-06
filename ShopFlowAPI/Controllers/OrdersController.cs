using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces.Service;

namespace ShopFlowAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    
    [HttpPost("checkout")]
    public async Task<IActionResult> CheckoutAsync(CheckoutDto dto)
    {
        var userId = GetUserId();
        
        var check = await _orderService.CheckoutAsync(dto , userId);
        return Ok(check);
    }
    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrdersAsync()
    {
        var userId = GetUserId();
        var  myOrders = await _orderService.GetMyOrdersAsync(userId);
        return Ok(myOrders);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var userId = GetUserId();
        var myOrder = await _orderService.GetByIdAsync(id, userId);
        return Ok(myOrder);
    }
    [HttpPatch("{orderId}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        await _orderService.UpdateStatusAsync(orderId, dto);
        return NoContent();
    }
    [HttpPatch("{orderId}/cancel")]
    public async Task<IActionResult> CancelAsync(int orderId)
    {
        var userId = GetUserId();
        await _orderService.CancelAsync(orderId, userId);
        return NoContent();
    }
    private int GetUserId()
        => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}