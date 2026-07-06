using AutoMapper;
using FluentAssertions;
using Moq;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Application.Services;
using ShopFlow.Domain.Entities;
using Xunit;

namespace ShopFlow.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepo = new();
    private readonly Mock<ICartItemRepository> _cartRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IMapper> _mapper = new();

    private OrderService CreateSut()
        => new(_orderRepo.Object,    
            _uow.Object,       
            _mapper.Object,       
            _cartRepo.Object); 

    private static List<CartItem> CartWith(int stock, int qty, decimal price)
        => new()
        {
            new CartItem
            {
                ProductId = 1,
                Quantity = qty,
                Product = new Product { Id = 1, Name = "Phone", Price = price, StockQuantity = stock }
            }
        };

    [Fact]
    public async Task Checkout_WhenCartEmpty_Throws()
    {
        _cartRepo.Setup(r => r.GetMyCartItemsAsync(It.IsAny<int>()))
            .ReturnsAsync(new List<CartItem>());   

        var sut = CreateSut();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.CheckoutAsync(new CheckoutDto { PaymentMethod = "Card" }, userId: 1));
    }

    [Fact]
    public async Task Checkout_WhenEnoughStock_DeductsStockAndSaves()
    {
        var cart = CartWith(stock: 10, qty: 3, price: 100);
        _cartRepo.Setup(r => r.GetMyCartItemsAsync(It.IsAny<int>())).ReturnsAsync(cart);
        _mapper.Setup(m => m.Map<OrderResponseDto>(It.IsAny<Order>()))
            .Returns(new OrderResponseDto());

        var sut = CreateSut();

        await sut.CheckoutAsync(new CheckoutDto { PaymentMethod = "Card" }, userId: 1);

        cart[0].Product.StockQuantity.Should().Be(7);
        _orderRepo.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        _uow.Verify(u => u.CommitTransactionAsync(), Times.Once);
    }
}