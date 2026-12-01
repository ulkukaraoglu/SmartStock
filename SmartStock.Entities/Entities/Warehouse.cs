
namespace SmartStock.Entities.Entities
{
    public class Warehouse
    {
        public int WarehouseId { get; set; }

        public string WarehouseName { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<StockMovement> StockMovements { get; set; }
            = new List<StockMovement>();
    }
}
