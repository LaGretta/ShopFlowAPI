using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Interfaces.Repository;

public interface ICartItemRepository
{
    Task<List<CartItem>> GetMyCartItemsAsync(int userId);
    Task<CartItem?> GetCartItemAsync(int userId, int productId);   
    Task<CartItem?> GetByIdAsync(int id, int userId);              
    Task AddAsync(CartItem cartItem);
    void Update(CartItem cartItem);
    void Delete(CartItem cartItem);
    Task ClearCartAsync(int userId);
}