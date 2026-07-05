using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Interfaces.Security;

public interface ITokenGenerator
{
    string GenerateToken(User user);
}