
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Data.Repositories;

namespace SmartStock.UI.Forms
{
    public partial class FrmProducts : Form
    {
        public FrmProducts()
        {
            InitializeComponent();

            Load += async (s, e) => await LoadProductsAsync();

            btnAddProduct.Click += btnAddProduct_Click;
            btnRefresh.Click += async (s, e) => await LoadProductsAsync();
            btnEditProduct.Click += btnEditProduct_Click;
            btnDeleteProduct.Click += btnDeleteProduct_Click;
        }

        private async Task LoadProductsAsync()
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

                var repository = new ProductRepository(dbContext);

                var products = await repository.GetAllProductsAsync();

                gridProducts.DataSource = products;

                gridView1.BestFitColumns();
                gridProducts.RefreshDataSource();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürünler yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            using FrmProductAdd frm = new FrmProductAdd();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadProductsAsync();
            }
        }

        private async void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen düzenlemek için bir ürün seçiniz.");
                return;
            }

            object selectedId =
                gridView1.GetFocusedRowCellValue("ProductId");

            if (selectedId == null || selectedId == DBNull.Value)
            {
                MessageBox.Show("Ürün ID bilgisi alınamadı.");
                return;
            }

            int productId = Convert.ToInt32(selectedId);

            using FrmProductEdit frm = new FrmProductEdit(productId);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadProductsAsync();
            }
        }

        private async void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen pasife almak için bir ürün seçiniz.");
                return;
            }

            object selectedId =
                gridView1.GetFocusedRowCellValue("ProductId");

            if (selectedId == null || selectedId == DBNull.Value)
            {
                MessageBox.Show("Ürün ID bilgisi alınamadı.");
                return;
            }

            int productId = Convert.ToInt32(selectedId);

            string productName = Convert.ToString(
                gridView1.GetFocusedRowCellValue("ProductName")) ?? "";

            DialogResult result = MessageBox.Show(
                $"'{productName}' ürününü pasife almak istediğinize emin misiniz?",
                "Ürün Pasife Alma",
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

                var product = await dbContext.Products
                    .FirstOrDefaultAsync(p => p.ProductId == productId);

                if (product == null)
                {
                    MessageBox.Show("Ürün bulunamadı.");
                    return;
                }

                product.IsActive = false;

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Ürün başarıyla pasife alındı.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün pasife alınırken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
