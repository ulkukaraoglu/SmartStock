
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Data.Repositories;

namespace SmartStock.UI.Forms
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();

            Load += async (s, e) =>
            {
                await LoadRecentMovementsAsync();
                await LoadDashboardStatsAsync();
            };

            btnStockMovements.Click += btnStockMovements_Click;
            btnStockStatus.Click += btnStockStatus_Click;
            btnPurchases.Click += btnPurchases_Click;
            btnReports.Click += btnReports_Click;
        }

        private async Task LoadRecentMovementsAsync()
        {
            try
            {
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json")
                    .Build();

                string connectionString = configuration
                    .GetConnectionString("SmartStockConnection")!;

                var options = new DbContextOptionsBuilder<SmartStockDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                using var dbContext = new SmartStockDbContext(options);

                var repository = new StockMovementRepository(dbContext);

                var movements = await repository.GetRecentMovementsAsync();

                gridRecentMovements.DataSource = movements;

                gridView1.BestFitColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok hareketleri yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadDashboardStatsAsync()
        {
            try
            {
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json")
                    .Build();

                string connectionString = configuration
                    .GetConnectionString("SmartStockConnection")!;

                var options = new DbContextOptionsBuilder<SmartStockDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                using var dbContext = new SmartStockDbContext(options);

                var repository = new DashboardRepository(dbContext);

                var stats = await repository.GetDashboardStatsAsync();

                lblTotalProductsValue.Text = stats.TotalProducts.ToString();
                lblTotalWarehouseValue.Text = stats.TotalWarehouses.ToString();
                lblCriticalStockValue.Text = stats.CriticalStockCount.ToString();
                lblNumberOfSuppliersValue.Text = stats.TotalSuppliers.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dashboard istatistikleri yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            using FrmProducts frmProducts = new FrmProducts();
            frmProducts.ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            using FrmCategories frm = new FrmCategories();
            frm.ShowDialog();
        }

        private void btnWarehouses_Click(object sender, EventArgs e)
        {
            using FrmWarehouses frm = new FrmWarehouses();
            frm.ShowDialog();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            using FrmSuppliers frm = new FrmSuppliers();
            frm.ShowDialog();
        }

        private void btnStockMovements_Click(object sender, EventArgs e)
        {
            using FrmStockMovements frm = new FrmStockMovements();
            frm.ShowDialog();
        }

        private void btnStockStatus_Click(object sender, EventArgs e)
        {
            using FrmStockStatus frm = new FrmStockStatus();
            frm.ShowDialog();
        }

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            using FrmPurchaseOrders frm = new FrmPurchaseOrders();
            frm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using FrmReports frm = new FrmReports();
            frm.ShowDialog();
        }
    }
}
