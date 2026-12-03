
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;

namespace SmartStock.UI.Forms
{
    public partial class FrmProductAdd : Form
    {
        public FrmProductAdd()
        {
            InitializeComponent();

            Load += async (s, e) => await LoadFormDataAsync();

            btnSave.Click += btnSave_Click;
        }

        private async Task LoadFormDataAsync()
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

                var categories = await dbContext.Categories
                    .AsNoTracking()
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CategoryName)
                    .Select(c => c.CategoryName)
                    .ToListAsync();

                cmbCategory.Properties.Items.Clear();
                cmbCategory.Properties.Items.AddRange(categories);

                cmbCategory.Properties.TextEditStyle =
                    DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

                cmbUnit.Properties.Items.Clear();
                cmbUnit.Properties.Items.AddRange(
                    new object[] { "Adet", "Paket", "Metre" });

                cmbUnit.Properties.TextEditStyle =
                    DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Form bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string productCode = txtProductCode.Text.Trim();
                string productName = txtProductName.Text.Trim();

                if (string.IsNullOrWhiteSpace(productCode) ||
                    string.IsNullOrWhiteSpace(productName))
                {
                    MessageBox.Show("Ürün kodu ve ürün adı boş bırakılamaz.");
                    return;
                }

                if (cmbCategory.SelectedIndex < 0 ||
                    cmbUnit.SelectedIndex < 0)
                {
                    MessageBox.Show("Lütfen kategori ve birim seçiniz.");
                    return;
                }

                if (!decimal.TryParse(
                    txtPurchasePrice.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal purchasePrice) ||
                    !decimal.TryParse(
                    txtSalePrice.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal salePrice))
                {
                    MessageBox.Show("Fiyat alanlarına geçerli sayısal değer giriniz.");
                    return;
                }

                if (!int.TryParse(
                    txtMinimumStock.Text,
                    out int minimumStock))
                {
                    MessageBox.Show("Minimum stok alanına tam sayı giriniz.");
                    return;
                }

                if (purchasePrice < 0 || salePrice < 0 || minimumStock < 0)
                {
                    MessageBox.Show("Fiyat ve stok değerleri negatif olamaz.");
                    return;
                }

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

                bool codeExists = await dbContext.Products
                    .AnyAsync(p => p.ProductCode == productCode);

                if (codeExists)
                {
                    MessageBox.Show("Bu ürün kodu zaten kayıtlı.");
                    return;
                }

                string categoryName = cmbCategory.SelectedItem.ToString()!;

                var category = await dbContext.Categories
                    .FirstOrDefaultAsync(c => c.CategoryName == categoryName);

                if (category == null)
                {
                    MessageBox.Show("Seçilen kategori bulunamadı.");
                    return;
                }

                var product = new Product
                {
                    ProductCode = productCode,
                    ProductName = productName,
                    CategoryId = category.CategoryId,
                    Unit = cmbUnit.SelectedItem.ToString()!,
                    PurchasePrice = purchasePrice,
                    SalePrice = salePrice,
                    MinimumStock = minimumStock,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                dbContext.Products.Add(product);
                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Ürün başarıyla eklendi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                string errorMessage = ex.ToString();

                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nİÇ HATA:\n" + ex.InnerException.Message;

                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += "\n\nSQL HATASI:\n" +
                            ex.InnerException.InnerException.Message;
                    }
                }

                MessageBox.Show(
                    errorMessage,
                    "SmartStock - Ayrıntılı Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
