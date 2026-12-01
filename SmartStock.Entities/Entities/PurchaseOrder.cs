
namespace SmartStock.Entities.Entities
{
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }

        public string OrderNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public int WarehouseId { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime? ExpectedDate { get; set; }

        public string Status { get; set; } = "Pending";

        public decimal TotalAmount { get; set; }

        public string? Description { get; set; }

        public int CreatedBy { get; set; }

        // Navigation Properties
        public Supplier? Supplier { get; set; }

        public Warehouse? Warehouse { get; set; }

        public User? Creator { get; set; }

        public ICollection<PurchaseOrderDetail> Details { get; set; }
            = new List<PurchaseOrderDetail>();
    }
}
