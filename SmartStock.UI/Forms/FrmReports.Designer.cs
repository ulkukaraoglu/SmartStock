
namespace SmartStock.UI.Forms
{
    partial class FrmReports
    {
        private System.ComponentModel.IContainer components = null;

        private DevExpress.XtraEditors.PanelControl pnlMain;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblDescription;

        private DevExpress.XtraEditors.PanelControl pnlFilters;
        private DevExpress.XtraEditors.LabelControl lblStartDate;
        private DevExpress.XtraEditors.LabelControl lblEndDate;
        private DevExpress.XtraEditors.DateEdit dtStartDate;
        private DevExpress.XtraEditors.DateEdit dtEndDate;
        private DevExpress.XtraEditors.SimpleButton btnApplyFilter;
        private DevExpress.XtraEditors.SimpleButton btnClearFilter;

        private DevExpress.XtraEditors.PanelControl pnlTotalProducts;
        private DevExpress.XtraEditors.LabelControl lblTotalProductsTitle;
        private DevExpress.XtraEditors.LabelControl lblTotalProductsValue;

        private DevExpress.XtraEditors.PanelControl pnlCriticalStock;
        private DevExpress.XtraEditors.LabelControl lblCriticalStockTitle;
        private DevExpress.XtraEditors.LabelControl lblCriticalStockValue;

        private DevExpress.XtraEditors.PanelControl pnlStockIn;
        private DevExpress.XtraEditors.LabelControl lblStockInTitle;
        private DevExpress.XtraEditors.LabelControl lblStockInValue;

        private DevExpress.XtraEditors.PanelControl pnlPurchaseAmount;
        private DevExpress.XtraEditors.LabelControl lblPurchaseAmountTitle;
        private DevExpress.XtraEditors.LabelControl lblPurchaseAmountValue;

        private DevExpress.XtraEditors.GroupControl grpStockReport;
        private DevExpress.XtraEditors.GroupControl grpMovementReport;
        private DevExpress.XtraEditors.GroupControl grpPurchaseReport;
        private DevExpress.XtraEditors.GroupControl grpCharts;

        private DevExpress.XtraGrid.GridControl gridStockReport;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewStock;

        private DevExpress.XtraGrid.GridControl gridMovementReport;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewMovements;

        private DevExpress.XtraGrid.GridControl gridPurchaseReport;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewPurchases;

        private DevExpress.XtraCharts.ChartControl chartWarehouseStock;
        private DevExpress.XtraCharts.ChartControl chartMovementAnalysis;
        private DevExpress.XtraCharts.ChartControl chartSupplierPurchases;

        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.SimpleButton btnExportPdf;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMain = new DevExpress.XtraEditors.PanelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblDescription = new DevExpress.XtraEditors.LabelControl();

            this.pnlFilters = new DevExpress.XtraEditors.PanelControl();
            this.lblStartDate = new DevExpress.XtraEditors.LabelControl();
            this.lblEndDate = new DevExpress.XtraEditors.LabelControl();
            this.dtStartDate = new DevExpress.XtraEditors.DateEdit();
            this.dtEndDate = new DevExpress.XtraEditors.DateEdit();
            this.btnApplyFilter = new DevExpress.XtraEditors.SimpleButton();
            this.btnClearFilter = new DevExpress.XtraEditors.SimpleButton();

            this.pnlTotalProducts = new DevExpress.XtraEditors.PanelControl();
            this.lblTotalProductsTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblTotalProductsValue = new DevExpress.XtraEditors.LabelControl();

            this.pnlCriticalStock = new DevExpress.XtraEditors.PanelControl();
            this.lblCriticalStockTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblCriticalStockValue = new DevExpress.XtraEditors.LabelControl();

            this.pnlStockIn = new DevExpress.XtraEditors.PanelControl();
            this.lblStockInTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblStockInValue = new DevExpress.XtraEditors.LabelControl();

