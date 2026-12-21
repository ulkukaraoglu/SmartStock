
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;
using SmartStock.UI.Helpers;

namespace SmartStock.UI.Forms
{
    public partial class FrmStockMovementAdd : Form
    {
        private readonly SmartStockDbContext _context;

        public FrmStockMovementAdd()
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

            Load += FrmStockMovementAdd_Load;

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            cmbMovementType.SelectedIndexChanged +=
                cmbMovementType_SelectedIndexChanged;
        }

        private async void FrmStockMovementAdd_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadProductsAsync();
                await LoadWarehousesAsync();

                cmbMovementType.Properties.Items.Clear();
                cmbMovementType.Properties.Items.Add("Giriş");
                cmbMovementType.Properties.Items.Add("Çıkış");
                cmbMovementType.Properties.Items.Add("Transfer");

                cmbMovementType.SelectedIndex = 0;

                // Transfer alanı başlangıçta gizli.
                lblTargetWarehouse.Visible = false;
                cmbTargetWarehouse.Visible = false;

                spnQuantity.Properties.MinValue = 1;
                spnQuantity.Properties.MaxValue = 1000000;
                spnQuantity.Value = 1;

                spnUnitPrice.Properties.MinValue = 0;
                spnUnitPrice.Properties.MaxValue = 100000000;
                spnUnitPrice.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Form yüklenirken hata oluştu:\n" +
                    (ex.InnerException?.Message ?? ex.Message),
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.ProductName)
                .Select(x => new
                {
                    x.ProductId,
                    x.ProductName,
                    x.ProductCode
                })
                .ToListAsync();

            cmbProduct.Properties.DataSource = products;
            cmbProduct.Properties.DisplayMember = "ProductName";
            cmbProduct.Properties.ValueMember = "ProductId";
            cmbProduct.Properties.NullText = "Ürün seçiniz";
            cmbProduct.Properties.PopulateColumns();

            if (cmbProduct.Properties.Columns["ProductId"] != null)
                cmbProduct.Properties.Columns["ProductId"].Visible = false;

            if (cmbProduct.Properties.Columns["ProductCode"] != null)
                cmbProduct.Properties.Columns["ProductCode"].Caption = "Ürün Kodu";

            if (cmbProduct.Properties.Columns["ProductName"] != null)
                cmbProduct.Properties.Columns["ProductName"].Caption = "Ürün Adı";
        }

        private async Task LoadWarehousesAsync()
        {
            var warehouses = await _context.Warehouses
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.WarehouseName)
                .Select(x => new
                {
                    x.WarehouseId,
                    x.WarehouseName
                })
                .ToListAsync();

            cmbWarehouse.Properties.DataSource = warehouses;
            cmbWarehouse.Properties.DisplayMember = "WarehouseName";
            cmbWarehouse.Properties.ValueMember = "WarehouseId";
            cmbWarehouse.Properties.NullText = "Depo seçiniz";
            cmbWarehouse.Properties.PopulateColumns();

            if (cmbWarehouse.Properties.Columns["WarehouseId"] != null)
                cmbWarehouse.Properties.Columns["WarehouseId"].Visible = false;

            cmbTargetWarehouse.Properties.DataSource = warehouses;
            cmbTargetWarehouse.Properties.DisplayMember = "WarehouseName";
            cmbTargetWarehouse.Properties.ValueMember = "WarehouseId";
            cmbTargetWarehouse.Properties.NullText = "Hedef depo seçiniz";
            cmbTargetWarehouse.Properties.PopulateColumns();

            if (cmbTargetWarehouse.Properties.Columns["WarehouseId"] != null)
                cmbTargetWarehouse.Properties.Columns["WarehouseId"].Visible = false;
        }

        private void cmbMovementType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isTransfer = cmbMovementType.Text == "Transfer";

            lblTargetWarehouse.Visible = isTransfer;
            cmbTargetWarehouse.Visible = isTransfer;

            if (!isTransfer)
            {
                cmbTargetWarehouse.EditValue = null;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbProduct.EditValue == null)
            {
                MessageBox.Show("Lütfen ürün seçiniz.");
                return;
            }

            if (cmbWarehouse.EditValue == null)
            {
                MessageBox.Show("Lütfen kaynak depo seçiniz.");
                return;
            }

            if (cmbMovementType.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen hareket türü seçiniz.");
                return;
            }

            if (UserSession.UserId <= 0)
            {
                MessageBox.Show(
                    "Kullanıcı oturumu bulunamadı. Tekrar giriş yapınız.");
                return;
            }

            int productId = Convert.ToInt32(cmbProduct.EditValue);
            int warehouseId = Convert.ToInt32(cmbWarehouse.EditValue);
            int quantity = Convert.ToInt32(spnQuantity.Value);

            string selectedType = cmbMovementType.Text;

            decimal unitPrice = spnUnitPrice.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Miktar sıfırdan büyük olmalıdır.");
                return;
            }

            int? targetWarehouseId = null;

            if (selectedType == "Transfer")
            {
                if (cmbTargetWarehouse.EditValue == null)
                {
                    MessageBox.Show("Lütfen hedef depo seçiniz.");
                    return;
                }

                targetWarehouseId =
                    Convert.ToInt32(cmbTargetWarehouse.EditValue);

                if (warehouseId == targetWarehouseId.Value)
                {
                    MessageBox.Show(
                        "Kaynak depo ve hedef depo aynı olamaz.");
                    return;
                }
            }

            try
            {
                btnSave.Enabled = false;

                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                // Çıkış ve transfer işlemlerinde kaynak stok kontrolü.
                if (selectedType == "Çıkış" ||
                    selectedType == "Transfer")
                {
                    int currentStock = await _context.StockMovements
                        .Where(x =>
                            x.ProductId == productId &&
                            x.WarehouseId == warehouseId)
                        .SumAsync(x =>
                            x.MovementType == "IN" ||
                            x.MovementType == "TRANSFER_IN"
                                ? x.Quantity
                                : x.MovementType == "OUT" ||
                                  x.MovementType == "TRANSFER_OUT"
                                    ? -x.Quantity
                                    : 0);

                    if (quantity > currentStock)
                    {
                        await transaction.RollbackAsync();

                        MessageBox.Show(
                            $"Yetersiz stok!\n\n" +
                            $"Mevcut stok: {currentStock}\n" +
                            $"İstenen miktar: {quantity}\n\n" +
                            "İşlem gerçekleştirilemedi.",
                            "Stok Yetersiz",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                string referenceNumber =
                    string.IsNullOrWhiteSpace(txtReferenceNumber.Text)
                        ? string.Empty
                        : txtReferenceNumber.Text.Trim();

                string description =
                    string.IsNullOrWhiteSpace(memoDescription.Text)
                        ? string.Empty
                        : memoDescription.Text.Trim();

                if (selectedType == "Giriş")
                {
                    var movement = new StockMovement
                    {
                        ProductId = productId,
                        WarehouseId = warehouseId,
                        MovementType = "IN",
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        MovementDate = DateTime.Now,
                        ReferenceNumber = string.IsNullOrWhiteSpace(referenceNumber)
                            ? null
                            : referenceNumber,
                        Description = string.IsNullOrWhiteSpace(description)
                            ? null
                            : description,
                        CreatedBy = UserSession.UserId
                    };

                    _context.StockMovements.Add(movement);
                }
                else if (selectedType == "Çıkış")
                {
                    var movement = new StockMovement
                    {
                        ProductId = productId,
                        WarehouseId = warehouseId,
                        MovementType = "OUT",
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        MovementDate = DateTime.Now,
                        ReferenceNumber = string.IsNullOrWhiteSpace(referenceNumber)
                            ? null
                            : referenceNumber,
                        Description = string.IsNullOrWhiteSpace(description)
                            ? null
                            : description,
                        CreatedBy = UserSession.UserId
                    };

                    _context.StockMovements.Add(movement);
                }
                else if (selectedType == "Transfer")
                {
                    // Kaynak depodan çıkış.
                    var transferOut = new StockMovement
                    {
                        ProductId = productId,
                        WarehouseId = warehouseId,
                        MovementType = "TRANSFER_OUT",
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        MovementDate = DateTime.Now,
                        ReferenceNumber = string.IsNullOrWhiteSpace(referenceNumber)
                            ? null
                            : referenceNumber,
                        Description = "Transfer çıkışı. " + description,
                        CreatedBy = UserSession.UserId
                    };

                    // Hedef depoya giriş.
                    var transferIn = new StockMovement
                    {
                        ProductId = productId,
                        WarehouseId = targetWarehouseId!.Value,
                        MovementType = "TRANSFER_IN",
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        MovementDate = DateTime.Now,
                        ReferenceNumber = string.IsNullOrWhiteSpace(referenceNumber)
                            ? null
                            : referenceNumber,
                        Description = "Transfer girişi. " + description,
                        CreatedBy = UserSession.UserId
                    };

                    _context.StockMovements.AddRange(
                        transferOut,
                        transferIn);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                MessageBox.Show(
                    selectedType == "Transfer"
                        ? "Depolar arası transfer başarıyla tamamlandı."
                        : "Stok hareketi başarıyla kaydedildi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                string errorMessage =
                    ex.InnerException?.Message ?? ex.Message;

                MessageBox.Show(
                    "Stok hareketi kaydedilemedi.\n\nHata Detayı:\n" +
                    errorMessage,
                    "Veritabanı Hatası",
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
