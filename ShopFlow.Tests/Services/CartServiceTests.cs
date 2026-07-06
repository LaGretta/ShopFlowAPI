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

public class CartServiceTests
{
    private readonly Mock<ICartItemRepository> _cartRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IMapper> _mapper = new();

    private CartService CreateSut()
        => new(_cartRepo.Object, _uow.Object, _mapper.Object);

    [Fact]
    public async Task AddToCart_WhenItemExists_IncreasesQuantity()
    {
        var existing = new CartItem { Id = 1, UserId = 1, ProductId = 5, Quantity = 2 };
        _cartRepo.Setup(r => r.GetCartItemAsync(1, 5)).ReturnsAsync(existing);

        var sut = CreateSut();
        var dto = new AddToCartDto { ProductId = 5, Quantity = 3 };

        await sut.AddToCartAsync(dto, userId: 1);

        existing.Quantity.Should().Be(5);
        _cartRepo.Verify(r => r.Update(existing), Times.Once);
        _cartRepo.Verify(r => r.AddAsync(It.IsAny<CartItem>()), Times.Never); 
        _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
    [Fact]
    public async Task AddToCart_WhenItemNew_CreatesItem()
    {
        _cartRepo.Setup(r => r.GetCartItemAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((CartItem?)null);
        _mapper.Setup(m => m.Map<CartItem>(It.IsAny<AddToCartDto>()))
            .Returns(new CartItem { ProductId = 5, Quantity = 3 });

        var sut = CreateSut();
        var dto = new AddToCartDto { ProductId = 5, Quantity = 3 };

        await sut.AddToCartAsync(dto, userId: 1);

        _cartRepo.Verify(r => r.AddAsync(It.IsAny<CartItem>()), Times.Once);   
        _cartRepo.Verify(r => r.Update(It.IsAny<CartItem>()), Times.Never);
        _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RemoveItem_WhenNotFound_Throws()
    {
        _cartRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((CartItem?)null);

        var sut = CreateSut();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => sut.RemoveItemAsync(cartItemId: 99, userId: 1));
    }
}