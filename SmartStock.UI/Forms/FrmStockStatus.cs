
using System.Drawing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Data.Repositories;
using DevExpress.XtraGrid.Views.Grid;

namespace SmartStock.UI.Forms
{
    public partial class FrmStockStatus : Form
    {
        private readonly SmartStockDbContext _context;
        private readonly StockMovementRepository _repository;

        private bool _showCriticalOnly = false;

        public FrmStockStatus()
        {
            InitializeComponent();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var options = new DbContextOptionsBuilder<SmartStockDbContext>()
                .UseSqlServer(
                    configuration.GetConnectionString("SmartStockConnection"))
                .Options;

            _context = new SmartStockDbContext(options);
            _repository = new StockMovementRepository(_context);

            Load += FrmStockStatus_Load;

            btnRefresh.Click += btnRefresh_Click;
            btnShowCritical.Click += btnShowCritical_Click;
            btnShowAll.Click += btnShowAll_Click;

            // Stok durumuna göre satır renklendirme
            gridView1.RowStyle += gridView1_RowStyle;
        }

        private async void FrmStockStatus_Load(object sender, EventArgs e)
        {
            await LoadStockStatusAsync();
        }

        private async Task LoadStockStatusAsync()
        {
            try
            {
                var stockData = await _repository.GetStockStatusAsync();

                if (_showCriticalOnly)
                {
                    stockData = stockData
                        .Where(x => x.Status == "Kritik Stok")
                        .ToList();
                }

                gridStockStatus.DataSource = stockData;

                gridView1.OptionsView.ShowGroupPanel = false;
                gridView1.OptionsView.ShowAutoFilterRow = true;
                gridView1.OptionsBehavior.Editable = false;

                gridView1.BestFitColumns();

                if (gridView1.Columns["ProductId"] != null)
                    gridView1.Columns["ProductId"].Visible = false;

                if (gridView1.Columns["ProductCode"] != null)
                    gridView1.Columns["ProductCode"].Caption = "Ürün Kodu";

                if (gridView1.Columns["ProductName"] != null)
                    gridView1.Columns["ProductName"].Caption = "Ürün";

                if (gridView1.Columns["WarehouseName"] != null)
                    gridView1.Columns["WarehouseName"].Caption = "Depo";

                if (gridView1.Columns["CurrentStock"] != null)
                    gridView1.Columns["CurrentStock"].Caption = "Mevcut Stok";

                if (gridView1.Columns["MinimumStock"] != null)
                    gridView1.Columns["MinimumStock"].Caption = "Minimum Stok";

                if (gridView1.Columns["Status"] != null)
                    gridView1.Columns["Status"].Caption = "Durum";

                gridView1.RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok durumu yüklenirken hata oluştu:\n" +
                    (ex.InnerException?.Message ?? ex.Message),
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void gridView1_RowStyle(
            object sender,
            RowStyleEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            string status = gridView1
                .GetRowCellValue(e.RowHandle, "Status")?.ToString() ?? "";

            if (status == "Kritik Stok")
            {
                e.Appearance.BackColor = Color.MistyRose;
                e.Appearance.ForeColor = Color.DarkRed;
            }
            else
            {
                e.Appearance.BackColor = Color.Honeydew;
                e.Appearance.ForeColor = Color.DarkGreen;
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadStockStatusAsync();
        }

        private async void btnShowCritical_Click(object sender, EventArgs e)
        {
            _showCriticalOnly = true;
            await LoadStockStatusAsync();
        }

        private async void btnShowAll_Click(object sender, EventArgs e)
        {
            _showCriticalOnly = false;
            await LoadStockStatusAsync();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
