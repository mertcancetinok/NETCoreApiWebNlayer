using System.Net;
using App.Repositories;
using App.Repositories.Categories;
using App.Services.Categories.Create;
using App.Services.Categories.Update;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace App.Services.Categories;

public class CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMapper mapper) : ICategoryService
{
    public async Task<ServiceResult<List<CategoryDto>>> GetAllAsync()
    {
        var categories = await categoryRepository.GetAll().ToListAsync();
        var categoryDtos = mapper.Map<List<CategoryDto>>(categories);
        return ServiceResult<List<CategoryDto>>.Success(categoryDtos);
    }

    public async Task<ServiceResult<CategoryWithProductsDto>> GetByIdWithProductsAsync(int id)
    {
        var category = await categoryRepository.GetByIdWithProductsAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryWithProductsDto>.Fail("Category not found", HttpStatusCode.NotFound);
        }

        var categoryDto = mapper.Map<CategoryWithProductsDto>(category);
        return ServiceResult<CategoryWithProductsDto>.Success(categoryDto);
    }

    public async Task<ServiceResult<List<CategoryWithProductsDto>>> GetAllWithProductsAsync()
    {
        var categories = await categoryRepository.GetAllWithProducts().ToListAsync();

        var categoryDtos = mapper.Map<List<CategoryWithProductsDto>>(categories);
        return ServiceResult<List<CategoryWithProductsDto>>.Success(categoryDtos);
    }

    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.Fail("Category not found", HttpStatusCode.NotFound);
        }

        var categoryDto = mapper.Map<CategoryDto>(category);
        return ServiceResult<CategoryDto>.Success(categoryDto);
    }

    public async Task<ServiceResult<CreateCategoryResponse>> CreateAsync(CreateCategoryRequest request)
    {
        var isCategoryExist = await categoryRepository.Where(x => x.Name == request.Name).AnyAsync();
        if (isCategoryExist)
        {
            return ServiceResult<CreateCategoryResponse>.Fail($"Category with name {request.Name} already exists", HttpStatusCode.Conflict);
        }

        var newCategory = mapper.Map<Category>(request);

        await categoryRepository.AddAsync(newCategory);
        await unitOfWork.SaveChangesAsync();
        return ServiceResult<CreateCategoryResponse>.SuccessAsCreated(new CreateCategoryResponse(newCategory.Id), $"/api/categories/{newCategory.Id}");
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult.Fail("Category not found", HttpStatusCode.NotFound);
        }

        var isCategoryExist = await categoryRepository.Where(x => x.Name == request.Name && x.Id != category.Id).AnyAsync();
        if (isCategoryExist)
        {
            return ServiceResult.Fail($"Category with name {request.Name} already exists", HttpStatusCode.Conflict);
        }

        category = mapper.Map(request, category);
        categoryRepository.Update(category);
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult.Fail("Category not found", HttpStatusCode.NotFound);
        }

        categoryRepository.Delete(category);
        await unitOfWork.SaveChangesAsync();
        return ServiceResult.Success(HttpStatusCode.NoContent);
    }
}
