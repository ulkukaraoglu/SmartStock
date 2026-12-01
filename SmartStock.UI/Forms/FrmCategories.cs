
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
    }
}
