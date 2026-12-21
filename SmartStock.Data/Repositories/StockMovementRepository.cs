
using Microsoft.EntityFrameworkCore;
using SmartStock.Data.Context;
using SmartStock.Entities.Models;

namespace SmartStock.Data.Repositories
{
    public class StockMovementRepository
    {
        private readonly SmartStockDbContext _context;

        public StockMovementRepository(SmartStockDbContext context)
        {
            _context = context;
        }

        public async Task<List<RecentStockMovementDto>> GetRecentMovementsAsync()
        {
            return await _context.StockMovements
                .AsNoTracking()
                .OrderByDescending(x => x.MovementDate)
                .Take(10)
                .Select(x => new RecentStockMovementDto
                {
                    ProductName = x.Product!.ProductName,
                    MovementType =
                        x.MovementType == "IN" ? "Giriş" :
                        x.MovementType == "OUT" ? "Çıkış" :
                        x.MovementType == "TRANSFER_IN" ? "Transfer Girişi" :
                        x.MovementType == "TRANSFER_OUT" ? "Transfer Çıkışı" :
                        x.MovementType == "ADJUSTMENT" ? "Stok Düzeltme" :
                        x.MovementType,
                    Quantity = x.Quantity,
                    WarehouseName = x.Warehouse!.WarehouseName,
                    MovementDate = x.MovementDate
                })
                .ToListAsync();
        }

        public async Task<List<StockMovementListDto>> GetAllMovementsAsync()
        {
            return await _context.StockMovements
                .AsNoTracking()
                .OrderByDescending(x => x.MovementDate)
                .Select(x => new StockMovementListDto
                {
                    MovementId = x.MovementId,
                    ProductName = x.Product!.ProductName,
                    WarehouseName = x.Warehouse!.WarehouseName,
                    MovementType =
                        x.MovementType == "IN" ? "Giriş" :
                        x.MovementType == "OUT" ? "Çıkış" :
                        x.MovementType == "TRANSFER_IN" ? "Transfer Girişi" :
                        x.MovementType == "TRANSFER_OUT" ? "Transfer Çıkışı" :
                        x.MovementType == "ADJUSTMENT" ? "Stok Düzeltme" :
                        x.MovementType,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    MovementDate = x.MovementDate,
                    ReferenceNumber = x.ReferenceNumber,
                    Description = x.Description,
                    CreatorName = x.Creator!.FullName
                })
                .ToListAsync();
        }

        public async Task<int> GetCurrentStockAsync(
            int productId,
            int warehouseId)
        {
            return await _context.StockMovements
                .Where(x =>
                    x.ProductId == productId &&
                    x.WarehouseId == warehouseId)
                .SumAsync(x =>
                    x.MovementType == "IN" ||
                    x.MovementType == "TRANSFER_IN"
                        ? x.Quantity
                        : x.MovementType == "OUT" ||
                          x.MovementType == "TRANSFER_OUT"
                            ? -x.Quantity
                            : 0);
        }

        // Tüm ürünlerin depo bazında stok durumunu getirir.
        public async Task<List<StockStatusDto>> GetStockStatusAsync()
        {
            var stockData = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .SelectMany(
                    p => _context.Warehouses
                        .Where(w => w.IsActive)
                        .Select(w => new
                        {
                            p.ProductId,
                            p.ProductCode,
                            p.ProductName,
                            w.WarehouseName,
                            p.MinimumStock,
                            CurrentStock = _context.StockMovements
                                .Where(m =>
                                    m.ProductId == p.ProductId &&
                                    m.WarehouseId == w.WarehouseId)
                                .Sum(m =>
                                    m.MovementType == "IN" ||
                                    m.MovementType == "TRANSFER_IN"
                                        ? m.Quantity
                                        : m.MovementType == "OUT" ||
                                          m.MovementType == "TRANSFER_OUT"
                                            ? -m.Quantity
                                            : 0)
                        }))
                .ToListAsync();

            return stockData.Select(x => new StockStatusDto
            {
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                WarehouseName = x.WarehouseName,
                CurrentStock = x.CurrentStock,
                MinimumStock = x.MinimumStock,
                Status = x.CurrentStock <= x.MinimumStock
                    ? "Kritik Stok"
                    : "Yeterli"
            }).ToList();
        }
    }
}
