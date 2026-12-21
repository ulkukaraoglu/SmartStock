
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;

namespace SmartStock.UI.Forms
{
    public partial class FrmSuppliers : Form
    {
        public FrmSuppliers()
        {
            InitializeComponent();

            Load += async (s, e) => await LoadSuppliersAsync();

            btnRefresh.Click += async (s, e) =>
                await LoadSuppliersAsync();

            btnAddSupplier.Click += btnAddSupplier_Click;
            btnEditSupplier.Click += btnEditSupplier_Click;
            btnDeactivateSupplier.Click += btnDeactivateSupplier_Click;
            btnDeleteSupplier.Click += btnDeleteSupplier_Click;
        }

        private async Task LoadSuppliersAsync()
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

                var suppliers = await dbContext.Suppliers
                    .AsNoTracking()
                    .OrderBy(s => s.SupplierName)
                    .Select(s => new
                    {
                        s.SupplierId,
                        s.SupplierName,
                        s.ContactPerson,
                        s.Phone,
                        s.Email,
                        s.Address,
                        s.TaxNumber,
                        Status = s.IsActive ? "Aktif" : "Pasif"
                    })
                    .ToListAsync();

                gridSuppliers.DataSource = suppliers;

                gridView1.BestFitColumns();
                gridSuppliers.RefreshDataSource();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçiler yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddSupplier_Click(object? sender, EventArgs e)
        {
            using FrmSupplierAdd frm = new FrmSupplierAdd();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadSuppliersAsync();
            }
        }

        private async void btnEditSupplier_Click(object? sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz tedarikçiyi seçiniz.");
                return;
            }

            object supplierIdValue =
                gridView1.GetFocusedRowCellValue("SupplierId");

            if (supplierIdValue == null ||
                supplierIdValue == DBNull.Value)
            {
                MessageBox.Show("Tedarikçi bilgisi alınamadı.");
                return;
            }

            int supplierId = Convert.ToInt32(supplierIdValue);

            using FrmSupplierEdit frm = new FrmSupplierEdit(supplierId);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadSuppliersAsync();
            }
        }

        private async void btnDeactivateSupplier_Click(object? sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen pasife almak istediğiniz tedarikçiyi seçiniz.");
                return;
            }

            object supplierIdValue =
                gridView1.GetFocusedRowCellValue("SupplierId");

            if (supplierIdValue == null ||
                supplierIdValue == DBNull.Value)
            {
                MessageBox.Show("Tedarikçi bilgisi alınamadı.");
                return;
            }

            int supplierId = Convert.ToInt32(supplierIdValue);

            string supplierName =
                Convert.ToString(
                    gridView1.GetFocusedRowCellValue("SupplierName")) ?? "";

            DialogResult result = MessageBox.Show(
                $"'{supplierName}' tedarikçisini pasife almak istediğinize emin misiniz?",
                "Tedarikçi Pasife Alma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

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

                var supplier = await dbContext.Suppliers
                    .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

                if (supplier == null)
                {
                    MessageBox.Show("Tedarikçi bulunamadı.");
                    return;
                }

                if (!supplier.IsActive)
                {
                    MessageBox.Show("Bu tedarikçi zaten pasif durumda.");
                    return;
                }

                supplier.IsActive = false;

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Tedarikçi başarıyla pasife alındı.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadSuppliersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi pasife alınırken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteSupplier_Click(object? sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz tedarikçiyi seçiniz.");
                return;
            }

            object supplierIdValue =
                gridView1.GetFocusedRowCellValue("SupplierId");

            if (supplierIdValue == null ||
                supplierIdValue == DBNull.Value)
            {
                MessageBox.Show("Tedarikçi bilgisi alınamadı.");
                return;
            }

            int supplierId = Convert.ToInt32(supplierIdValue);

            string supplierName =
                Convert.ToString(
                    gridView1.GetFocusedRowCellValue("SupplierName")) ?? "";

            DialogResult result = MessageBox.Show(
                $"'{supplierName}' tedarikçisini kalıcı olarak silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz.",
                "Tedarikçi Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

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

                var supplier = await dbContext.Suppliers
                    .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

                if (supplier == null)
                {
                    MessageBox.Show("Tedarikçi bulunamadı.");
                    return;
                }

                bool hasPurchaseOrders = await dbContext.PurchaseOrders
                    .AnyAsync(p => p.SupplierId == supplierId);

                if (hasPurchaseOrders)
                {
                    MessageBox.Show(
                        "Bu tedarikçiye bağlı satın alma siparişleri bulunduğu için kalıcı olarak silinemez.\n\nTedarikçiyi pasife alabilirsiniz.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                dbContext.Suppliers.Remove(supplier);

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Tedarikçi kalıcı olarak silindi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadSuppliersAsync();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "Tedarikçi başka kayıtlarla ilişkili olduğu için silinemedi. Tedarikçiyi pasife alabilirsiniz.",
                    "Silme Engellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi silinirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
