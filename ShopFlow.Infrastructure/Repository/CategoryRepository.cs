using Microsoft.EntityFrameworkCore;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Domain.Entities;
using ShopFlow.Infrastructure.Data;

namespace ShopFlow.Infrastructure.Repository;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _dbContext;

    public CategoryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Category>> GetAllCategories()
        =>  await _dbContext.Categories.ToListAsync();
   

    public async Task CreateCategory(Category category)
        => await _dbContext.Categories.AddAsync(category);
    
}