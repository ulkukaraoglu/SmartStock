
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;

namespace SmartStock.UI.Forms
{
    public partial class FrmCategoryEdit : Form
    {
        private readonly int _categoryId;

        public FrmCategoryEdit(int categoryId)
        {
            InitializeComponent();

            _categoryId = categoryId;

            btnUpdate.Click += btnUpdate_Click;
            btnCancel.Click += btnCancel_Click;

            Load += async (s, e) => await LoadCategoryAsync();
        }

        private async Task LoadCategoryAsync()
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

                var category = await dbContext.Categories
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CategoryId == _categoryId);

                if (category == null)
                {
                    MessageBox.Show("Kategori bulunamadı.");
                    Close();
                    return;
                }

                txtCategoryName.Text = category.CategoryName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategori bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            btnUpdate.Enabled = false;

            try
            {
                string categoryName = txtCategoryName.Text.Trim();

                if (string.IsNullOrWhiteSpace(categoryName))
                {
                    MessageBox.Show("Kategori adı boş bırakılamaz.");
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

                var category = await dbContext.Categories
                    .FirstOrDefaultAsync(c => c.CategoryId == _categoryId);

                if (category == null)
                {
                    MessageBox.Show("Güncellenecek kategori bulunamadı.");
                    return;
                }

                bool nameExists = await dbContext.Categories
                    .AnyAsync(c =>
                        c.CategoryId != _categoryId &&
                        c.CategoryName.ToLower() == categoryName.ToLower());

                if (nameExists)
                {
                    MessageBox.Show("Bu kategori adı başka bir kayıtta kullanılıyor.");
                    return;
                }

                category.CategoryName = categoryName;

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Kategori başarıyla güncellendi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategori güncellenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    btnUpdate.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
