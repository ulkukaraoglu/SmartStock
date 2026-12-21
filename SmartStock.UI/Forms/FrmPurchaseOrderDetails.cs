
using System;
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
    public partial class FrmPurchaseOrderDetails : Form
    {
        private int _purchaseOrderId;

        public FrmPurchaseOrderDetails()
        {
            InitializeComponent();

            btnClose.Click += btnClose_Click;
            btnReceive.Click += btnReceive_Click;
        }

        public FrmPurchaseOrderDetails(int purchaseOrderId) : this()
        {
            _purchaseOrderId = purchaseOrderId;

            Load += async (s, e) =>
                await LoadOrderDetailsAsync();
        }

        private async Task LoadOrderDetailsAsync()
        {
            try
            {
                using var dbContext = CreateDbContext();

                var order = await dbContext.PurchaseOrders
                    .AsNoTracking()
                    .Where(p => p.PurchaseOrderId == _purchaseOrderId)
                    .Select(p => new
                    {
                        p.OrderNumber,
                        SupplierName = p.Supplier!.SupplierName,
                        WarehouseName = p.Warehouse!.WarehouseName,
                        p.OrderDate,
                        p.ExpectedDate,
                        p.Status,
                        CreatorName = p.Creator!.FullName,
                        p.TotalAmount,

                        Details = p.Details.Select(d => new
                        {
                            d.DetailId,
                            d.ProductId,
                            d.Product!.ProductCode,
                            ProductName = d.Product.ProductName,
                            d.Quantity,
                            d.ReceivedQuantity,
                            d.UnitPrice
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (order == null)
                {
                    MessageBox.Show("Sipariş bulunamadı.");
                    Close();
                    return;
                }

                lblOrderNumber.Text = "Sipariş No: " + order.OrderNumber;
                lblSupplier.Text = "Tedarikçi: " + order.SupplierName;
                lblWarehouse.Text = "Depo: " + order.WarehouseName;

                lblOrderDate.Text =
                    "Sipariş Tarihi: " +
                    order.OrderDate.ToString("dd.MM.yyyy");

                lblExpectedDate.Text =
                    "Beklenen Teslim: " +
                    (order.ExpectedDate.HasValue
                        ? order.ExpectedDate.Value.ToString("dd.MM.yyyy")
                        : "Belirtilmedi");

                lblStatus.Text = "Durum: " + order.Status;
                lblCreator.Text = "Oluşturan: " + order.CreatorName;

                var details = order.Details.Select(d => new
                {
                    d.DetailId,
                    d.ProductId,
                    d.ProductCode,
                    d.ProductName,
                    d.Quantity,
                    d.ReceivedQuantity,
                    RemainingQuantity =
                        d.Quantity - d.ReceivedQuantity,
                    d.UnitPrice,
                    LineTotal = d.Quantity * d.UnitPrice
                }).ToList();

                dgvDetails.DataSource = details;

                lblTotal.Text =
                    $"Genel Toplam: {order.TotalAmount:N2} TL";

                bool hasRemaining = details.Any(
                    d => d.RemainingQuantity > 0);

                btnReceive.Enabled = hasRemaining;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sipariş detayları yüklenirken hata oluştu:\n" +
                    ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnReceive_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow == null)
            {
                MessageBox.Show(
                    "Lütfen teslim alınacak ürünü seçiniz.");
                return;
            }

            int detailId = Convert.ToInt32(
                dgvDetails.CurrentRow.Cells["DetailId"].Value);

            string productName = Convert.ToString(
                dgvDetails.CurrentRow.Cells["ProductName"].Value) ?? "";

            int remainingQuantity = Convert.ToInt32(
                dgvDetails.CurrentRow.Cells["RemainingQuantity"].Value);

            if (remainingQuantity <= 0)
            {
                MessageBox.Show(
                    "Bu ürünün teslim alınacak miktarı kalmamış.");
                return;
            }

            int receivedQuantity = ShowQuantityDialog(
                productName,
                remainingQuantity);

            if (receivedQuantity <= 0)
                return;

            if (UserSession.UserId <= 0)
            {
                MessageBox.Show("Kullanıcı oturumu bulunamadı.");
                return;
            }

            try
            {
                btnReceive.Enabled = false;

                using var dbContext = CreateDbContext();

                using var transaction =
                    await dbContext.Database.BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                bool userExists = await dbContext.Users
                    .AnyAsync(u => u.UserId == UserSession.UserId);

                if (!userExists)
                {
                    throw new InvalidOperationException(
                        "Oturum kullanıcısı veritabanında bulunamadı.");
                }

                var order = await dbContext.PurchaseOrders
                    .Include(p => p.Details)
                    .FirstOrDefaultAsync(
                        p => p.PurchaseOrderId == _purchaseOrderId);

                if (order == null)
                {
                    throw new InvalidOperationException(
                        "Sipariş bulunamadı.");
                }

                var detail = order.Details
                    .FirstOrDefault(d => d.DetailId == detailId);

                if (detail == null)
                {
                    throw new InvalidOperationException(
                        "Sipariş ürünü bulunamadı.");
                }

                int currentRemaining =
                    detail.Quantity - detail.ReceivedQuantity;

                if (receivedQuantity > currentRemaining)
                {
                    throw new InvalidOperationException(
                        "Teslim alınan miktar kalan sipariş miktarından fazla olamaz.");
                }

                detail.ReceivedQuantity += receivedQuantity;

                var stockMovement = new StockMovement
                {
                    ProductId = detail.ProductId,
                    WarehouseId = order.WarehouseId,
                    MovementType = "IN",
                    Quantity = receivedQuantity,
                    UnitPrice = detail.UnitPrice,
                    MovementDate = DateTime.Now,
                    ReferenceNumber = order.OrderNumber,
                    Description =
                        "Satın alma siparişi teslimatı: " +
                        order.OrderNumber,
                    CreatedBy = UserSession.UserId
                };

                dbContext.StockMovements.Add(stockMovement);

                bool allReceived = order.Details.All(
                    d => d.ReceivedQuantity >= d.Quantity);

                bool anyReceived = order.Details.Any(
                    d => d.ReceivedQuantity > 0);

                order.Status = allReceived
                    ? "Received"
                    : anyReceived
                        ? "PartiallyReceived"
                        : "Pending";

                await dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                MessageBox.Show(
                    $"{receivedQuantity} adet {productName} başarıyla teslim alındı.",
                    "Teslim Alma Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadOrderDetailsAsync();
            }
            catch (Exception ex)
            {
                // Asıl hata ve bütün iç hata mesajlarını göster.
                string errorDetails = ex.Message;

                Exception? innerException = ex.InnerException;

                while (innerException != null)
                {
                    errorDetails +=
                        "\n\nDetay:\n" + innerException.Message;

                    innerException = innerException.InnerException;
                }

                MessageBox.Show(
                    "Teslim alma işlemi başarısız:\n\n" +
                    errorDetails,
                    "SmartStock - Hata Detayı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnReceive.Enabled = true;
            }
        }

        private int ShowQuantityDialog(
            string productName,
            int remainingQuantity)
        {
            using Form dialog = new Form();

            dialog.Text = "Ürün Teslim Alma";
            dialog.Size = new System.Drawing.Size(380, 200);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;

            Label lblInfo = new Label
            {
                Text = $"{productName}\nKalan miktar: {remainingQuantity}",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(320, 45)
            };

            NumericUpDown nudQuantity = new NumericUpDown
            {
                Location = new System.Drawing.Point(20, 80),
                Size = new System.Drawing.Size(320, 30),
                Minimum = 1,
                Maximum = remainingQuantity,
                Value = remainingQuantity
            };

            Button btnOk = new Button
            {
                Text = "Teslim Al",
                Location = new System.Drawing.Point(140, 125),
                Size = new System.Drawing.Size(100, 30),
                DialogResult = DialogResult.OK
            };

            Button btnCancel = new Button
            {
                Text = "İptal",
                Location = new System.Drawing.Point(250, 125),
                Size = new System.Drawing.Size(90, 30),
                DialogResult = DialogResult.Cancel
            };

            dialog.Controls.Add(lblInfo);
            dialog.Controls.Add(nudQuantity);
            dialog.Controls.Add(btnOk);
            dialog.Controls.Add(btnCancel);

            dialog.AcceptButton = btnOk;
            dialog.CancelButton = btnCancel;

            if (dialog.ShowDialog(this) == DialogResult.OK)
                return Convert.ToInt32(nudQuantity.Value);

            return 0;
        }

        private SmartStockDbContext CreateDbContext()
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

            return new SmartStockDbContext(options);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
