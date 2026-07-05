using ShopFlow.Domain.Enums;

namespace ShopFlow.Application.DTOs;

public class CheckoutDto
{
    public string PaymentMethod { get; set; } = string.Empty;  
}
public class OrderResponseDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
public class OrderItemDto
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
public class UpdateOrderStatusDto
{
    public OrderStatus Status { get; set; }
}