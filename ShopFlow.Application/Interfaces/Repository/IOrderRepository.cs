using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Interfaces.Repository;

public interface IOrderRepository
{
    Task AddAsync(Order order);                            
    Task<List<Order>> GetMyOrdersAsync(int userId);        
    Task<Order?> GetByIdAsync(int orderId, int userId);    
    Task<Order?> GetByIdForUpdateAsync(int orderId);       
}