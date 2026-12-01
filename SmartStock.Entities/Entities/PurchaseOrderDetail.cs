
namespace SmartStock.Entities.Entities
{
    public class PurchaseOrderDetail
    {
        public int DetailId { get; set; }

        public int PurchaseOrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public int ReceivedQuantity { get; set; }

        public decimal UnitPrice { get; set; }

        // Navigation Properties
        public PurchaseOrder? PurchaseOrder { get; set; }

        public Product? Product { get; set; }
    }
}
