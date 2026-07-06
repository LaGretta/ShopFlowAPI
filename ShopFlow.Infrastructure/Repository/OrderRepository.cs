using Microsoft.EntityFrameworkCore;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Domain.Entities;
using ShopFlow.Infrastructure.Data;

namespace ShopFlow.Infrastructure.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;

    public OrderRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Order order)
    {
         await  _dbContext.Orders.AddAsync(order);
    }

    public async Task<List<Order>> GetMyOrdersAsync(int userId)
    {
        return await _dbContext.Orders
            .Where(o => o.UserId == userId)
            .ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int orderId, int userId)
    {
        var get = await _dbContext.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        return get;
    }

    public async Task<Order?> GetByIdForUpdateAsync(int orderId)
    {
        var get = await _dbContext.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId);
        return get;
    }
}