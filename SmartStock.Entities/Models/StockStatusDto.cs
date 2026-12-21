
namespace SmartStock.Entities.Models
{
    public class StockStatusDto
    {
        public int ProductId { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public string WarehouseName { get; set; } = string.Empty;

        public int CurrentStock { get; set; }

        public int MinimumStock { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
