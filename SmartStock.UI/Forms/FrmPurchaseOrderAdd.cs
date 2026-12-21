
using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;
using SmartStock.UI.Helpers;

namespace SmartStock.UI.Forms
{
    public partial class FrmPurchaseOrderAdd : Form
    {
        private readonly BindingList<PurchaseOrderLine> _orderDetails = new();

        public FrmPurchaseOrderAdd()
        {
            InitializeComponent();

            Load += async (s, e) => await InitializeFormAsync();

            btnAddProduct.Click += btnAddProduct_Click;
            btnRemoveProduct.Click += btnRemoveProduct_Click;
            btnCancel.Click += btnCancel_Click;
            btnSave.Click += btnSave_Click;

            cmbProduct.EditValueChanged += cmbProduct_EditValueChanged;
        }

        private async Task InitializeFormAsync()
        {
            try
            {
                dtOrderDate.EditValue = DateTime.Today;

                txtOrderNumber.Text =
                    "PO-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");

                gridOrderDetails.DataSource = _orderDetails;

                await LoadLookupDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Form hazırlanırken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadLookupDataAsync()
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
                .Where(s => s.IsActive)
                .Select(s => new
                {
                    s.SupplierId,
                    s.SupplierName
                })
                .OrderBy(s => s.SupplierName)
                .ToListAsync();

            cmbSupplier.Properties.DataSource = suppliers;
            cmbSupplier.Properties.DisplayMember = "SupplierName";
            cmbSupplier.Properties.ValueMember = "SupplierId";
            cmbSupplier.Properties.NullText = "Tedarikçi seçiniz";
            cmbSupplier.Properties.ShowHeader = false;
            cmbSupplier.Properties.Columns.Clear();
            cmbSupplier.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                    "SupplierName", "Tedarikçi"));

            var warehouses = await dbContext.Warehouses
                .AsNoTracking()
                .Where(w => w.IsActive)
                .Select(w => new
                {
                    w.WarehouseId,
                    w.WarehouseName
                })
                .OrderBy(w => w.WarehouseName)
                .ToListAsync();

