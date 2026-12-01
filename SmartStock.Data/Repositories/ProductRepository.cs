
using Microsoft.EntityFrameworkCore;
using SmartStock.Data.Context;
using SmartStock.Entities.Models;

namespace SmartStock.Data.Repositories
{
    public class ProductRepository
    {
        private readonly SmartStockDbContext _context;

        public ProductRepository(SmartStockDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductListDto>> GetAllProductsAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.ProductName)
                .Select(p => new ProductListDto
                {
                    ProductId = p.ProductId,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CategoryName = p.Category != null
                        ? p.Category.CategoryName
                        : "Kategorisiz",
                    Unit = p.Unit,
                    PurchasePrice = p.PurchasePrice,
                    SalePrice = p.SalePrice,
                    MinimumStock = p.MinimumStock,
                    Status = p.IsActive ? "Aktif" : "Pasif"
                })
                .ToListAsync();
        }
    }
}
