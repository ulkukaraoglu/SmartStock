
namespace SmartStock.Entities.Entities
{
    public class StockMovement
    {
        public long MovementId { get; set; }

        public int ProductId { get; set; }

        public int WarehouseId { get; set; }

        public string MovementType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public DateTime MovementDate { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Description { get; set; }

        public int CreatedBy { get; set; }

        // Navigation Properties
        public Product? Product { get; set; }

        public Warehouse? Warehouse { get; set; }

        public User? Creator { get; set; }
    }
}
