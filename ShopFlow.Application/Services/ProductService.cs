using AutoMapper;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Application.Interfaces.Service;
using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IProductRepository productRepository
        , IMapper mapper
        , IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<ProductResponseDto>> GetPagedAsync(int pageNumber, int pageSize, int? categoryId, string? search)
    {
        var (items, totalCount) = await _productRepository.GetProductsAsync(pageNumber, pageSize, categoryId, search);

        var mappedItems = _mapper.Map<List<ProductResponseDto>>(items);  

        return new PagedResultDto<ProductResponseDto>
        {
            Items = mappedItems,
            Page = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProductResponseDto> GetByIdAsync(int id)
    {
        var get = await _productRepository.GetProductByIdAsync(id);
        if(get == null)
            throw new KeyNotFoundException("Product not found");
        
        return _mapper.Map<ProductResponseDto>(get);
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
         var map  = _mapper.Map<Product>(dto);
         
         await _productRepository.CreateAsync(map);
         await _unitOfWork.SaveChangesAsync();
         return _mapper.Map<ProductResponseDto>(map);
    }

    public async Task<ProductResponseDto> UpdateAsync(int id, UpdateProductDto dto)
    {
         var find = await _productRepository.GetProductByIdAsync(id);
         if(find == null)
             throw new Exception("Product not found");
         
         _mapper.Map(dto, find);
         await _unitOfWork.SaveChangesAsync();
         return _mapper.Map<ProductResponseDto>(find);
    }

    public async Task DeleteAsync(int id)
    {
         var find = await _productRepository.GetProductByIdAsync(id);
         if(find == null)
             throw new Exception("Product not found");
         _productRepository.DeleteProductAsyncAdm(find);
         await _unitOfWork.SaveChangesAsync();
    }
}