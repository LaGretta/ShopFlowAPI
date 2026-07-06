using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces.Service;

namespace ShopFlowAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyCartAsync()
    {
        var userId = GetUserId();
        var get = await _cartService.GetCartItem(userId);
        return Ok(get);
    }
    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(AddToCartDto dto)
    {
        await _cartService.AddToCartAsync(dto, GetUserId());
        return NoContent();
    }
    [HttpPut("items/{id}")]
    public async Task<IActionResult> UpdateItem(int id, UpdateCartItemDto dto)
    {
        await _cartService.UpdateItemAsync(id, dto, GetUserId());
        return NoContent();
    }
    [HttpDelete("items/{id}")]
    public async Task<IActionResult> RemoveItem(int id)
    {
        await _cartService.RemoveItemAsync(id, GetUserId());
        return NoContent();
    }

    
    
    private int GetUserId()
        => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}