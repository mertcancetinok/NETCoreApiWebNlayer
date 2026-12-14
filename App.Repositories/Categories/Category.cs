namespace App.Repositories.Categories;

using App.Repositories.Products;

public class Category : IAuditEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public List<Product>? Products { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
