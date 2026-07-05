using ShopFlow.Application.DTOs;

namespace ShopFlow.Application.Interfaces.Service;

public interface IOrderService
{
   Task<OrderResponseDto> CheckoutAsync(CheckoutDto dto, int userId); 
   Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId);
   Task<OrderResponseDto?> GetByIdAsync(int orderId, int userId);
   Task UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto);       
   Task CancelAsync(int orderId, int userId);
}