            cmbWarehouse.Properties.DataSource = warehouses;
            cmbWarehouse.Properties.DisplayMember = "WarehouseName";
            cmbWarehouse.Properties.ValueMember = "WarehouseId";
            cmbWarehouse.Properties.NullText = "Depo seçiniz";
            cmbWarehouse.Properties.ShowHeader = false;
            cmbWarehouse.Properties.Columns.Clear();
            cmbWarehouse.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                    "WarehouseName", "Depo"));

            var products = await dbContext.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductCode,
                    p.ProductName,
                    p.PurchasePrice
                })
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            cmbProduct.Properties.DataSource = products;
            cmbProduct.Properties.DisplayMember = "ProductName";
            cmbProduct.Properties.ValueMember = "ProductId";
            cmbProduct.Properties.NullText = "Ürün seçiniz";
            cmbProduct.Properties.ShowHeader = true;
            cmbProduct.Properties.Columns.Clear();

            cmbProduct.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                    "ProductCode", "Ürün Kodu"));

            cmbProduct.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                    "ProductName", "Ürün Adı"));
        }

        private void cmbProduct_EditValueChanged(object sender, EventArgs e)
        {
            if (cmbProduct.EditValue == null)
                return;

            if (cmbProduct.GetSelectedDataRow() is not
                { } selectedProduct)
                return;

            var priceProperty = selectedProduct.GetType()
                .GetProperty("PurchasePrice");

            if (priceProperty == null)
                return;

            decimal price = Convert.ToDecimal(
                priceProperty.GetValue(selectedProduct));

            spnUnitPrice.Value = price;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (cmbProduct.EditValue == null)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            int productId = Convert.ToInt32(cmbProduct.EditValue);

            if (cmbProduct.GetSelectedDataRow() is not
                { } selectedProduct)
            {
                MessageBox.Show("Ürün bilgisi alınamadı.");
                return;
            }

            string productCode = Convert.ToString(
                selectedProduct.GetType()
                    .GetProperty("ProductCode")!
                    .GetValue(selectedProduct)) ?? "";

            string productName = Convert.ToString(
                selectedProduct.GetType()
                    .GetProperty("ProductName")!
                    .GetValue(selectedProduct)) ?? "";

            int quantity = Convert.ToInt32(spnQuantity.Value);
            decimal unitPrice = spnUnitPrice.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Miktar sıfırdan büyük olmalıdır.");
                return;
            }

            if (unitPrice < 0)
            {
                MessageBox.Show("Birim fiyat negatif olamaz.");
                return;
            }

            if (_orderDetails.Any(x => x.ProductId == productId))
            {
                MessageBox.Show(
                    "Bu ürün sipariş listesinde zaten mevcut. " +
                    "Ürünü kaldırıp tekrar ekleyebilirsiniz.");

                return;
            }

            _orderDetails.Add(new PurchaseOrderLine
            {
                ProductId = productId,
                ProductCode = productCode,
                ProductName = productName,
                Quantity = quantity,
                UnitPrice = unitPrice
            });

            UpdateTotal();

            cmbProduct.EditValue = null;
            spnQuantity.Value = 1;
            spnUnitPrice.Value = 0;
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            if (gridViewDetails.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen kaldırmak için bir ürün seçiniz.");
                return;
            }

            var selectedLine =
                gridViewDetails.GetFocusedRow() as PurchaseOrderLine;

            if (selectedLine == null)
                return;

            _orderDetails.Remove(selectedLine);

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = _orderDetails.Sum(
                x => x.Quantity * x.UnitPrice);

            lblTotal.Text = $"Genel Toplam: {total:N2} TL";

            gridPurchaseOrdersRefresh();
        }

        private void gridPurchaseOrdersRefresh()
        {
            gridOrderDetails.RefreshDataSource();
            gridViewDetails.BestFitColumns();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Sipariş numarası boş olamaz.");
                return;
            }

            if (cmbSupplier.EditValue == null)
            {
                MessageBox.Show("Lütfen bir tedarikçi seçiniz.");
                return;
            }

            if (cmbWarehouse.EditValue == null)
            {
                MessageBox.Show("Lütfen bir depo seçiniz.");
                return;
            }

            if (_orderDetails.Count == 0)
            {
                MessageBox.Show("Siparişe en az bir ürün eklemelisiniz.");
                return;
            }

            if (UserSession.UserId <= 0)
            {
                MessageBox.Show(
                    "Kullanıcı oturumu bulunamadı. Lütfen tekrar giriş yapınız.");
                return;
            }

            DateTime orderDate = dtOrderDate.DateTime.Date;

            DateTime? expectedDate = dtExpectedDate.EditValue == null
                ? null
                : dtExpectedDate.DateTime.Date;

            if (expectedDate.HasValue &&
                expectedDate.Value < orderDate)
            {
                MessageBox.Show(
                    "Beklenen teslim tarihi sipariş tarihinden önce olamaz.");
                return;
            }

            if (_orderDetails.Any(x =>
                x.Quantity <= 0 || x.UnitPrice < 0))
            {
                MessageBox.Show("Ürün miktarı veya fiyatı geçersiz.");
                return;
            }

            try
            {
                btnSave.Enabled = false;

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

                using var transaction =
                    await dbContext.Database.BeginTransactionAsync();

                int userId = UserSession.UserId;

                bool userExists = await dbContext.Users
                    .AnyAsync(u => u.UserId == userId);

                if (!userExists)
                {
                    MessageBox.Show(
                        "Oturum kullanıcısı veritabanında bulunamadı.");

                    await transaction.RollbackAsync();
                    return;
                }

                decimal totalAmount = _orderDetails.Sum(
                    x => x.Quantity * x.UnitPrice);

                var purchaseOrder = new PurchaseOrder
                {
                    OrderNumber = txtOrderNumber.Text.Trim(),
                    SupplierId = Convert.ToInt32(cmbSupplier.EditValue),
                    WarehouseId = Convert.ToInt32(cmbWarehouse.EditValue),
                    OrderDate = orderDate,
                    ExpectedDate = expectedDate,
                    Status = "Pending",
                    TotalAmount = totalAmount,
                    Description = memoDescription.Text.Trim(),
                    CreatedBy = userId,

                    Details = _orderDetails.Select(x =>
                        new PurchaseOrderDetail
                        {
                            ProductId = x.ProductId,
                            Quantity = x.Quantity,
                            ReceivedQuantity = 0,
                            UnitPrice = x.UnitPrice
                        }).ToList()
                };

                dbContext.PurchaseOrders.Add(purchaseOrder);

                await dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                MessageBox.Show(
                    "Satın alma siparişi başarıyla kaydedildi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show(
                    "Sipariş veritabanına kaydedilemedi:\n" +
                    (ex.InnerException?.Message ?? ex.Message),
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sipariş kaydedilirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private class PurchaseOrderLine
        {
            public int ProductId { get; set; }

            public string ProductCode { get; set; } = "";

            public string ProductName { get; set; } = "";

            public int Quantity { get; set; }

            public decimal UnitPrice { get; set; }

            public decimal LineTotal => Quantity * UnitPrice;
        }
    }
}
