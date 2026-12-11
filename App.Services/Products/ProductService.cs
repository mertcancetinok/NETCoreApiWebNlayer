using App.Repositories;
using App.Repositories.Categories;
using App.Repositories.Products;
using App.Services.Products.Create;
using App.Services.Products.Update;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Net;
using App.Services.Products.UpdateStock;

namespace App.Services.Products
{
    public class ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMapper mapper) : IProductService
    {
        public async Task<ServiceResult<List<ProductDto>>> GetAllAsync()
        {
            var products = await productRepository.GetAll().ToListAsync();
            var productDtos = mapper.Map<List<ProductDto>>(products);
            return ServiceResult<List<ProductDto>>.Success(productDtos);
        }

        public async Task<ServiceResult<List<ProductDto>>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var products = await productRepository.GetAll()
                                .Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .ToListAsync();

            #region manuel mapping
            //var productDtos = products.Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock)).ToList();
            #endregion

            var productDtos = mapper.Map<List<ProductDto>>(products);

            return ServiceResult<List<ProductDto>>.Success(productDtos);
        }
        public async Task<ServiceResult<List<ProductDto>>> GetTopPriceProductsAsync(int count)
        {
            var products = await productRepository.GetTopPriceProductsAsync(count);
            var productDtos = mapper.Map<List<ProductDto>>(products);
            return ServiceResult<List<ProductDto>>.Success(productDtos);
        }

        public async Task<ServiceResult<ProductDto?>> GetByIdAsync(int id)
        {
            var product = await productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return ServiceResult<ProductDto?>.Fail($"Product with id {id} not found", HttpStatusCode.NotFound);
            }

            var productDto = mapper.Map<ProductDto>(product);
            return ServiceResult<ProductDto?>.Success(productDto);

        }

        public async Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest request)
        {
            var isProductNameExist = await productRepository.Where(x => x.Name == request.Name).AnyAsync();

            if (isProductNameExist) return ServiceResult<CreateProductResponse>.Fail($"Product with name {request.Name} already exists", HttpStatusCode.Conflict);

            var categoryExists = await categoryRepository.Where(x => x.Id == request.CategoryId).AnyAsync();
            if (!categoryExists)
            {
                return ServiceResult<CreateProductResponse>.Fail($"Category with id {request.CategoryId} not found", HttpStatusCode.NotFound);
            }

            var product = mapper.Map<Product>(request);

            await productRepository.AddAsync(product);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult<CreateProductResponse>.SuccessAsCreated(new CreateProductResponse(product.Id), $"/api/products/{product.Id}");
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateProductRequest request)
        {
            var product = await productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return ServiceResult.Fail($"Product with id {id} not found", HttpStatusCode.NotFound);
            }

            var isProductNameExist = await productRepository.Where(x => x.Name == request.Name && x.Id != product.Id).AnyAsync();

            if (isProductNameExist) return ServiceResult.Fail($"Product with name {request.Name} already exists", HttpStatusCode.Conflict);

            var categoryExists = await categoryRepository.Where(x => x.Id == request.CategoryId).AnyAsync();
            if (!categoryExists)
            {
                return ServiceResult.Fail($"Category with id {request.CategoryId} not found", HttpStatusCode.NotFound);
            }

            mapper.Map(request, product);

            productRepository.Update(product);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> UpdateStockAsync(UpdateProductStockRequest request)
        {
            var product = await productRepository.GetByIdAsync(request.ProductId);
            if (product is null)
            {
                return ServiceResult.Fail($"Product with id {request.ProductId} not found", HttpStatusCode.NotFound);
            }

            product.Stock = request.NewStock;

            productRepository.Update(product);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return ServiceResult.Fail($"Product with id {id} not found", HttpStatusCode.NotFound);
            }
            productRepository.Delete(product);
            await unitOfWork.SaveChangesAsync();
            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

    }
}
