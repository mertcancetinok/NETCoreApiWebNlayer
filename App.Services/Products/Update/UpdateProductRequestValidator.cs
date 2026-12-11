using App.Repositories.Products;
using App.Services.Products.Update;
using FluentValidation;

namespace App.Services.Products.Update
{
    public class UpdateProductRequestValidator:AbstractValidator<UpdateProductRequest>
    {
        //private readonly IProductRepository _productRepository;
        public UpdateProductRequestValidator(IProductRepository productRepository)
        {
            //_productRepository = productRepository;
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .Length(3, 10).WithMessage("Product name must be between 3 and 10 characters.");
                //.Must(MustUniqueProductName).WithMessage("Product name must be unique.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Product price must be greater than 0.");

            RuleFor(x => x.Stock)
                .InclusiveBetween(0, 100).WithMessage("Product stock must be between 0 and 100.");
        }

        // A way sync validation
        //private bool MustUniqueProductName(string name) => !_productRepository.Where(x => x.Name == name).Any();
    }
}
