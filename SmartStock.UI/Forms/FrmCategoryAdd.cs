
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;

namespace SmartStock.UI.Forms
{
    public partial class FrmCategoryAdd : Form
    {
        public FrmCategoryAdd()
        {
            InitializeComponent();

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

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

                bool categoryExists = await dbContext.Categories
                    .AnyAsync(c => c.CategoryName.ToLower() == categoryName.ToLower());

                if (categoryExists)
                {
                    MessageBox.Show("Bu kategori zaten kayıtlı.");
                    return;
                }

                var category = new Category
                {
                    CategoryName = categoryName,
                    IsActive = true
                };

                dbContext.Categories.Add(category);
                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Kategori başarıyla eklendi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategori eklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    btnSave.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
