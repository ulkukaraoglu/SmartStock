
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Business.Services;

namespace SmartStock.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();

                string connectionString = configuration
                    .GetConnectionString("SmartStockConnection")
                    ?? throw new InvalidOperationException(
                        "Veritabanı bağlantısı bulunamadı.");

                var options = new DbContextOptionsBuilder<SmartStockDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                using var dbContext = new SmartStockDbContext(options);

                if (!dbContext.Database.CanConnect())
                    throw new Exception("Veritabanına bağlanılamadı.");

                // İlk Admin hesabını oluştur
                var userService = new UserService(dbContext);

                bool adminExists = dbContext.Users
                    .Any(x => x.RoleId == 1);

                if (!adminExists)
                {
                    string adminPassword = "SmartStock@2026!";

                    bool created = userService.CreateUserAsync(
                        "Sistem Yöneticisi",
                        "admin",
                        adminPassword,
                        null,
                        1
                    ).GetAwaiter().GetResult();

                    if (!created)
                        throw new Exception("Admin hesabı oluşturulamadı.");
                }

                Application.Run(new FrmLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uygulama başlatılırken hata oluştu:\n\n" + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
