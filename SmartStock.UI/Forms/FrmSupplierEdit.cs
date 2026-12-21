
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;

namespace SmartStock.UI.Forms
{
    public partial class FrmSupplierEdit : Form
    {
        private readonly int _supplierId;

        public FrmSupplierEdit(int supplierId)
        {
            InitializeComponent();

            _supplierId = supplierId;

            Load += async (s, e) => await LoadSupplierAsync();

            btnUpdate.Click += btnUpdate_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private async Task LoadSupplierAsync()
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

                var supplier = await dbContext.Suppliers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.SupplierId == _supplierId);

                if (supplier == null)
                {
                    MessageBox.Show(
                        "Tedarikçi bulunamadı.",
                        "SmartStock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                txtSupplierName.Text = supplier.SupplierName;
                txtContactPerson.Text = supplier.ContactPerson ?? "";
                txtPhone.Text = supplier.Phone ?? "";
                txtEmail.Text = supplier.Email ?? "";
                txtAddress.Text = supplier.Address ?? "";
                txtTaxNumber.Text = supplier.TaxNumber ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            string supplierName = txtSupplierName.Text.Trim();
            string contactPerson = txtContactPerson.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            string taxNumber = txtTaxNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(supplierName))
            {
                MessageBox.Show(
                    "Lütfen tedarikçi adını giriniz.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSupplierName.Focus();
                return;
            }

            if (supplierName.Length > 150)
            {
                MessageBox.Show("Tedarikçi adı en fazla 150 karakter olabilir.");
                txtSupplierName.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    var mailAddress = new System.Net.Mail.MailAddress(email);

                    if (mailAddress.Address != email)
                        throw new FormatException();
                }
                catch
                {
                    MessageBox.Show(
                        "Lütfen geçerli bir e-posta adresi giriniz.",
                        "SmartStock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtEmail.Focus();
                    return;
                }
            }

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

                bool exists = await dbContext.Suppliers
                    .AnyAsync(s =>
                        s.SupplierId != _supplierId &&
                        s.SupplierName.ToLower() == supplierName.ToLower());

                if (exists)
                {
                    MessageBox.Show(
                        "Bu isimde başka bir tedarikçi zaten kayıtlı.",
                        "SmartStock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtSupplierName.Focus();
                    return;
                }

                var supplier = await dbContext.Suppliers
                    .FirstOrDefaultAsync(s => s.SupplierId == _supplierId);

                if (supplier == null)
                {
                    MessageBox.Show("Tedarikçi bulunamadı.");
                    return;
                }

                supplier.SupplierName = supplierName;
                supplier.ContactPerson = string.IsNullOrWhiteSpace(contactPerson) ? null : contactPerson;
                supplier.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone;
                supplier.Email = string.IsNullOrWhiteSpace(email) ? null : email;
                supplier.Address = string.IsNullOrWhiteSpace(address) ? null : address;
                supplier.TaxNumber = string.IsNullOrWhiteSpace(taxNumber) ? null : taxNumber;

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Tedarikçi bilgileri başarıyla güncellendi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi güncellenirken hata oluştu:\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
