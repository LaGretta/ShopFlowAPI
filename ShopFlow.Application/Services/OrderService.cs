using AutoMapper;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Application.Interfaces.Service;
using ShopFlow.Domain.Entities;
using ShopFlow.Domain.Enums;

namespace ShopFlow.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICartItemRepository _cartItemRepository;

    public OrderService(IOrderRepository orderRepository
        , IUnitOfWork unitOfWork
        , IMapper mapper
        , ICartItemRepository cartItemRepository)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cartItemRepository = cartItemRepository;
    }

  public async Task<OrderResponseDto> CheckoutAsync(CheckoutDto dto, int userId)
{
    var cartItems = await _cartItemRepository.GetMyCartItemsAsync(userId);

    if (cartItems.Count == 0)
        throw new InvalidOperationException("Cart is empty");

    foreach (var item in cartItems)
    {
        if (item.Product.StockQuantity < item.Quantity)
            throw new InvalidOperationException(
                $"Not enough stock for {item.Product.Name}. " +
                $"Available: {item.Product.StockQuantity}, requested: {item.Quantity}");
    }

    await _unitOfWork.BeginTransactionAsync();
    try
    {
        var orderItems = new List<OrderItem>();
        decimal total = 0;

        foreach (var item in cartItems)
        {
            var lineTotal = item.Product.Price * item.Quantity;
            total += lineTotal;

            orderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price   
            });

            item.Product.StockQuantity -= item.Quantity;
        }

        var order = new Order
        {
            OrderNumber = $"ORD-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            UserId = userId,
            Status = OrderStatus.Pending,
            TotalAmount = total,
            CreatedAt = DateTime.UtcNow,
            Items = orderItems
        };

        await _orderRepository.AddAsync(order);

        order.Payment = new Payment
        {
            Amount = total,
            Status = PaymentStatus.Pending,
            Method = dto.PaymentMethod,
            CreatedAt = DateTime.UtcNow
        };

        await _cartItemRepository.ClearCartAsync(userId);

        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitTransactionAsync();

        return _mapper.Map<OrderResponseDto>(order);
    }
    catch
    {
        await _unitOfWork.RollbackTransactionAsync();
        throw;
    }
}
    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId)
    {
        var find = await _orderRepository.GetMyOrdersAsync(userId);
        if (find == null)
            throw new Exception("Order not found");
        return _mapper.Map<List<OrderResponseDto>>(find);
    }

    public async Task<OrderResponseDto?> GetByIdAsync(int orderId, int userId)
    {
         var findbyid = await  _orderRepository.GetByIdAsync(orderId, userId);
         if (findbyid == null)
             throw new Exception("Order not found");
         return _mapper.Map<OrderResponseDto>(findbyid);
    }

    public async Task UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var order = await _orderRepository.GetByIdForUpdateAsync(orderId);
        if (order is null)
            throw new KeyNotFoundException("Order not found");

        order.Status = dto.Status;
        await _unitOfWork.SaveChangesAsync();
    }
    public async Task CancelAsync(int orderId, int userId)
    {
        var order = await _orderRepository.GetByIdForUpdateAsync(orderId);
        if (order is null)
            throw new KeyNotFoundException("Order not found");

        if (order.UserId != userId)
            throw new UnauthorizedAccessException("This is not your order");
        if (order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order is already cancelled");
        if (order.Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Delivered order cannot be cancelled");

        foreach (var item in order.Items)
        {
            item.Product.StockQuantity += item.Quantity;
        }
        order.Status = OrderStatus.Cancelled;
        await _unitOfWork.SaveChangesAsync();
    }
}