using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Interfaces.Repository;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllCategories();
    Task CreateCategory(Category category);
}