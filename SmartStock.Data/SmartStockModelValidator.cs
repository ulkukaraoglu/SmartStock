
using Microsoft.EntityFrameworkCore;
using SmartStock.Data.Context;

namespace SmartStock.Data
{
    public static class SmartStockModelValidator
    {
        public static List<string> ValidateTables(SmartStockDbContext context)
        {
            var expectedTables = new List<string>
            {
                "Roles",
                "Users",
                "Categories",
                "Products",
                "Warehouses",
                "Suppliers",
                "PurchaseOrders",
                "PurchaseOrderDetails",
                "StockMovements"
            };

            var existingTables = context.Model.GetEntityTypes()
                .Select(entity => entity.GetTableName())
                .Where(name => name != null)
                .ToHashSet();

            var missingTables = expectedTables
                .Where(table => !existingTables.Contains(table))
                .ToList();

            return missingTables;
        }
    }
}
