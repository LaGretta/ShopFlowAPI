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

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _categoryRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IMapper> _mapper = new();

    private CategoryService CreateSut()
        => new(_categoryRepo.Object, _uow.Object, _mapper.Object);

    [Fact]
    public async Task GetAllAsync_ReturnsMappedCategories()
    {
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Electronics" },
            new() { Id = 2, Name = "Books" }
        };
        _categoryRepo.Setup(r => r.GetAllCategories()).ReturnsAsync(categories);
        _mapper.Setup(m => m.Map<List<CategoryResponseDto>>(It.IsAny<List<Category>>()))
               .Returns(new List<CategoryResponseDto>
               {
                   new() { Id = 1, Name = "Electronics" },
                   new() { Id = 2, Name = "Books" }
               });

        var sut = CreateSut();

        var result = await sut.GetAllAsync();

        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Electronics");
    }

    [Fact]
    public async Task CreateAsync_SavesAndReturnsCategory()
    {
        _mapper.Setup(m => m.Map<Category>(It.IsAny<CreateCategoriesDto>()))
               .Returns(new Category { Name = "Toys" });
        _mapper.Setup(m => m.Map<CategoryResponseDto>(It.IsAny<Category>()))
               .Returns(new CategoryResponseDto { Name = "Toys" });

        var sut = CreateSut();
        var dto = new CreateCategoriesDto { Name = "Toys" };

        var result = await sut.CreateAsync(dto);

        result.Name.Should().Be("Toys");
        _categoryRepo.Verify(r => r.CreateCategory(It.IsAny<Category>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}