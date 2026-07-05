using ShopFlow.Application.DTOs;

namespace ShopFlow.Application.Interfaces.Service;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto); 
}