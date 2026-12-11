using App.Services.Categories.Create;
using App.Services.Categories.Update;
namespace App.Services.Categories;

public interface ICategoryService
{
    Task<ServiceResult<List<CategoryDto>>> GetAllAsync();
    Task<ServiceResult<CategoryWithProductsDto>> GetByIdWithProductsAsync(int id);
    Task<ServiceResult<List<CategoryWithProductsDto>>> GetAllWithProductsAsync();
    Task<ServiceResult<CategoryDto>> GetByIdAsync(int id);
    Task<ServiceResult<CreateCategoryResponse>> CreateAsync(CreateCategoryRequest request);
    Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request);
    Task<ServiceResult> DeleteAsync(int id);
}
