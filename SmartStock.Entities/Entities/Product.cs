
namespace SmartStock.Entities.Entities
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public int? CategoryId { get; set; }

        public string Unit { get; set; } = string.Empty;

        public decimal PurchasePrice { get; set; }

        public decimal SalePrice { get; set; }

        public int MinimumStock { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        public Category? Category { get; set; }

        public ICollection<StockMovement> StockMovements { get; set; }
            = new List<StockMovement>();

        public ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
            = new List<PurchaseOrderDetail>();
    }
}