            this.pnlPurchaseAmount = new DevExpress.XtraEditors.PanelControl();
            this.lblPurchaseAmountTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblPurchaseAmountValue = new DevExpress.XtraEditors.LabelControl();

            this.grpStockReport = new DevExpress.XtraEditors.GroupControl();
            this.grpMovementReport = new DevExpress.XtraEditors.GroupControl();
            this.grpPurchaseReport = new DevExpress.XtraEditors.GroupControl();
            this.grpCharts = new DevExpress.XtraEditors.GroupControl();

            this.gridStockReport = new DevExpress.XtraGrid.GridControl();
            this.gridViewStock = new DevExpress.XtraGrid.Views.Grid.GridView();

            this.gridMovementReport = new DevExpress.XtraGrid.GridControl();
            this.gridViewMovements = new DevExpress.XtraGrid.Views.Grid.GridView();

            this.gridPurchaseReport = new DevExpress.XtraGrid.GridControl();
            this.gridViewPurchases = new DevExpress.XtraGrid.Views.Grid.GridView();

            this.chartWarehouseStock = new DevExpress.XtraCharts.ChartControl();
            this.chartMovementAnalysis = new DevExpress.XtraCharts.ChartControl();
            this.chartSupplierPurchases = new DevExpress.XtraCharts.ChartControl();

