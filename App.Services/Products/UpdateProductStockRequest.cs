using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.Products;

public record UpdateProductStockRequest(int ProductId, int NewStock);

