using App.Repositories.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.Products
{
    public class ProductService(IProductRepository productRepository): IProductService
    {
        public Task<List<Product>> GetTopPriceProductsAsync(int count)
        {
            return productRepository.GetTopPriceProductsAsync(count);
        }
    }
}
