using Microsoft.EntityFrameworkCore;

namespace App.Repositories.Categories;

public class CategoryRepository(AppDbContext context) : GenericRepository<Category>(context), ICategoryRepository
{
    public Task<Category?> GetByIdWithProductsAsync(int id)
    {
        return Context.Categories.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);
    }

    public IQueryable<Category> GetAllWithProducts()
    {
        return Context.Categories.Include(x => x.Products).AsQueryable();
    }
}
