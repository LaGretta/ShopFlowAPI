using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Interfaces.Repository;

public interface IAuthRepository
{
     Task<User?> GetUserByEmailAsync(string email);
     Task<bool> ExistsUserAsync(string email);
     Task AddUserAsync(User user);
}