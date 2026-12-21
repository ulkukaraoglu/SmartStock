
namespace SmartStock.Entities.Models
{
    public class StockMovementListDto
    {
        public long MovementId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string WarehouseName { get; set; } = string.Empty;

        public string MovementType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public DateTime MovementDate { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Description { get; set; }

        public string CreatorName { get; set; } = string.Empty;
    }
}
