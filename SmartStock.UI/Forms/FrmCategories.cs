
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;

namespace SmartStock.UI.Forms
{
    public partial class FrmCategories : Form
    {
        public FrmCategories()
        {
            InitializeComponent();

            Load += async (s, e) => await LoadCategoriesAsync();

            btnRefresh.Click += async (s, e) =>
                await LoadCategoriesAsync();

            btnAddCategory.Click += btnAddCategory_Click;
            btnEditCategory.Click += btnEditCategory_Click;
            btnDeleteCategory.Click += btnDeleteCategory_Click;
        }

        private async Task LoadCategoriesAsync()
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
                    .OrderBy(c => c.CategoryName)
                    .Select(c => new
                    {
                        c.CategoryId,
                        c.CategoryName,
                        Status = c.IsActive ? "Aktif" : "Pasif"
                    })
                    .ToListAsync();

                gridCategories.DataSource = categories;

                gridView1.BestFitColumns();
                gridCategories.RefreshDataSource();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategoriler yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddCategory_Click(object sender, EventArgs e)
        {
            using FrmCategoryAdd frm = new FrmCategoryAdd();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadCategoriesAsync();
            }
        }

        private async void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz kategoriyi seçiniz.");
                return;
            }

            object categoryIdValue =
                gridView1.GetFocusedRowCellValue("CategoryId");

            if (categoryIdValue == null ||
                categoryIdValue == DBNull.Value)
            {
                MessageBox.Show("Kategori bilgisi alınamadı.");
                return;
            }

            int categoryId = Convert.ToInt32(categoryIdValue);

            using FrmCategoryEdit frm = new FrmCategoryEdit(categoryId);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadCategoriesAsync();
            }
        }

        private async void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Lütfen pasife almak istediğiniz kategoriyi seçiniz.");
                return;
            }

            object categoryIdValue =
                gridView1.GetFocusedRowCellValue("CategoryId");

            if (categoryIdValue == null ||
                categoryIdValue == DBNull.Value)
            {
                MessageBox.Show("Kategori bilgisi alınamadı.");
                return;
            }

            int categoryId = Convert.ToInt32(categoryIdValue);

            string categoryName =
                Convert.ToString(
                    gridView1.GetFocusedRowCellValue("CategoryName")) ?? "";

            DialogResult result = MessageBox.Show(
                $"'{categoryName}' kategorisini pasife almak istediğinize emin misiniz?",
                "Kategori Pasife Alma",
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

                var category = await dbContext.Categories
                    .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

                if (category == null)
                {
                    MessageBox.Show("Kategori bulunamadı.");
                    return;
                }

                if (!category.IsActive)
                {
                    MessageBox.Show("Bu kategori zaten pasif durumda.");
                    return;
                }

                category.IsActive = false;

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Kategori başarıyla pasife alındı.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategori pasife alınırken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
