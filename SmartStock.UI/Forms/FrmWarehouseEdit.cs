
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;

namespace SmartStock.UI.Forms
{
    public partial class FrmWarehouseEdit : Form
    {
        private readonly int _warehouseId;

        public FrmWarehouseEdit(int warehouseId)
        {
            InitializeComponent();

            _warehouseId = warehouseId;

            Load += async (s, e) => await LoadWarehouseAsync();

            btnUpdate.Click += btnUpdate_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private async Task LoadWarehouseAsync()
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

                var warehouse = await dbContext.Warehouses
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.WarehouseId == _warehouseId);

                if (warehouse == null)
                {
                    MessageBox.Show(
                        "Depo bulunamadı.",
                        "SmartStock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                txtWarehouseName.Text = warehouse.WarehouseName;
                txtAddress.Text = warehouse.Address ?? "";
                txtDescription.Text = warehouse.Description ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Depo bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            string warehouseName = txtWarehouseName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(warehouseName))
            {
                MessageBox.Show(
                    "Lütfen depo adını giriniz.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtWarehouseName.Focus();
                return;
            }

            if (warehouseName.Length > 100)
            {
                MessageBox.Show(
                    "Depo adı en fazla 100 karakter olabilir.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtWarehouseName.Focus();
                return;
            }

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
                    .FirstOrDefaultAsync(w => w.WarehouseId == _warehouseId);

                if (warehouse == null)
                {
                    MessageBox.Show("Depo bulunamadı.");
                    return;
                }

                bool exists = await dbContext.Warehouses
                    .AnyAsync(w =>
                        w.WarehouseId != _warehouseId &&
                        w.WarehouseName.ToLower() == warehouseName.ToLower());

                if (exists)
                {
                    MessageBox.Show(
                        "Bu depo adı başka bir depoda kullanılıyor.",
                        "SmartStock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtWarehouseName.Focus();
                    return;
                }

                warehouse.WarehouseName = warehouseName;
                warehouse.Address = string.IsNullOrWhiteSpace(address) ? null : address;
                warehouse.Description = string.IsNullOrWhiteSpace(description) ? null : description;

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Depo bilgileri başarıyla güncellendi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Depo güncellenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
