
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
                    ProductName = x.Product.ProductName,
                    MovementType = x.MovementType,
                    Quantity = x.Quantity,
                    WarehouseName = x.Warehouse.WarehouseName,
                    MovementDate = x.MovementDate
                })
                .ToListAsync();
        }
    }
}
