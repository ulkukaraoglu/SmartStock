
namespace SmartStock.Entities.Models
{
    public class ProductListDto
    {
        public int ProductId { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;

        public decimal PurchasePrice { get; set; }

        public decimal SalePrice { get; set; }

        public int MinimumStock { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
