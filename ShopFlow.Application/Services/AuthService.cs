using AutoMapper;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Application.Interfaces.Security;
using ShopFlow.Application.Interfaces.Service;
using ShopFlow.Domain.Entities;
using ShopFlow.Domain.Enums;

namespace ShopFlow.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;

    public AuthService(IAuthRepository authRepository
        , IUnitOfWork unitOfWork
        , IMapper mapper
        , ITokenGenerator tokenGenerator
        , IPasswordHasher passwordHasher)
    {
        _authRepository = authRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tokenGenerator = tokenGenerator;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await _authRepository.ExistsUserAsync(dto.Email))
            throw new InvalidOperationException("Email already exists");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = Role.Customer,
            CreatedAt = DateTime.UtcNow
        };

        await _authRepository.AddUserAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var response = _mapper.Map<AuthResponseDto>(user);
        response.Token = _tokenGenerator.GenerateToken(user);
        return response;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var find = await _authRepository.GetUserByEmailAsync(dto.Email);
        if (find == null || !_passwordHasher.Verify(dto.Password, find.PasswordHash))
            throw new UnauthorizedAccessException("Email or password is incorrect");
        
        var response = _mapper.Map<AuthResponseDto>(find);
        response.Token = _tokenGenerator.GenerateToken(find);
        return response;
    }
}
















