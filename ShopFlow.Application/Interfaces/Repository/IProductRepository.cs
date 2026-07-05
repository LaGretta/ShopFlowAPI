using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Interfaces.Repository;

public interface IProductRepository
{
    Task<(List<Product> Items, int TotalCount)> GetProductsAsync(int pageNumber, int pageSize ,int? categoryId,string? search);
    Task<Product?> GetProductByIdAsync(int id);       
    Task CreateAsync(Product product);
    void UpdateProductAsyncAdm(Product product);
    void DeleteProductAsyncAdm(Product product);
}