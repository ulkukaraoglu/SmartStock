
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;

namespace SmartStock.UI.Forms
{
    public partial class FrmWarehouses : Form
    {
        public FrmWarehouses()
        {
            InitializeComponent();

            Load += async (s, e) => await LoadWarehousesAsync();

            btnRefresh.Click += async (s, e) =>
                await LoadWarehousesAsync();

            btnAddWarehouse.Click += btnAddWarehouse_Click;
            btnEditWarehouse.Click += btnEditWarehouse_Click;
            btnDeleteWarehouse.Click += btnDeleteWarehouse_Click;
            btnDeletePermanently.Click += btnDeletePermanently_Click;
        }

        private async Task LoadWarehousesAsync()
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

                var warehouses = await dbContext.Warehouses
                    .AsNoTracking()
                    .OrderBy(w => w.WarehouseName)
                    .Select(w => new
                    {
                        w.WarehouseId,
                        w.WarehouseName,
                        w.Address,
                        w.Description,
                        Status = w.IsActive ? "Aktif" : "Pasif"
                    })
                    .ToListAsync();

                gridWarehouses.DataSource = warehouses;

                gridView1.BestFitColumns();
                gridWarehouses.RefreshDataSource();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Depolar yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddWarehouse_Click(object sender, EventArgs e)
        {
            using FrmWarehouseAdd frm = new FrmWarehouseAdd();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadWarehousesAsync();
            }
        }

        private async void btnEditWarehouse_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz depoyu seçiniz.");
                return;
            }

            object warehouseIdValue =
                gridView1.GetFocusedRowCellValue("WarehouseId");

            if (warehouseIdValue == null ||
                warehouseIdValue == DBNull.Value)
            {
                MessageBox.Show("Depo bilgisi alınamadı.");
                return;
            }

            int warehouseId = Convert.ToInt32(warehouseIdValue);

            using FrmWarehouseEdit frm = new FrmWarehouseEdit(warehouseId);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadWarehousesAsync();
            }
        }

        // Depoyu pasife alma
        private async void btnDeleteWarehouse_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen pasife almak istediğiniz depoyu seçiniz.");
                return;
            }

            object warehouseIdValue =
                gridView1.GetFocusedRowCellValue("WarehouseId");

            if (warehouseIdValue == null ||
                warehouseIdValue == DBNull.Value)
            {
                MessageBox.Show("Depo bilgisi alınamadı.");
                return;
            }

            int warehouseId = Convert.ToInt32(warehouseIdValue);

            string warehouseName =
                Convert.ToString(
                    gridView1.GetFocusedRowCellValue("WarehouseName")) ?? "";

            DialogResult result = MessageBox.Show(
                $"'{warehouseName}' deposunu pasife almak istediğinize emin misiniz?",
                "Depo Pasife Alma",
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

                var warehouse = await dbContext.Warehouses
                    .FirstOrDefaultAsync(w => w.WarehouseId == warehouseId);

                if (warehouse == null)
                {
                    MessageBox.Show("Depo bulunamadı.");
                    return;
                }

                if (!warehouse.IsActive)
                {
                    MessageBox.Show("Bu depo zaten pasif durumda.");
                    return;
                }

                warehouse.IsActive = false;

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Depo başarıyla pasife alındı.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadWarehousesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Depo pasife alınırken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Depoyu kalıcı olarak silme
        private async void btnDeletePermanently_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show(
                    "Lütfen silmek istediğiniz depoyu seçiniz.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            object warehouseIdValue =
                gridView1.GetFocusedRowCellValue("WarehouseId");

            if (warehouseIdValue == null ||
                warehouseIdValue == DBNull.Value)
            {
                MessageBox.Show("Depo bilgisi alınamadı.");
                return;
            }

            int warehouseId = Convert.ToInt32(warehouseIdValue);

            string warehouseName =
                Convert.ToString(
                    gridView1.GetFocusedRowCellValue("WarehouseName")) ?? "";

            DialogResult result = MessageBox.Show(
                $"'{warehouseName}' deposunu kalıcı olarak silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz.",
                "Depo Silme",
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

                var warehouse = await dbContext.Warehouses
                    .FirstOrDefaultAsync(w => w.WarehouseId == warehouseId);

                if (warehouse == null)
                {
                    MessageBox.Show("Depo bulunamadı.");
                    return;
                }

                bool hasMovements = await dbContext.StockMovements
                    .AnyAsync(sm => sm.WarehouseId == warehouseId);

                if (hasMovements)
                {
                    MessageBox.Show(
                        "Bu depoya bağlı stok hareketleri bulunduğu için depo kalıcı olarak silinemez.\n\nDepoyu pasife alabilirsiniz.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                dbContext.Warehouses.Remove(warehouse);

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Depo kalıcı olarak silindi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadWarehousesAsync();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "Depo başka kayıtlarla ilişkili olduğu için silinemedi. Depoyu pasife alabilirsiniz.",
                    "Silme Engellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Depo silinirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
