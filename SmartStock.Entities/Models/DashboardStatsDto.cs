namespace SmartStock.Entities.Models
{
    public class DashboardStatsDto
    {
        public int TotalProducts { get; set; }
        public int TotalWarehouses { get; set; }
        public int CriticalStockCount { get; set; }
        public int TotalSuppliers { get; set; }
    }
}