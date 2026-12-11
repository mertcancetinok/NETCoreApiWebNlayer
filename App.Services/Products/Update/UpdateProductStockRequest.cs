using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.Products.Update;

public record UpdateProductStockRequest(int ProductId, int NewStock);

