
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartStock.Data.Context;

namespace SmartStock.UI.Forms
{
    public partial class FrmReports : XtraForm
    {
        public FrmReports()
        {
            InitializeComponent();

            lblTotalProductsTitle.Text = "Toplam Ürün";
            lblCriticalStockTitle.Text = "Kritik Ürün-Depo";
            lblStockInTitle.Text = "Toplam Stok Girişi";
            lblPurchaseAmountTitle.Text = "Satın Alma Tutarı";

            pnlTotalProducts.Visible = true;
            pnlCriticalStock.Visible = true;
            pnlStockIn.Visible = true;
            pnlPurchaseAmount.Visible = true;

            pnlTotalProducts.BringToFront();
            pnlCriticalStock.BringToFront();
            pnlStockIn.BringToFront();
            pnlPurchaseAmount.BringToFront();

            dtStartDate.EditValue = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtEndDate.EditValue = DateTime.Today;

            btnApplyFilter.Click += btnApplyFilter_Click;
            btnExportExcel.Click += btnExportExcel_Click;
            btnExportPdf.Click += btnExportPdf_Click;
            btnClearFilter.Click += btnClearFilter_Click;

            Load += FrmReports_Load;
        }

        private SmartStockDbContext CreateDbContext()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString =
                configuration.GetConnectionString("SmartStockConnection")!;

            var options = new DbContextOptionsBuilder<SmartStockDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new SmartStockDbContext(options);
        }

        private async void FrmReports_Load(object? sender, EventArgs e)
        {
            await LoadStockReportAsync();
            await LoadMovementReportAsync();
            await LoadPurchaseReportAsync();
            await LoadWarehouseStockChartAsync();
            await LoadMovementAnalysisChartAsync();
            await LoadSupplierPurchasesChartAsync();
        }