            this.btnExportExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnExportPdf = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.pnlMain)).BeginInit();
            this.pnlMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlFilters)).BeginInit();
            this.pnlFilters.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlTotalProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCriticalStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlStockIn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlPurchaseAmount)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.grpStockReport)).BeginInit();
            this.grpStockReport.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.grpMovementReport)).BeginInit();
            this.grpMovementReport.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.grpPurchaseReport)).BeginInit();
            this.grpPurchaseReport.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.grpCharts)).BeginInit();
            this.grpCharts.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.gridStockReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewStock)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.gridMovementReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMovements)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.gridPurchaseReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPurchases)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.chartWarehouseStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMovementAnalysis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSupplierPurchases)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.dtStartDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtEndDate.Properties)).BeginInit();

            this.SuspendLayout();

            // MAIN PANEL
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlMain.Appearance.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlMain.Appearance.Options.UseBackColor = true;
            this.pnlMain.AutoScroll = true;

            // TITLE
            this.lblTitle.Location = new System.Drawing.Point(25, 20);
            this.lblTitle.Text = "Raporlama ve Analiz";
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(40, 55, 75);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseForeColor = true;

            this.lblDescription.Location = new System.Drawing.Point(27, 65);
            this.lblDescription.Text = "Stok, hareket ve satın alma verilerinizi analiz edin.";

            // FILTER PANEL
            this.pnlFilters.Location = new System.Drawing.Point(25, 105);
            this.pnlFilters.Size = new System.Drawing.Size(1325, 75);
            this.pnlFilters.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            this.lblStartDate.Location = new System.Drawing.Point(20, 27);
            this.lblStartDate.Text = "Başlangıç:";

            this.dtStartDate.Location = new System.Drawing.Point(100, 23);
            this.dtStartDate.Size = new System.Drawing.Size(160, 28);
            this.dtStartDate.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[]
                {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
                });

            this.lblEndDate.Location = new System.Drawing.Point(285, 27);
            this.lblEndDate.Text = "Bitiş:";

            this.dtEndDate.Location = new System.Drawing.Point(350, 23);
            this.dtEndDate.Size = new System.Drawing.Size(160, 28);
            this.dtEndDate.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[]
                {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
                });

            this.btnApplyFilter.Location = new System.Drawing.Point(535, 20);
            this.btnApplyFilter.Size = new System.Drawing.Size(120, 35);
            this.btnApplyFilter.Text = "Filtrele";

            this.btnClearFilter.Location = new System.Drawing.Point(665, 20);
            this.btnClearFilter.Size = new System.Drawing.Size(120, 35);
            this.btnClearFilter.Text = "Filtreyi Temizle";

            this.pnlFilters.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblStartDate,
                this.dtStartDate,
                this.lblEndDate,
                this.dtEndDate,
                this.btnApplyFilter,
                this.btnClearFilter
            });

            // KPI CARDS
            ConfigureCard(this.pnlTotalProducts, this.lblTotalProductsTitle,
                this.lblTotalProductsValue, "Toplam Ürün", "0",
                new System.Drawing.Point(25, 200));

            ConfigureCard(this.pnlCriticalStock, this.lblCriticalStockTitle,
                this.lblCriticalStockValue, "Kritik Stok", "0",
                new System.Drawing.Point(355, 200));

            ConfigureCard(this.pnlStockIn, this.lblStockInTitle,
                this.lblStockInValue, "Toplam Stok Girişi", "0",
                new System.Drawing.Point(685, 200));

            ConfigureCard(this.pnlPurchaseAmount, this.lblPurchaseAmountTitle,
                this.lblPurchaseAmountValue, "Satın Alma Tutarı", "0,00 TL",
                new System.Drawing.Point(1015, 200));

            // STOCK REPORT
            this.grpStockReport.Location = new System.Drawing.Point(25, 350);
            this.grpStockReport.Size = new System.Drawing.Size(650, 190);
            this.grpStockReport.Text = "Stok Raporu";
            this.grpStockReport.Controls.Add(this.gridStockReport);

            this.gridStockReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStockReport.MainView = this.gridViewStock;
            this.gridStockReport.ViewCollection.AddRange(
                new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gridViewStock });

            this.gridViewStock.GridControl = this.gridStockReport;
            this.gridViewStock.OptionsBehavior.Editable = false;
            this.gridViewStock.OptionsView.ShowGroupPanel = false;

            // MOVEMENT REPORT
            this.grpMovementReport.Location = new System.Drawing.Point(695, 350);
            this.grpMovementReport.Size = new System.Drawing.Size(655, 190);
            this.grpMovementReport.Text = "Stok Hareket Raporu";
            this.grpMovementReport.Controls.Add(this.gridMovementReport);

            this.gridMovementReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMovementReport.MainView = this.gridViewMovements;
            this.gridMovementReport.ViewCollection.AddRange(
                new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gridViewMovements });

            this.gridViewMovements.GridControl = this.gridMovementReport;
            this.gridViewMovements.OptionsBehavior.Editable = false;
            this.gridViewMovements.OptionsView.ShowGroupPanel = false;

            // PURCHASE REPORT
            this.grpPurchaseReport.Location = new System.Drawing.Point(25, 555);
            this.grpPurchaseReport.Size = new System.Drawing.Size(1325, 175);
            this.grpPurchaseReport.Text = "Satın Alma Raporu";
            this.grpPurchaseReport.Controls.Add(this.gridPurchaseReport);

            this.gridPurchaseReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPurchaseReport.MainView = this.gridViewPurchases;
            this.gridPurchaseReport.ViewCollection.AddRange(
                new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gridViewPurchases });

            this.gridViewPurchases.GridControl = this.gridPurchaseReport;
            this.gridViewPurchases.OptionsBehavior.Editable = false;
            this.gridViewPurchases.OptionsView.ShowGroupPanel = false;

            // CHARTS
            this.grpCharts.Location = new System.Drawing.Point(25, 750);
            this.grpCharts.Size = new System.Drawing.Size(1325, 280);
            this.grpCharts.Text = "Grafiksel Analizler";

            this.chartWarehouseStock.Location = new System.Drawing.Point(10, 35);
            this.chartWarehouseStock.Size = new System.Drawing.Size(425, 230);
            this.chartWarehouseStock.Name = "chartWarehouseStock";

            this.chartMovementAnalysis.Location = new System.Drawing.Point(450, 35);
            this.chartMovementAnalysis.Size = new System.Drawing.Size(425, 230);
            this.chartMovementAnalysis.Name = "chartMovementAnalysis";

            this.chartSupplierPurchases.Location = new System.Drawing.Point(890, 35);
            this.chartSupplierPurchases.Size = new System.Drawing.Size(425, 230);
            this.chartSupplierPurchases.Name = "chartSupplierPurchases";

            this.grpCharts.Controls.Add(this.chartWarehouseStock);
            this.grpCharts.Controls.Add(this.chartMovementAnalysis);
            this.grpCharts.Controls.Add(this.chartSupplierPurchases);

            // BUTTONS
            this.btnExportExcel.Location = new System.Drawing.Point(25, 1050);
            this.btnExportExcel.Size = new System.Drawing.Size(140, 35);
            this.btnExportExcel.Text = "Excel'e Aktar";

            this.btnExportPdf.Location = new System.Drawing.Point(175, 1050);
            this.btnExportPdf.Size = new System.Drawing.Size(140, 35);
            this.btnExportPdf.Text = "PDF'e Aktar";

            this.btnRefresh.Location = new System.Drawing.Point(1075, 1050);
            this.btnRefresh.Size = new System.Drawing.Size(125, 35);
            this.btnRefresh.Text = "Yenile";

            this.btnClose.Location = new System.Drawing.Point(1210, 1050);
            this.btnClose.Size = new System.Drawing.Size(140, 35);
            this.btnClose.Text = "Kapat";

            // ADD CONTROLS
            this.pnlMain.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblTitle,
                this.lblDescription,
                this.pnlFilters,
                this.pnlTotalProducts,
                this.pnlCriticalStock,
                this.pnlStockIn,
                this.pnlPurchaseAmount,
                this.grpStockReport,
                this.grpMovementReport,
                this.grpPurchaseReport,
                this.grpCharts,
                this.btnExportExcel,
                this.btnExportPdf,
                this.btnRefresh,
                this.btnClose
            });

            // FORM
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 900);
            this.Controls.Add(this.pnlMain);
            this.Name = "FrmReports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SmartStock - Raporlama ve Analiz";

            // END INIT
            ((System.ComponentModel.ISupportInitialize)(this.pnlMain)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlFilters)).EndInit();
            this.pnlFilters.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.pnlTotalProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCriticalStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlStockIn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlPurchaseAmount)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.grpStockReport)).EndInit();
            this.grpStockReport.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.grpMovementReport)).EndInit();
            this.grpMovementReport.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.grpPurchaseReport)).EndInit();
            this.grpPurchaseReport.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.grpCharts)).EndInit();
            this.grpCharts.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.gridStockReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewStock)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.gridMovementReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMovements)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.gridPurchaseReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPurchases)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.chartWarehouseStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMovementAnalysis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSupplierPurchases)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.dtStartDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtEndDate.Properties)).EndInit();

            this.ResumeLayout(false);
        }

        private void ConfigureCard(
            DevExpress.XtraEditors.PanelControl panel,
            DevExpress.XtraEditors.LabelControl title,
            DevExpress.XtraEditors.LabelControl value,
            string titleText,
            string valueText,
            System.Drawing.Point location)
        {
            panel.Appearance.BackColor = System.Drawing.Color.White;
            panel.Appearance.Options.UseBackColor = true;
            panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            panel.Location = location;
            panel.Size = new System.Drawing.Size(310, 125);

            title.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            title.Appearance.ForeColor = System.Drawing.Color.FromArgb(80, 90, 105);
            title.Appearance.Options.UseFont = true;
            title.Appearance.Options.UseForeColor = true;
            title.Location = new System.Drawing.Point(20, 20);
            title.Text = titleText;

            value.Appearance.Font = new System.Drawing.Font(
                "Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            value.Appearance.ForeColor = System.Drawing.Color.FromArgb(40, 105, 175);
            value.Appearance.Options.UseFont = true;
            value.Appearance.Options.UseForeColor = true;
            value.Location = new System.Drawing.Point(20, 55);
            value.Text = valueText;

            panel.Controls.Add(title);
            panel.Controls.Add(value);
        }
    }
}
