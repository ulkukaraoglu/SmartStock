
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartStock.Data.Context;
using SmartStock.Data.Repositories;

namespace SmartStock.UI.Forms
{
    public partial class FrmStockMovements : Form
    {
        private readonly SmartStockDbContext _context;
        private readonly StockMovementRepository _repository;

        public FrmStockMovements()
        {
            InitializeComponent();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var options = new DbContextOptionsBuilder<SmartStockDbContext>()
                .UseSqlServer(configuration.GetConnectionString("SmartStockConnection"))
                .Options;

            _context = new SmartStockDbContext(options);
            _repository = new StockMovementRepository(_context);

            Load += FrmStockMovements_Load;

            btnRefresh.Click += btnRefresh_Click;
            btnAddMovement.Click += btnAddMovement_Click;
        }

        private async void FrmStockMovements_Load(object sender, EventArgs e)
        {
            await LoadMovementsAsync();
        }

        private async Task LoadMovementsAsync()
        {
            try
            {
                var movements = await _repository.GetAllMovementsAsync();

                gridMovements.DataSource = movements;

                gridView1.BestFitColumns();

                if (gridView1.Columns["UnitPrice"] != null)
                {
                    gridView1.Columns["UnitPrice"].DisplayFormat.FormatType =
                        DevExpress.Utils.FormatType.Numeric;

                    gridView1.Columns["UnitPrice"].DisplayFormat.FormatString = "n2";
                }

                if (gridView1.Columns["MovementDate"] != null)
                {
                    gridView1.Columns["MovementDate"].DisplayFormat.FormatType =
                        DevExpress.Utils.FormatType.DateTime;

                    gridView1.Columns["MovementDate"].DisplayFormat.FormatString =
                        "dd.MM.yyyy HH:mm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok hareketleri yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadMovementsAsync();
        }

        private async void btnAddMovement_Click(object sender, EventArgs e)
        {
            using FrmStockMovementAdd frm = new FrmStockMovementAdd();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadMovementsAsync();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
