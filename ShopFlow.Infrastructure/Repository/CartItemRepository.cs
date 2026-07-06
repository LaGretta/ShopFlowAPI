using Microsoft.EntityFrameworkCore;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Domain.Entities;
using ShopFlow.Infrastructure.Data;

namespace ShopFlow.Infrastructure.Repository;

public class CartItemRepository : ICartItemRepository
{
    private readonly AppDbContext _dbContext;

    public CartItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<CartItem>> GetMyCartItemsAsync(int userId)
    {
        return await _dbContext.CartItems
            .Where(c => c.UserId == userId)     
            .Include(c => c.Product)              
            .AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<CartItem?> GetCartItemAsync(int userId, int productId)
    {
        var find = await _dbContext.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);
            
        return find;
    }

    public async Task<CartItem?> GetByIdAsync(int id, int userId)
    {
         var find = await  _dbContext.CartItems
             .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == id);
         return find;
    }

    public async Task AddAsync(CartItem cartItem)
    {
         await _dbContext.CartItems.AddAsync(cartItem);
    }

    public  void Update(CartItem cartItem)
    {
         _dbContext.CartItems.Update(cartItem);
    }

    public void Delete(CartItem cartItem)
    {
        _dbContext.CartItems.Remove(cartItem);
    }

    public async Task ClearCartAsync(int userId)
    {
        var items = await _dbContext.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();
        _dbContext.CartItems.RemoveRange(items);
    }
}