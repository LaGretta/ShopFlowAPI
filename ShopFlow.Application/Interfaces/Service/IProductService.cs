using ShopFlow.Application.DTOs;

namespace ShopFlow.Application.Interfaces.Service;

public interface IProductService
{
    Task<PagedResultDto<ProductResponseDto>> GetPagedAsync(int pageNumber, int pageSize, int? categoryId, string? search);
    Task<ProductResponseDto> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
    Task<ProductResponseDto> UpdateAsync(int id, UpdateProductDto dto);
    Task DeleteAsync(int id);
}