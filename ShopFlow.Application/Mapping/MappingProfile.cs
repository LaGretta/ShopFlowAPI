using AutoMapper;
using ShopFlow.Application.DTOs;
using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User , AuthResponseDto>();

        CreateMap<AddToCartDto, CartItem>();
        CreateMap<CartItem, CartItemResponseDto>()
            .ForMember(dest => dest.ProductName,
                opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductPrice,
                opt => opt.MapFrom(src => src.Product.Price))
            .ForMember(dest => dest.LineTotal,
                opt => opt.MapFrom(src => src.Product.Price * src.Quantity));
        
        CreateMap<CreateCategoriesDto , Category>();
        CreateMap<Category, CategoryResponseDto>();
        
        CreateMap<Product, ProductResponseDto>()
            .ForMember(dest => dest.CategoryName,
                opt => opt.MapFrom(src => src.Category.Name));
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
        
        CreateMap<Order, OrderResponseDto>();
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName,
                opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.LineTotal,
                opt => opt.MapFrom(src => src.UnitPrice * src.Quantity));
        
    }
}