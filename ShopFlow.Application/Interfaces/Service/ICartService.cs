using ShopFlow.Application.DTOs;

namespace ShopFlow.Application.Interfaces.Service;

public interface ICartService
{
    Task<List<CartItemResponseDto>>  GetCartItem(int userId);
    Task AddToCartAsync(AddToCartDto dto , int  userId);
    Task UpdateItemAsync(int cartItemId, UpdateCartItemDto dto, int userId);
    Task RemoveItemAsync(int cartItemId, int userId);
}