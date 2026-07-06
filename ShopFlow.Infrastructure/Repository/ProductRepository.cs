using Microsoft.EntityFrameworkCore;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Domain.Entities;
using ShopFlow.Infrastructure.Data;

namespace ShopFlow.Infrastructure.Repository;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(List<Product> Items, int TotalCount)> GetProductsAsync(int pageNumber, int pageSize, int? categoryId, string? search)
    {
        var query = _dbContext.Products
            .Include(p => p.Category)       
            .Where(p => p.IsActive)          
            .AsNoTracking();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));
        var count = await query.CountAsync();

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, count);
    }
    public async Task<Product?> GetProductByIdAsync(int id)
    {
         var find = await _dbContext.Products.FindAsync(id);
         return find;
    }

    public async Task CreateAsync(Product product)
    {
         await _dbContext.Products.AddAsync(product);
    }

    public void UpdateProductAsyncAdm(Product product)
    {
        _dbContext.Products.Update(product);
    }

    public void DeleteProductAsyncAdm(Product product)
    {
         _dbContext.Products.Remove(product);
    }
}