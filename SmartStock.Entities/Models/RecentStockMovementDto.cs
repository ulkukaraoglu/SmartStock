
namespace SmartStock.Entities.Models
{
    public class RecentStockMovementDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string MovementType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public DateTime MovementDate { get; set; }
    }
}
