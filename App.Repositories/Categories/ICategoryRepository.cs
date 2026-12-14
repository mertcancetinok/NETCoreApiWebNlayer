namespace App.Repositories.Categories;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<Category?> GetByIdWithProductsAsync(int id);
    IQueryable<Category> GetAllWithProducts();
}
