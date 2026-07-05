using AutoMapper;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Application.Interfaces.Service;
using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Services;

public class CartService : ICartService
{
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly  IMapper _mapper;

    public CartService(ICartItemRepository cartItemRepository
        , IUnitOfWork unitOfWork
        , IMapper mapper)
    {
        _cartItemRepository = cartItemRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<CartItemResponseDto>> GetCartItem(int userId)
    {
        var find = await _cartItemRepository.GetMyCartItemsAsync(userId);
        return _mapper.Map<List<CartItemResponseDto>>(find);
    }
    public async Task AddToCartAsync(AddToCartDto dto, int userId)
    {
        var existing = await _cartItemRepository.GetCartItemAsync(userId, dto.ProductId);

        if (existing is not null)
        {
            existing.Quantity += dto.Quantity;
            _cartItemRepository.Update(existing);
        }
        else
        {
            var cartItem = _mapper.Map<CartItem>(dto);
            cartItem.UserId = userId;
            await _cartItemRepository.AddAsync(cartItem);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateItemAsync(int cartItemId, UpdateCartItemDto dto, int userId)
    {
        var item = await _cartItemRepository.GetByIdAsync(cartItemId, userId);
        if (item is null)
            throw new KeyNotFoundException("Cart item not found");

        item.Quantity = dto.Quantity;
        
        _cartItemRepository.Update(item);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(int cartItemId, int userId)
    {
        var find = await _cartItemRepository.GetByIdAsync(cartItemId , userId);
        if(find == null)
            throw new KeyNotFoundException("Cart item not found");
        _cartItemRepository.Delete(find);
        await _unitOfWork.SaveChangesAsync();
    }
}