
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Business.Services;
using SmartStock.Data.Context;
using SmartStock.UI.Forms;
using SmartStock.UI.Helpers;

namespace SmartStock.UI
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            try
            {
                btnLogin.Enabled = false;

                using var dbContext = new SmartStockDbContext(
                    new DbContextOptionsBuilder<SmartStockDbContext>()
                        .UseSqlServer(
                            new ConfigurationBuilder()
                                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                                .AddJsonFile("appsettings.json")
                                .Build()
                                .GetConnectionString("SmartStockConnection"))
                        .Options);

                var userService = new UserService(dbContext);

                var user = await userService.LoginAsync(username, password);

                if (user == null)
                {
                    MessageBox.Show(
                        "Kullanıcı adı veya şifre hatalı.",
                        "Giriş Başarısız",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Giriş yapan kullanıcının bilgilerini oturuma aktar.
                UserSession.UserId = user.UserId;
                UserSession.FullName = user.FullName;
                UserSession.Username = user.Username;
                UserSession.RoleId = user.RoleId;

                FrmDashboard dashboard = new FrmDashboard();
                dashboard.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş hatası: " + ex.Message,
                    "SmartStock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
