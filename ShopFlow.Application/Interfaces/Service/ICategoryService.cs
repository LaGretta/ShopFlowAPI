using ShopFlow.Application.DTOs;

namespace ShopFlow.Application.Interfaces.Service;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto> CreateAsync(CreateCategoriesDto dto);
}