
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;

namespace SmartStock.UI.Forms
{
    public partial class FrmWarehouseAdd : Form
    {
        public FrmWarehouseAdd()
        {
            InitializeComponent();

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private async void btnSave_Click(object sender, EventArgs e)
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

                bool exists = await dbContext.Warehouses
                    .AnyAsync(w =>
                        w.WarehouseName.ToLower() == warehouseName.ToLower());

                if (exists)
                {
                    MessageBox.Show(
                        "Bu depo adı zaten kayıtlı.",
                        "SmartStock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtWarehouseName.Focus();
                    return;
                }

                Warehouse warehouse = new Warehouse
                {
                    WarehouseName = warehouseName,
                    Address = string.IsNullOrWhiteSpace(address) ? null : address,
                    Description = string.IsNullOrWhiteSpace(description) ? null : description,
                    IsActive = true
                };

                dbContext.Warehouses.Add(warehouse);

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Depo başarıyla eklendi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Depo eklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
