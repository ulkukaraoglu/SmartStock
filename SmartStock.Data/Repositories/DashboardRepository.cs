
using Microsoft.EntityFrameworkCore;
using SmartStock.Data.Context;
using SmartStock.Entities.Models;

namespace SmartStock.Data.Repositories
{
    public class DashboardRepository
    {
        private readonly SmartStockDbContext _context;

        public DashboardRepository(SmartStockDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var stats = new DashboardStatsDto();

            stats.TotalProducts = await _context.Products
                .CountAsync(x => x.IsActive);

            stats.TotalWarehouses = await _context.Warehouses
                .CountAsync(x => x.IsActive);

            stats.TotalSuppliers = await _context.Suppliers
                .CountAsync(x => x.IsActive);

            // Stok hareketlerinden mevcut miktarları hesapla.
            var movementTotals = await _context.StockMovements
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    CurrentStock = g.Sum(x =>
                        x.MovementType == "IN" ||
                        x.MovementType == "TRANSFER_IN"
                            ? x.Quantity
                            : x.MovementType == "OUT" ||
                              x.MovementType == "TRANSFER_OUT"
                                ? -x.Quantity
                                : 0)
                })
                .ToDictionaryAsync(x => x.ProductId, x => x.CurrentStock);

            var products = await _context.Products
                .Where(x => x.IsActive)
                .Select(x => new
                {
                    x.ProductId,
                    x.MinimumStock
                })
                .ToListAsync();

            stats.CriticalStockCount = products.Count(product =>
            {
                movementTotals.TryGetValue(
                    product.ProductId,
                    out int currentStock);

                return currentStock <= product.MinimumStock;
            });

            return stats;
        }
    }
}
