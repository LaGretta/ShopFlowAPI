using AutoMapper;
using FluentAssertions;
using Moq;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Application.Interfaces.Security;
using ShopFlow.Application.Services;
using ShopFlow.Domain.Entities;

namespace ShopFlow.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IAuthRepository> _userRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenGenerator> _tokenGen = new();
    

    private AuthService CreateSut()
        => new(_userRepo.Object,     
            _uow.Object,           
            _mapper.Object,        
            _tokenGen.Object,      
            _hasher.Object);
    
    [Fact]
    public async Task RegisterAsync_WhenEmailExists_Throws()
    {
        _userRepo.Setup(r => r.ExistsUserAsync(It.IsAny<string>()))
                 .ReturnsAsync(true);

        var sut = CreateSut();
        var dto = new RegisterDto { Email = "taken@test.com", Username = "sasha", Password = "123456" };

        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailFree_SavesAndReturnsToken()
    {
        _userRepo.Setup(r => r.ExistsUserAsync(It.IsAny<string>())).ReturnsAsync(false);
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
        _tokenGen.Setup(t => t.GenerateToken(It.IsAny<User>())).Returns("jwt-token");
        _mapper.Setup(m => m.Map<AuthResponseDto>(It.IsAny<User>()))
               .Returns(new AuthResponseDto());

        var sut = CreateSut();
        var dto = new RegisterDto { Email = "new@test.com", Username = "sasha", Password = "123456" };

        var result = await sut.RegisterAsync(dto);

        result.Token.Should().Be("jwt-token");
        _userRepo.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenWrongPassword_Throws()
    {
        _userRepo.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>()))
                 .ReturnsAsync(new User { Email = "a@test.com", PasswordHash = "hash" });
        _hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>()))
               .Returns(false); 

        var sut = CreateSut();
        var dto = new LoginDto { Email = "a@test.com", Password = "wrong" };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => sut.LoginAsync(dto));
    }
}