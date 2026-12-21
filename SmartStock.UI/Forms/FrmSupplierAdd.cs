
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;

namespace SmartStock.UI.Forms
{
    public partial class FrmSupplierAdd : Form
    {
        public FrmSupplierAdd()
        {
            InitializeComponent();

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string supplierName = txtSupplierName.Text.Trim();
            string contactPerson = txtContactPerson.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            string taxNumber = txtTaxNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(supplierName))
            {
                MessageBox.Show("Lütfen tedarikçi adını giriniz.");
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
                        s.SupplierName.ToLower() == supplierName.ToLower());

                if (exists)
                {
                    MessageBox.Show(
                        "Bu tedarikçi adı zaten kayıtlı.",
                        "SmartStock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtSupplierName.Focus();
                    return;
                }

                Supplier supplier = new Supplier
                {
                    SupplierName = supplierName,
                    ContactPerson = string.IsNullOrWhiteSpace(contactPerson) ? null : contactPerson,
                    Phone = string.IsNullOrWhiteSpace(phone) ? null : phone,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email,
                    Address = string.IsNullOrWhiteSpace(address) ? null : address,
                    TaxNumber = string.IsNullOrWhiteSpace(taxNumber) ? null : taxNumber,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                dbContext.Suppliers.Add(supplier);

                await dbContext.SaveChangesAsync();

                MessageBox.Show(
                    "Tedarikçi başarıyla eklendi.",
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçi eklenirken hata oluştu:\n" + ex.Message,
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
