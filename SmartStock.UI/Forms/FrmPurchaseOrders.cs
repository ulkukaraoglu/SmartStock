
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;

namespace SmartStock.UI.Forms
{
    public partial class FrmPurchaseOrders : Form
    {
        public FrmPurchaseOrders()
        {
            InitializeComponent();

            Load += async (s, e) => await LoadPurchaseOrdersAsync();

            btnRefresh.Click += async (s, e) =>
                await LoadPurchaseOrdersAsync();

            btnAddOrder.Click += btnAddOrder_Click;
            btnViewOrder.Click += btnViewOrder_Click;
        }

        private async Task LoadPurchaseOrdersAsync()
        {
            try
            {
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json")
                    .Build();

                string connectionString = configuration
                    .GetConnectionString("SmartStockConnection")!;

                var options =
                    new DbContextOptionsBuilder<SmartStockDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                using var dbContext = new SmartStockDbContext(options);

                var orders = await dbContext.PurchaseOrders
                    .AsNoTracking()
                    .Select(p => new
                    {
                        p.PurchaseOrderId,
                        p.OrderNumber,
                        SupplierName = p.Supplier!.SupplierName,
                        WarehouseName = p.Warehouse!.WarehouseName,
                        p.OrderDate,
                        p.ExpectedDate,
                        p.Status,
                        p.TotalAmount,
                        CreatorName = p.Creator!.FullName
                    })
                    .OrderByDescending(p => p.OrderDate)
                    .ToListAsync();

                gridPurchaseOrders.DataSource = orders;

                gridView1.BestFitColumns();
                gridPurchaseOrders.RefreshDataSource();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Satın alma siparişleri yüklenirken hata oluştu:\n"
                    + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddOrder_Click(object sender, EventArgs e)
        {
            using FrmPurchaseOrderAdd frm = new FrmPurchaseOrderAdd();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadPurchaseOrdersAsync();
            }
        }

        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen bir sipariş seçiniz.");
                return;
            }

            object selectedId =
                gridView1.GetFocusedRowCellValue("PurchaseOrderId");

            if (selectedId == null || selectedId == DBNull.Value)
            {
                MessageBox.Show("Sipariş ID bilgisi alınamadı.");
                return;
            }

            int purchaseOrderId = Convert.ToInt32(selectedId);

            using FrmPurchaseOrderDetails frm =
                new FrmPurchaseOrderDetails(purchaseOrderId);

            frm.ShowDialog();
        }
    }
}
