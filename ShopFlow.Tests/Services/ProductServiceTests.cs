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

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private ProductService CreateSut()
        => new(_productRepo.Object, _mapper.Object, _uow.Object);

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_Throws()
    {
        _productRepo.Setup(r => r.GetProductByIdAsync(It.IsAny<int>()))
                    .ReturnsAsync((Product?)null);

        var sut = CreateSut();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByIdAsync(99));
    }
    [Fact]
    public async Task CreateAsync_SavesAndReturnsProduct()
    {
        _mapper.Setup(m => m.Map<Product>(It.IsAny<CreateProductDto>()))
            .Returns(new Product { Name = "Phone", Price = 500 });
        _mapper.Setup(m => m.Map<ProductResponseDto>(It.IsAny<Product>()))
            .Returns(new ProductResponseDto { Name = "Phone" });

        var sut = CreateSut();
        var dto = new CreateProductDto { Name = "Phone", Price = 500, StockQuantity = 10, CategoryId = 1 };

        var result = await sut.CreateAsync(dto);

        result.Name.Should().Be("Phone");
        _productRepo.Verify(r => r.CreateAsync(It.IsAny<Product>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
    [Fact]
    public async Task GetPagedAsync_ReturnsPagedResult()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Phone" },
            new() { Id = 2, Name = "Laptop" }
        };
        _productRepo.Setup(r => r.GetProductsAsync(1, 10, null, null))
                    .ReturnsAsync((products, 2));   
        _mapper.Setup(m => m.Map<List<ProductResponseDto>>(It.IsAny<List<Product>>()))
               .Returns(new List<ProductResponseDto>
               {
                   new() { Id = 1, Name = "Phone" },
                   new() { Id = 2, Name = "Laptop" }
               });
        var sut = CreateSut();
        var result = await sut.GetPagedAsync(1, 10, null, null);

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.Page.Should().Be(1);
    }
}