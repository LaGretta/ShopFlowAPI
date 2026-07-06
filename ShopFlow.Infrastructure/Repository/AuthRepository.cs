using Microsoft.EntityFrameworkCore;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Domain.Entities;
using ShopFlow.Infrastructure.Data;

namespace ShopFlow.Infrastructure.Repository;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _dbContext;

    public AuthRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
         var find = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
         return find;
    }

    public async Task<bool> ExistsUserAsync(string email)
    {
         var find = await _dbContext.Users.AnyAsync(x => x.Email == email);
         return find;
    }
    public async Task AddUserAsync(User user)
    {
         await _dbContext.Users.AddAsync(user);
    }
}