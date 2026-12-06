using App.Repositories.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.Products
{
    public class ProductService(IProductRepository productRepository): IProductService
    {
    }
}