        // DEPO BAZLI STOK RAPORU
        private async Task LoadStockReportAsync()
        {
            try
            {
                using var db = CreateDbContext();

                var stockData = await (
                    from p in db.Products.AsNoTracking()
                    where p.IsActive
                    from w in db.Warehouses.AsNoTracking()
                    where w.IsActive
                    select new
                    {
                        p.ProductCode,
                        p.ProductName,
                        p.Unit,
                        p.MinimumStock,
                        WarehouseName = w.WarehouseName,
                        CurrentStock = db.StockMovements
                            .Where(m =>
                                m.ProductId == p.ProductId &&
                                m.WarehouseId == w.WarehouseId)
                            .Sum(m =>
                                m.MovementType == "IN" ||
                                m.MovementType == "TRANSFER_IN"
                                    ? m.Quantity
                                    : m.MovementType == "OUT" ||
                                      m.MovementType == "TRANSFER_OUT"
                                        ? -m.Quantity
                                        : 0)
                    }
                )
                .OrderBy(x => x.ProductName)
                .ThenBy(x => x.WarehouseName)
                .ToListAsync();

                var report = stockData.Select(x => new
                {
                    x.ProductCode,
                    x.ProductName,
                    x.WarehouseName,
                    x.Unit,
                    x.CurrentStock,
                    x.MinimumStock,
                    Status = x.CurrentStock <= x.MinimumStock
                        ? "Kritik Stok"
                        : "Yeterli"
                }).ToList();

                gridStockReport.DataSource = report;

                gridViewStock.OptionsBehavior.Editable = false;
                gridViewStock.OptionsView.ShowGroupPanel = false;
                gridViewStock.OptionsView.ColumnAutoWidth = true;
                gridViewStock.BestFitColumns();

                lblTotalProductsValue.Text = report
                    .Select(x => x.ProductCode)
                    .Distinct()
                    .Count().ToString();

                lblCriticalStockValue.Text = report
                    .Count(x => x.Status == "Kritik Stok")
                    .ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok raporu yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // STOK HAREKET RAPORU
        private async Task LoadMovementReportAsync()
        {
            try
            {
                if (dtStartDate.EditValue == null ||
                    dtEndDate.EditValue == null)
                    return;

                DateTime startDate =
                    Convert.ToDateTime(dtStartDate.EditValue).Date;

                DateTime endDate =
                    Convert.ToDateTime(dtEndDate.EditValue).Date;

                if (startDate > endDate)
                {
                    MessageBox.Show(
                        "Başlangıç tarihi bitiş tarihinden sonra olamaz.",
                        "Tarih Kontrolü",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using var db = CreateDbContext();

                DateTime endExclusive = endDate.AddDays(1);

                var movements = await db.StockMovements
                    .AsNoTracking()
                    .Where(m =>
                        m.MovementDate >= startDate &&
                        m.MovementDate < endExclusive)
                    .OrderByDescending(m => m.MovementDate)
                    .Select(m => new
                    {
                        m.MovementId,
                        m.Product.ProductCode,
                        m.Product.ProductName,
                        WarehouseName = m.Warehouse.WarehouseName,
                        m.MovementType,
                        m.Quantity,
                        m.UnitPrice,
                        m.MovementDate,
                        m.ReferenceNumber
                    })
                    .ToListAsync();

                var report = movements.Select(m => new
                {
                    m.MovementId,
                    m.ProductCode,
                    m.ProductName,
                    m.WarehouseName,
                    MovementType = m.MovementType switch
                    {
                        "IN" => "Giriş",
                        "OUT" => "Çıkış",
                        "TRANSFER_IN" => "Transfer Girişi",
                        "TRANSFER_OUT" => "Transfer Çıkışı",
                        "ADJUSTMENT" => "Stok Düzeltme",
                        _ => m.MovementType
                    },
                    m.Quantity,
                    m.UnitPrice,
                    m.MovementDate,
                    m.ReferenceNumber
                }).ToList();

                gridMovementReport.DataSource = report;

                gridViewMovements.OptionsBehavior.Editable = false;
                gridViewMovements.OptionsView.ShowGroupPanel = false;
                gridViewMovements.OptionsView.ColumnAutoWidth = true;
                gridViewMovements.BestFitColumns();

                lblStockInValue.Text = movements
                    .Where(m =>
                        m.MovementType == "IN" ||
                        m.MovementType == "TRANSFER_IN")
                    .Sum(m => m.Quantity).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok hareket raporu yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SATIN ALMA RAPORU
        private async Task LoadPurchaseReportAsync()
        {
            try
            {
                if (dtStartDate.EditValue == null ||
                    dtEndDate.EditValue == null)
                    return;

                DateTime startDate =
                    Convert.ToDateTime(dtStartDate.EditValue).Date;

                DateTime endDate =
                    Convert.ToDateTime(dtEndDate.EditValue).Date;

                if (startDate > endDate)
                    return;

                DateTime endExclusive = endDate.AddDays(1);

                using var db = CreateDbContext();

                var purchases = await db.PurchaseOrders
                    .AsNoTracking()
                    .Where(p =>
                        p.OrderDate >= startDate &&
                        p.OrderDate < endExclusive)
                    .OrderByDescending(p => p.OrderDate)
                    .Select(p => new
                    {
                        p.PurchaseOrderId,
                        p.OrderNumber,
                        SupplierName = p.Supplier.SupplierName,
                        WarehouseName = p.Warehouse.WarehouseName,
                        p.OrderDate,
                        p.ExpectedDate,
                        p.Status,
                        p.TotalAmount
                    })
                    .ToListAsync();

                var report = purchases.Select(p => new
                {
                    p.PurchaseOrderId,
                    p.OrderNumber,
                    p.SupplierName,
                    p.WarehouseName,
                    p.OrderDate,
                    p.ExpectedDate,
                    Status = p.Status switch
                    {
                        "Pending" => "Beklemede",
                        "Approved" => "Onaylandı",
                        "PartiallyReceived" => "Kısmen Teslim Alındı",
                        "Received" => "Teslim Alındı",
                        "Cancelled" => "İptal Edildi",
                        _ => p.Status
                    },
                    p.TotalAmount
                }).ToList();

                gridPurchaseReport.DataSource = report;

                gridViewPurchases.OptionsBehavior.Editable = false;
                gridViewPurchases.OptionsView.ShowGroupPanel = false;
                gridViewPurchases.OptionsView.ColumnAutoWidth = true;
                gridViewPurchases.BestFitColumns();

                decimal totalPurchaseAmount = purchases
                    .Where(p => p.Status != "Cancelled")
                    .Sum(p => p.TotalAmount);

                lblPurchaseAmountValue.Text =
                    totalPurchaseAmount.ToString("N2") + " TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Satın alma raporu yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DEPO BAZLI STOK GRAFİĞİ
        private async Task LoadWarehouseStockChartAsync()
        {
            try
            {
                using var db = CreateDbContext();

                var warehouseData = await db.Warehouses
                    .AsNoTracking()
                    .Where(w => w.IsActive)
                    .Select(w => new
                    {
                        w.WarehouseName,
                        TotalStock = db.StockMovements
                            .Where(m => m.WarehouseId == w.WarehouseId)
                            .Sum(m =>
                                m.MovementType == "IN" ||
                                m.MovementType == "TRANSFER_IN"
                                    ? m.Quantity
                                    : m.MovementType == "OUT" ||
                                      m.MovementType == "TRANSFER_OUT"
                                        ? -m.Quantity
                                        : 0)
                    })
                    .OrderBy(w => w.WarehouseName)
                    .ToListAsync();

                chartWarehouseStock.Series.Clear();
                chartWarehouseStock.Titles.Clear();

                var series = new DevExpress.XtraCharts.Series(
                    "Depo Stokları",
                    DevExpress.XtraCharts.ViewType.Bar);

                foreach (var item in warehouseData)
                {
                    series.Points.Add(
                        new DevExpress.XtraCharts.SeriesPoint(
                            item.WarehouseName,
                            item.TotalStock));
                }

                chartWarehouseStock.Series.Add(series);

                chartWarehouseStock.Legend.Visibility =
                    DevExpress.Utils.DefaultBoolean.False;

                chartWarehouseStock.Titles.Add(
                    new DevExpress.XtraCharts.ChartTitle
                    {
                        Text = "Depolara Göre Toplam Stok"
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Depo stok grafiği yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // STOK GİRİŞ / ÇIKIŞ ANALİZ GRAFİĞİ
        private async Task LoadMovementAnalysisChartAsync()
        {
            try
            {
                if (dtStartDate.EditValue == null ||
                    dtEndDate.EditValue == null)
                    return;

                DateTime startDate =
                    Convert.ToDateTime(dtStartDate.EditValue).Date;

                DateTime endDate =
                    Convert.ToDateTime(dtEndDate.EditValue).Date;

                if (startDate > endDate)
                    return;

                DateTime endExclusive = endDate.AddDays(1);

                using var db = CreateDbContext();

                var movementData = await db.StockMovements
                    .AsNoTracking()
                    .Where(m =>
                        m.MovementDate >= startDate &&
                        m.MovementDate < endExclusive)
                    .GroupBy(m => m.MovementType)
                    .Select(g => new
                    {
                        MovementType = g.Key,
                        TotalQuantity = g.Sum(m => m.Quantity)
                    })
                    .ToListAsync();

                chartMovementAnalysis.Series.Clear();
                chartMovementAnalysis.Titles.Clear();

                var series = new DevExpress.XtraCharts.Series(
                    "Stok Hareketleri",
                    DevExpress.XtraCharts.ViewType.Bar);

                var movementTypes = new[]
                {
                    new { Code = "IN", Name = "Stok Girişi" },
                    new { Code = "OUT", Name = "Stok Çıkışı" },
                    new { Code = "TRANSFER_IN", Name = "Transfer Girişi" },
                    new { Code = "TRANSFER_OUT", Name = "Transfer Çıkışı" }
                };

                foreach (var movementType in movementTypes)
                {
                    int quantity = movementData
                        .Where(x => x.MovementType == movementType.Code)
                        .Select(x => x.TotalQuantity)
                        .FirstOrDefault();

                    series.Points.Add(
                        new DevExpress.XtraCharts.SeriesPoint(
                            movementType.Name,
                            quantity));
                }

                chartMovementAnalysis.Series.Add(series);

                chartMovementAnalysis.Legend.Visibility =
                    DevExpress.Utils.DefaultBoolean.False;

                chartMovementAnalysis.Titles.Add(
                    new DevExpress.XtraCharts.ChartTitle
                    {
                        Text = "Stok Giriş / Çıkış Analizi"
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok hareket grafiği yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // TEDARİKÇİLERE GÖRE SATIN ALMA TUTARLARI GRAFİĞİ
        private async Task LoadSupplierPurchasesChartAsync()
        {
            try
            {
                if (dtStartDate.EditValue == null ||
                    dtEndDate.EditValue == null)
                    return;

                DateTime startDate =
                    Convert.ToDateTime(dtStartDate.EditValue).Date;

                DateTime endDate =
                    Convert.ToDateTime(dtEndDate.EditValue).Date;

                if (startDate > endDate)
                    return;

                DateTime endExclusive = endDate.AddDays(1);

                using var db = CreateDbContext();

                var supplierData = await db.PurchaseOrders
                    .AsNoTracking()
                    .Where(p =>
                        p.OrderDate >= startDate &&
                        p.OrderDate < endExclusive &&
                        p.Status != "Cancelled")
                    .GroupBy(p => p.Supplier.SupplierName)
                    .Select(g => new
                    {
                        SupplierName = g.Key,
                        TotalAmount = g.Sum(p => p.TotalAmount)
                    })
                    .OrderByDescending(x => x.TotalAmount)
                    .ToListAsync();

                chartSupplierPurchases.Series.Clear();
                chartSupplierPurchases.Titles.Clear();

                var series = new DevExpress.XtraCharts.Series(
                    "Satın Alma Tutarı",
                    DevExpress.XtraCharts.ViewType.Bar);

                foreach (var item in supplierData)
                {
                    series.Points.Add(
                        new DevExpress.XtraCharts.SeriesPoint(
                            item.SupplierName,
                            item.TotalAmount));
                }

                chartSupplierPurchases.Series.Add(series);

                chartSupplierPurchases.Legend.Visibility =
                    DevExpress.Utils.DefaultBoolean.False;

                chartSupplierPurchases.Titles.Add(
                    new DevExpress.XtraCharts.ChartTitle
                    {
                        Text = "Tedarikçilere Göre Satın Alma Tutarları"
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi satın alma grafiği yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // RAPORLARI EXCEL DOSYALARINA AKTAR
        private void btnExportExcel_Click(object? sender, EventArgs e)
        {
            try
            {
                if (gridStockReport.DataSource == null &&
                    gridMovementReport.DataSource == null &&
                    gridPurchaseReport.DataSource == null)
                {
                    MessageBox.Show(
                        "Dışa aktarılacak rapor verisi bulunamadı.",
                        "Excel Aktarımı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                using var folderDialog = new FolderBrowserDialog
                {
                    Description = "Excel raporlarının kaydedileceği klasörü seçin.",
                    UseDescriptionForTitle = true,
                    ShowNewFolderButton = true
                };

                if (folderDialog.ShowDialog() != DialogResult.OK)
                    return;

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                int exportedCount = 0;

                if (gridStockReport.DataSource != null)
                {
                    string filePath = Path.Combine(
                        folderDialog.SelectedPath,
                        $"Depo_Stok_Raporu_{timestamp}.xlsx");

                    gridStockReport.ExportToXlsx(filePath);
                    exportedCount++;
                }

                if (gridMovementReport.DataSource != null)
                {
                    string filePath = Path.Combine(
                        folderDialog.SelectedPath,
                        $"Stok_Hareket_Raporu_{timestamp}.xlsx");

                    gridMovementReport.ExportToXlsx(filePath);
                    exportedCount++;
                }

                if (gridPurchaseReport.DataSource != null)
                {
                    string filePath = Path.Combine(
                        folderDialog.SelectedPath,
                        $"Satın_Alma_Raporu_{timestamp}.xlsx");

                    gridPurchaseReport.ExportToXlsx(filePath);
                    exportedCount++;
                }

                MessageBox.Show(
                    $"{exportedCount} Excel raporu başarıyla oluşturuldu.\n\nKayıt konumu:\n{folderDialog.SelectedPath}",
                    "Excel Aktarımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Excel aktarımı sırasında hata oluştu:\n" + ex.Message,
                    "Excel Aktarımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // RAPORLARI PDF DOSYALARINA AKTAR
        private void btnExportPdf_Click(object? sender, EventArgs e)
        {
            try
            {
                if (gridStockReport.DataSource == null &&
                    gridMovementReport.DataSource == null &&
                    gridPurchaseReport.DataSource == null)
                {
                    MessageBox.Show(
                        "Dışa aktarılacak rapor verisi bulunamadı.",
                        "PDF Aktarımı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                using var folderDialog = new FolderBrowserDialog
                {
                    Description = "PDF raporlarının kaydedileceği klasörü seçin.",
                    UseDescriptionForTitle = true,
                    ShowNewFolderButton = true
                };

                if (folderDialog.ShowDialog() != DialogResult.OK)
                    return;

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                int exportedCount = 0;

                if (gridStockReport.DataSource != null)
                {
                    string filePath = Path.Combine(
                        folderDialog.SelectedPath,
                        $"Depo_Stok_Raporu_{timestamp}.pdf");

                    gridStockReport.ExportToPdf(filePath);
                    exportedCount++;
                }

                if (gridMovementReport.DataSource != null)
                {
                    string filePath = Path.Combine(
                        folderDialog.SelectedPath,
                        $"Stok_Hareket_Raporu_{timestamp}.pdf");

                    gridMovementReport.ExportToPdf(filePath);
                    exportedCount++;
                }

                if (gridPurchaseReport.DataSource != null)
                {
                    string filePath = Path.Combine(
                        folderDialog.SelectedPath,
                        $"Satın_Alma_Raporu_{timestamp}.pdf");

                    gridPurchaseReport.ExportToPdf(filePath);
                    exportedCount++;
                }

                MessageBox.Show(
                    $"{exportedCount} PDF raporu başarıyla oluşturuldu.\n\nKayıt konumu:\n{folderDialog.SelectedPath}",
                    "PDF Aktarımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDF aktarımı sırasında hata oluştu:\n" + ex.Message,
                    "PDF Aktarımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // TARİH FİLTRESİ
        private async void btnApplyFilter_Click(object? sender, EventArgs e)
        {
            await LoadMovementReportAsync();
            await LoadPurchaseReportAsync();
            await LoadMovementAnalysisChartAsync();
            await LoadSupplierPurchasesChartAsync();
        }

        // TARİH FİLTRESİNİ TEMİZLE
        private async void btnClearFilter_Click(object? sender, EventArgs e)
        {
            dtStartDate.EditValue = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtEndDate.EditValue = DateTime.Today;

            await LoadMovementReportAsync();
            await LoadPurchaseReportAsync();
            await LoadMovementAnalysisChartAsync();
            await LoadSupplierPurchasesChartAsync();
        }
    }
}
