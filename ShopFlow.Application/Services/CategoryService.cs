using AutoMapper;
using ShopFlow.Application.DTOs;
using ShopFlow.Application.Interfaces;
using ShopFlow.Application.Interfaces.Repository;
using ShopFlow.Application.Interfaces.Service;
using ShopFlow.Domain.Entities;

namespace ShopFlow.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var  find = await _categoryRepository.GetAllCategories();
        if(find == null)
            throw new Exception("Category not found");
        return _mapper.Map<List<CategoryResponseDto>>(find);
    }
    public async Task<CategoryResponseDto> CreateAsync(CreateCategoriesDto dto)
    {
        var map =  _mapper.Map<Category>(dto);
         await _categoryRepository.CreateCategory(map);
         await _unitOfWork.SaveChangesAsync();
         return _mapper.Map<CategoryResponseDto>(map);
    }
}