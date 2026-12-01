using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;
using System.Linq;

namespace SmartStock.UI.Forms
{
    public partial class FrmProductEdit : Form
    {
        private readonly int _productId;

        public FrmProductEdit(int productId)
        {
            InitializeComponent();

            _productId = productId;

            Load += async (s, e) => await LoadFormDataAsync();

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private DbContextOptions<SmartStockDbContext> GetDbOptions()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString = configuration
                .GetConnectionString("SmartStockConnection")!;

            return new DbContextOptionsBuilder<SmartStockDbContext>()
                .UseSqlServer(connectionString)
                .Options;
        }

        private async Task LoadFormDataAsync()
        {
            try
            {
                using var dbContext = new SmartStockDbContext(GetDbOptions());

                var categories = await dbContext.Categories
                    .AsNoTracking()
                    .OrderBy(c => c.CategoryName)
                    .ToListAsync();

                cmbCategory.Properties.Items.Clear();
                cmbCategory.Properties.Items.AddRange(
                    categories.Select(c => c.CategoryName).ToArray());

                cmbCategory.Properties.TextEditStyle =
                    DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

                cmbUnit.Properties.Items.Clear();
                cmbUnit.Properties.Items.AddRange(
                    new object[] { "Adet", "Paket", "Metre" });

                cmbUnit.Properties.TextEditStyle =
                    DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

                var product = await dbContext.Products
                    .AsNoTracking()
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.ProductId == _productId);

                if (product == null)
                {
                    MessageBox.Show("Ürün bulunamadı.");
                    Close();
                    return;
                }

                txtProductCode.Text = product.ProductCode;
                txtProductName.Text = product.ProductName;
                cmbCategory.SelectedItem = product.Category?.CategoryName;
                cmbUnit.SelectedItem = product.Unit;
                txtPurchasePrice.Text = product.PurchasePrice.ToString(CultureInfo.CurrentCulture);
                txtSalePrice.Text = product.SalePrice.ToString(CultureInfo.CurrentCulture);
                txtMinimumStock.Text = product.MinimumStock.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün bilgileri yüklenirken hata oluştu:\n" + ex.Message,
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
                    MessageBox.Show("Ürün kodu ve adı boş bırakılamaz.");
                    return;
                }

                if (cmbCategory.SelectedIndex < 0 ||
                    cmbUnit.SelectedIndex < 0)
                {
                    MessageBox.Show("Kategori ve birim seçiniz.");
                    return;
                }

                if (!decimal.TryParse(txtPurchasePrice.Text, NumberStyles.Number,
                        CultureInfo.CurrentCulture, out decimal purchasePrice) ||
                    !decimal.TryParse(txtSalePrice.Text, NumberStyles.Number,
                        CultureInfo.CurrentCulture, out decimal salePrice))
                {
                    MessageBox.Show("Geçerli fiyat değerleri giriniz.");
                    return;
                }

                if (!int.TryParse(txtMinimumStock.Text, out int minimumStock))
                {
                    MessageBox.Show("Minimum stok tam sayı olmalıdır.");
                    return;
                }

                if (purchasePrice < 0 || salePrice < 0 || minimumStock < 0)
                {
                    MessageBox.Show("Negatif değer girilemez.");
                    return;
                }

                using var dbContext = new SmartStockDbContext(GetDbOptions());

                bool codeExists = await dbContext.Products.AnyAsync(
                    p => p.ProductCode == productCode &&
                         p.ProductId != _productId);

                if (codeExists)
                {
                    MessageBox.Show("Bu ürün kodu başka bir üründe kullanılıyor.");
                    return;
                }

                var product = await dbContext.Products
                    .FirstOrDefaultAsync(p => p.ProductId == _productId);

                if (product == null)
                {
                    MessageBox.Show("Güncellenecek ürün bulunamadı.");
                    return;
                }

                string categoryName = cmbCategory.SelectedItem.ToString()!;

                var category = await dbContext.Categories
                    .FirstOrDefaultAsync(c => c.CategoryName == categoryName);

                if (category == null)
                {
                    MessageBox.Show("Kategori bulunamadı.");
                    return;
                }

                product.ProductCode = productCode;
                product.ProductName = productName;
                product.CategoryId = category.CategoryId;
                product.Unit = cmbUnit.SelectedItem.ToString()!;
                product.PurchasePrice = purchasePrice;
                product.SalePrice = salePrice;
                product.MinimumStock = minimumStock;

                await dbContext.SaveChangesAsync();

                MessageBox.Show("Ürün başarıyla güncellendi.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün güncellenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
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
