namespace SmartStock.UI.Forms
{
    partial class FrmDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new DevExpress.XtraEditors.PanelControl();
            btnUsers = new DevExpress.XtraEditors.SimpleButton();
            btnReports = new DevExpress.XtraEditors.SimpleButton();
            btnPurchases = new DevExpress.XtraEditors.SimpleButton();
            btnStockMovements = new DevExpress.XtraEditors.SimpleButton();
            btnSuppliers = new DevExpress.XtraEditors.SimpleButton();
            btnWarehouses = new DevExpress.XtraEditors.SimpleButton();
            btnCategories = new DevExpress.XtraEditors.SimpleButton();
            btnProducts = new DevExpress.XtraEditors.SimpleButton();
            btnDashboard = new DevExpress.XtraEditors.SimpleButton();
            lblBrand = new DevExpress.XtraEditors.LabelControl();
            pnlHeader = new DevExpress.XtraEditors.PanelControl();
            btnLogout = new DevExpress.XtraEditors.SimpleButton();
            lblCurrentUser = new DevExpress.XtraEditors.LabelControl();
            lblPageTitle = new DevExpress.XtraEditors.LabelControl();
            pnlContent = new DevExpress.XtraEditors.PanelControl();
            gridRecentMovements = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            pnlTotalSuppliers = new DevExpress.XtraEditors.PanelControl();
            lblNumberOfSuppliersValue = new DevExpress.XtraEditors.LabelControl();
            lblNumberOfSuppliers = new DevExpress.XtraEditors.LabelControl();
            pnlLowStock = new DevExpress.XtraEditors.PanelControl();
            lblCriticalStockValue = new DevExpress.XtraEditors.LabelControl();
            lblCriticalStock = new DevExpress.XtraEditors.LabelControl();
            pnlTotalWarehouses = new DevExpress.XtraEditors.PanelControl();
            lblTotalWarehouseValue = new DevExpress.XtraEditors.LabelControl();
            lblTotalWarehouse = new DevExpress.XtraEditors.LabelControl();
            pnlTotalProducts = new DevExpress.XtraEditors.PanelControl();
            lblTotalProductsValue = new DevExpress.XtraEditors.LabelControl();
            lblTotalProductsTitle = new DevExpress.XtraEditors.LabelControl();
            lblDashboardTitle = new DevExpress.XtraEditors.LabelControl();
            btnStockStatus = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlSidebar).BeginInit();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlHeader).BeginInit();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlContent).BeginInit();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRecentMovements).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlTotalSuppliers).BeginInit();
            pnlTotalSuppliers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlLowStock).BeginInit();
            pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlTotalWarehouses).BeginInit();
            pnlTotalWarehouses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlTotalProducts).BeginInit();
            pnlTotalProducts.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Appearance.BackColor = Color.FromArgb(35, 48, 65);
            pnlSidebar.Appearance.Options.UseBackColor = true;
            pnlSidebar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlSidebar.Controls.Add(btnStockStatus);
            pnlSidebar.Controls.Add(btnUsers);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnPurchases);
            pnlSidebar.Controls.Add(btnStockMovements);
            pnlSidebar.Controls.Add(btnSuppliers);
            pnlSidebar.Controls.Add(btnWarehouses);
            pnlSidebar.Controls.Add(btnCategories);
            pnlSidebar.Controls.Add(btnProducts);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 803);
            pnlSidebar.TabIndex = 0;
            // 
            // btnUsers
            // 
            btnUsers.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnUsers.Appearance.Font = new Font("Segoe UI", 10F);
            btnUsers.Appearance.Options.UseBackColor = true;
            btnUsers.Appearance.Options.UseFont = true;
            btnUsers.AppearancePressed.ForeColor = Color.White;
            btnUsers.AppearancePressed.Options.UseForeColor = true;
            btnUsers.Location = new Point(15, 542);
            btnUsers.LookAndFeel.UseDefaultLookAndFeel = false;
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(210, 42);
            btnUsers.TabIndex = 8;
            btnUsers.Text = "Kullanıcı Yönetimi";
            // 
            // btnReports
            // 
            btnReports.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnReports.Appearance.Font = new Font("Segoe UI", 10F);
            btnReports.Appearance.Options.UseBackColor = true;
            btnReports.Appearance.Options.UseFont = true;
            btnReports.AppearancePressed.ForeColor = Color.White;
            btnReports.AppearancePressed.Options.UseForeColor = true;
            btnReports.Location = new Point(15, 494);
            btnReports.LookAndFeel.UseDefaultLookAndFeel = false;
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(210, 42);
            btnReports.TabIndex = 7;
            btnReports.Text = "Raporlar";
            // 
            // btnPurchases
            // 
            btnPurchases.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnPurchases.Appearance.Font = new Font("Segoe UI", 10F);
            btnPurchases.Appearance.Options.UseBackColor = true;
            btnPurchases.Appearance.Options.UseFont = true;
            btnPurchases.AppearancePressed.ForeColor = Color.White;
            btnPurchases.AppearancePressed.Options.UseForeColor = true;
            btnPurchases.Location = new Point(15, 446);
            btnPurchases.LookAndFeel.UseDefaultLookAndFeel = false;
            btnPurchases.Name = "btnPurchases";
            btnPurchases.Size = new Size(210, 42);
            btnPurchases.TabIndex = 6;
            btnPurchases.Text = "Satın Alma";
            // 
            // btnStockMovements
            // 
            btnStockMovements.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnStockMovements.Appearance.Font = new Font("Segoe UI", 10F);
            btnStockMovements.Appearance.Options.UseBackColor = true;
            btnStockMovements.Appearance.Options.UseFont = true;
            btnStockMovements.AppearancePressed.ForeColor = Color.White;
            btnStockMovements.AppearancePressed.Options.UseForeColor = true;
            btnStockMovements.Location = new Point(15, 350);
            btnStockMovements.LookAndFeel.UseDefaultLookAndFeel = false;
            btnStockMovements.Name = "btnStockMovements";
            btnStockMovements.Size = new Size(210, 42);
            btnStockMovements.TabIndex = 5;
            btnStockMovements.Text = "Stok Giriş / Çıkış";
            // 
            // btnSuppliers
            // 
            btnSuppliers.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnSuppliers.Appearance.Font = new Font("Segoe UI", 10F);
            btnSuppliers.Appearance.Options.UseBackColor = true;
            btnSuppliers.Appearance.Options.UseFont = true;
            btnSuppliers.AppearancePressed.ForeColor = Color.White;
            btnSuppliers.AppearancePressed.Options.UseForeColor = true;
            btnSuppliers.Location = new Point(15, 300);
            btnSuppliers.LookAndFeel.UseDefaultLookAndFeel = false;
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(210, 42);
            btnSuppliers.TabIndex = 4;
            btnSuppliers.Text = "Tedarikçi Yönetimi";
            btnSuppliers.Click += btnSuppliers_Click;
            // 
            // btnWarehouses
            // 
            btnWarehouses.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnWarehouses.Appearance.Font = new Font("Segoe UI", 10F);
            btnWarehouses.Appearance.Options.UseBackColor = true;
            btnWarehouses.Appearance.Options.UseFont = true;
            btnWarehouses.AppearancePressed.ForeColor = Color.White;
            btnWarehouses.AppearancePressed.Options.UseForeColor = true;
            btnWarehouses.Location = new Point(15, 250);
            btnWarehouses.LookAndFeel.UseDefaultLookAndFeel = false;
            btnWarehouses.Name = "btnWarehouses";
            btnWarehouses.Size = new Size(210, 42);
            btnWarehouses.TabIndex = 3;
            btnWarehouses.Text = "Depo Yönetimi";
            btnWarehouses.Click += btnWarehouses_Click;
            // 
            // btnCategories
            // 
            btnCategories.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnCategories.Appearance.Font = new Font("Segoe UI", 10F);
            btnCategories.Appearance.Options.UseBackColor = true;
            btnCategories.Appearance.Options.UseFont = true;
            btnCategories.AppearancePressed.ForeColor = Color.White;
            btnCategories.AppearancePressed.Options.UseForeColor = true;
            btnCategories.Location = new Point(15, 200);
            btnCategories.LookAndFeel.UseDefaultLookAndFeel = false;
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(210, 42);
            btnCategories.TabIndex = 2;
            btnCategories.Text = "Kategori Yönetimi";
            btnCategories.Click += btnCategories_Click;
            // 
            // btnProducts
            // 
            btnProducts.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnProducts.Appearance.Font = new Font("Segoe UI", 10F);
            btnProducts.Appearance.Options.UseBackColor = true;
            btnProducts.Appearance.Options.UseFont = true;
            btnProducts.AppearancePressed.ForeColor = Color.White;
            btnProducts.AppearancePressed.Options.UseForeColor = true;
            btnProducts.Location = new Point(15, 150);
            btnProducts.LookAndFeel.UseDefaultLookAndFeel = false;
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(210, 42);
            btnProducts.TabIndex = 1;
            btnProducts.Text = "Ürün Yönetimi";
            btnProducts.Click += btnProducts_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnDashboard.Appearance.Font = new Font("Segoe UI", 10F);
            btnDashboard.Appearance.Options.UseBackColor = true;
            btnDashboard.Appearance.Options.UseFont = true;
            btnDashboard.AppearancePressed.ForeColor = Color.White;
            btnDashboard.AppearancePressed.Options.UseForeColor = true;
            btnDashboard.Location = new Point(15, 100);
            btnDashboard.LookAndFeel.UseDefaultLookAndFeel = false;
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(210, 42);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            // 
            // lblBrand
            // 
            lblBrand.Appearance.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBrand.Appearance.ForeColor = Color.White;
            lblBrand.Appearance.Options.UseFont = true;
            lblBrand.Appearance.Options.UseForeColor = true;
            lblBrand.Location = new Point(25, 30);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(180, 45);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "SmartStock";
            // 
            // pnlHeader
            // 
            pnlHeader.Appearance.BackColor = Color.White;
            pnlHeader.Appearance.Options.UseBackColor = true;
            pnlHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(lblCurrentUser);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(240, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1142, 75);
            pnlHeader.TabIndex = 1;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(998, 17);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(118, 36);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Çıkış Yap";
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCurrentUser.Appearance.Font = new Font("Segoe UI", 10F);
            lblCurrentUser.Appearance.ForeColor = Color.FromArgb(70, 80, 95);
            lblCurrentUser.Appearance.Options.UseFont = true;
            lblCurrentUser.Appearance.Options.UseForeColor = true;
            lblCurrentUser.Location = new Point(821, 24);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(152, 23);
            lblCurrentUser.TabIndex = 1;
            lblCurrentUser.Text = "Hoş geldiniz, Admin";
            // 
            // lblPageTitle
            // 
            lblPageTitle.Appearance.Font = new Font("Segoe UI", 16F);
            lblPageTitle.Appearance.ForeColor = Color.FromArgb(40, 55, 75);
            lblPageTitle.Appearance.Options.UseFont = true;
            lblPageTitle.Appearance.Options.UseForeColor = true;
            lblPageTitle.Location = new Point(25, 22);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(136, 37);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Genel Bakış";
            // 
            // pnlContent
            // 
            pnlContent.Appearance.BackColor = Color.FromArgb(245, 247, 250);
            pnlContent.Appearance.Options.UseBackColor = true;
            pnlContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlContent.Controls.Add(gridRecentMovements);
            pnlContent.Controls.Add(pnlTotalSuppliers);
            pnlContent.Controls.Add(pnlLowStock);
            pnlContent.Controls.Add(pnlTotalWarehouses);
            pnlContent.Controls.Add(pnlTotalProducts);
            pnlContent.Controls.Add(lblDashboardTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(240, 75);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1142, 728);
            pnlContent.TabIndex = 2;
            // 
            // gridRecentMovements
            // 
            gridRecentMovements.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridRecentMovements.Location = new Point(25, 250);
            gridRecentMovements.MainView = gridView1;
            gridRecentMovements.Name = "gridRecentMovements";
            gridRecentMovements.Size = new Size(1050, 350);
            gridRecentMovements.TabIndex = 5;
            gridRecentMovements.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2, gridColumn3, gridColumn4, gridColumn5 });
            gridView1.GridControl = gridRecentMovements;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "Ürün Adı";
            gridColumn1.FieldName = "ProductName";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 94;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "Hareket Türü";
            gridColumn2.FieldName = "MovementType";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 94;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "Miktar";
            gridColumn3.FieldName = "Quantity";
            gridColumn3.MinWidth = 25;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 94;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "Depo";
            gridColumn4.FieldName = "WarehouseName";
            gridColumn4.MinWidth = 25;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 3;
            gridColumn4.Width = 94;
            // 
            // gridColumn5
            // 
            gridColumn5.Caption = "İşlem Tarihi";
            gridColumn5.FieldName = "MovementDate";
            gridColumn5.MinWidth = 25;
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;
            gridColumn5.Width = 94;
            // 
            // pnlTotalSuppliers
            // 
            pnlTotalSuppliers.Appearance.BackColor = Color.White;
            pnlTotalSuppliers.Appearance.Options.UseBackColor = true;
            pnlTotalSuppliers.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlTotalSuppliers.Controls.Add(lblNumberOfSuppliersValue);
            pnlTotalSuppliers.Controls.Add(lblNumberOfSuppliers);
            pnlTotalSuppliers.Location = new Point(805, 80);
            pnlTotalSuppliers.Name = "pnlTotalSuppliers";
            pnlTotalSuppliers.Size = new Size(240, 125);
            pnlTotalSuppliers.TabIndex = 4;
            // 
            // lblNumberOfSuppliersValue
            // 
            lblNumberOfSuppliersValue.Appearance.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblNumberOfSuppliersValue.Appearance.ForeColor = Color.FromArgb(40, 105, 175);
            lblNumberOfSuppliersValue.Appearance.Options.UseFont = true;
            lblNumberOfSuppliersValue.Appearance.Options.UseForeColor = true;
            lblNumberOfSuppliersValue.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblNumberOfSuppliersValue.Location = new Point(20, 55);
            lblNumberOfSuppliersValue.Name = "lblNumberOfSuppliersValue";
            lblNumberOfSuppliersValue.Size = new Size(21, 50);
            lblNumberOfSuppliersValue.TabIndex = 1;
            lblNumberOfSuppliersValue.Text = "4";
            // 
            // lblNumberOfSuppliers
            // 
            lblNumberOfSuppliers.Appearance.Font = new Font("Segoe UI", 10F);
            lblNumberOfSuppliers.Appearance.Options.UseFont = true;
            lblNumberOfSuppliers.Location = new Point(20, 20);
            lblNumberOfSuppliers.Name = "lblNumberOfSuppliers";
            lblNumberOfSuppliers.Size = new Size(113, 23);
            lblNumberOfSuppliers.TabIndex = 0;
            lblNumberOfSuppliers.Text = "Tedarikçi Sayısı";
            // 
            // pnlLowStock
            // 
            pnlLowStock.Appearance.BackColor = Color.White;
            pnlLowStock.Appearance.Options.UseBackColor = true;
            pnlLowStock.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlLowStock.Controls.Add(lblCriticalStockValue);
            pnlLowStock.Controls.Add(lblCriticalStock);
            pnlLowStock.Location = new Point(545, 80);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(240, 125);
            pnlLowStock.TabIndex = 3;
            // 
            // lblCriticalStockValue
            // 
            lblCriticalStockValue.Appearance.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCriticalStockValue.Appearance.ForeColor = Color.FromArgb(40, 105, 175);
            lblCriticalStockValue.Appearance.Options.UseFont = true;
            lblCriticalStockValue.Appearance.Options.UseForeColor = true;
            lblCriticalStockValue.Location = new Point(20, 55);
            lblCriticalStockValue.Name = "lblCriticalStockValue";
            lblCriticalStockValue.Size = new Size(21, 50);
            lblCriticalStockValue.TabIndex = 1;
            lblCriticalStockValue.Text = "0";
            // 
            // lblCriticalStock
            // 
            lblCriticalStock.Appearance.Font = new Font("Segoe UI", 10F);
            lblCriticalStock.Appearance.Options.UseFont = true;
            lblCriticalStock.Location = new Point(20, 20);
            lblCriticalStock.Name = "lblCriticalStock";
            lblCriticalStock.Size = new Size(77, 23);
            lblCriticalStock.TabIndex = 0;
            lblCriticalStock.Text = "Kritik Stok";
            // 
            // pnlTotalWarehouses
            // 
            pnlTotalWarehouses.Appearance.BackColor = Color.White;
            pnlTotalWarehouses.Appearance.Options.UseBackColor = true;
            pnlTotalWarehouses.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlTotalWarehouses.Controls.Add(lblTotalWarehouseValue);
            pnlTotalWarehouses.Controls.Add(lblTotalWarehouse);
            pnlTotalWarehouses.Location = new Point(285, 80);
            pnlTotalWarehouses.Name = "pnlTotalWarehouses";
            pnlTotalWarehouses.Size = new Size(240, 125);
            pnlTotalWarehouses.TabIndex = 2;
            // 
            // lblTotalWarehouseValue
            // 
            lblTotalWarehouseValue.Appearance.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTotalWarehouseValue.Appearance.ForeColor = Color.FromArgb(40, 105, 175);
            lblTotalWarehouseValue.Appearance.Options.UseFont = true;
            lblTotalWarehouseValue.Appearance.Options.UseForeColor = true;
            lblTotalWarehouseValue.Location = new Point(20, 55);
            lblTotalWarehouseValue.Name = "lblTotalWarehouseValue";
            lblTotalWarehouseValue.Size = new Size(21, 50);
            lblTotalWarehouseValue.TabIndex = 1;
            lblTotalWarehouseValue.Text = "2";
            // 
            // lblTotalWarehouse
            // 
            lblTotalWarehouse.Appearance.Font = new Font("Segoe UI", 10F);
            lblTotalWarehouse.Appearance.Options.UseFont = true;
            lblTotalWarehouse.Location = new Point(20, 20);
            lblTotalWarehouse.Name = "lblTotalWarehouse";
            lblTotalWarehouse.Size = new Size(103, 23);
            lblTotalWarehouse.TabIndex = 0;
            lblTotalWarehouse.Text = "Toplam Depo";
            // 
            // pnlTotalProducts
            // 
            pnlTotalProducts.Appearance.BackColor = Color.White;
            pnlTotalProducts.Appearance.Options.UseBackColor = true;
            pnlTotalProducts.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlTotalProducts.Controls.Add(lblTotalProductsValue);
            pnlTotalProducts.Controls.Add(lblTotalProductsTitle);
            pnlTotalProducts.Location = new Point(25, 80);
            pnlTotalProducts.Name = "pnlTotalProducts";
            pnlTotalProducts.Size = new Size(240, 125);
            pnlTotalProducts.TabIndex = 1;
            // 
            // lblTotalProductsValue
            // 
            lblTotalProductsValue.Appearance.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTotalProductsValue.Appearance.ForeColor = Color.FromArgb(40, 105, 175);
            lblTotalProductsValue.Appearance.Options.UseFont = true;
            lblTotalProductsValue.Appearance.Options.UseForeColor = true;
            lblTotalProductsValue.Location = new Point(20, 55);
            lblTotalProductsValue.Name = "lblTotalProductsValue";
            lblTotalProductsValue.Size = new Size(42, 50);
            lblTotalProductsValue.TabIndex = 1;
            lblTotalProductsValue.Text = "10";
            // 
            // lblTotalProductsTitle
            // 
            lblTotalProductsTitle.Appearance.Font = new Font("Segoe UI", 10F);
            lblTotalProductsTitle.Appearance.Options.UseFont = true;
            lblTotalProductsTitle.Location = new Point(20, 20);
            lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            lblTotalProductsTitle.Size = new Size(100, 23);
            lblTotalProductsTitle.TabIndex = 0;
            lblTotalProductsTitle.Text = "Toplam Ürün";
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.Appearance.Font = new Font("Segoe UI", 16F);
            lblDashboardTitle.Appearance.ForeColor = Color.FromArgb(40, 55, 75);
            lblDashboardTitle.Appearance.Options.UseFont = true;
            lblDashboardTitle.Appearance.Options.UseForeColor = true;
            lblDashboardTitle.Location = new Point(25, 25);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(231, 37);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Stok Genel Durumu";
            // 
            // btnStockStatus
            // 
            btnStockStatus.Appearance.BackColor = Color.FromArgb(55, 75, 100);
            btnStockStatus.Appearance.Font = new Font("Segoe UI", 10F);
            btnStockStatus.Appearance.Options.UseBackColor = true;
            btnStockStatus.Appearance.Options.UseFont = true;
            btnStockStatus.AppearancePressed.ForeColor = Color.White;
            btnStockStatus.AppearancePressed.Options.UseForeColor = true;
            btnStockStatus.Location = new Point(15, 398);
            btnStockStatus.LookAndFeel.UseDefaultLookAndFeel = false;
            btnStockStatus.Name = "btnStockStatus";
            btnStockStatus.Size = new Size(210, 42);
            btnStockStatus.TabIndex = 9;
            btnStockStatus.Text = "Stok Durumu";
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1382, 803);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Name = "FrmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SmartStock - Yönetim Paneli";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pnlSidebar).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlHeader).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlContent).EndInit();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridRecentMovements).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlTotalSuppliers).EndInit();
            pnlTotalSuppliers.ResumeLayout(false);
            pnlTotalSuppliers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlLowStock).EndInit();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlTotalWarehouses).EndInit();
            pnlTotalWarehouses.ResumeLayout(false);
            pnlTotalWarehouses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlTotalProducts).EndInit();
            pnlTotalProducts.ResumeLayout(false);
            pnlTotalProducts.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlSidebar;
        private DevExpress.XtraEditors.PanelControl pnlHeader;
        private DevExpress.XtraEditors.PanelControl pnlContent;
        private DevExpress.XtraEditors.LabelControl lblBrand;
        private DevExpress.XtraEditors.SimpleButton btnCategories;
        private DevExpress.XtraEditors.SimpleButton btnProducts;
        private DevExpress.XtraEditors.SimpleButton btnDashboard;
        private DevExpress.XtraEditors.SimpleButton btnSuppliers;
        private DevExpress.XtraEditors.SimpleButton btnWarehouses;
        private DevExpress.XtraEditors.SimpleButton btnUsers;
        private DevExpress.XtraEditors.SimpleButton btnReports;
        private DevExpress.XtraEditors.SimpleButton btnPurchases;
        private DevExpress.XtraEditors.SimpleButton btnStockMovements;
        private DevExpress.XtraEditors.LabelControl lblPageTitle;
        private DevExpress.XtraEditors.SimpleButton btnLogout;
        private DevExpress.XtraEditors.LabelControl lblCurrentUser;
        private DevExpress.XtraEditors.PanelControl pnlTotalProducts;
        private DevExpress.XtraEditors.LabelControl lblTotalProductsTitle;
        private DevExpress.XtraEditors.LabelControl lblDashboardTitle;
        private DevExpress.XtraEditors.PanelControl pnlTotalWarehouses;
        private DevExpress.XtraEditors.LabelControl lblTotalWarehouseValue;
        private DevExpress.XtraEditors.LabelControl lblTotalWarehouse;
        private DevExpress.XtraEditors.LabelControl lblTotalProductsValue;
        private DevExpress.XtraEditors.PanelControl pnlTotalSuppliers;
        private DevExpress.XtraEditors.LabelControl lblNumberOfSuppliersValue;
        private DevExpress.XtraEditors.LabelControl lblNumberOfSuppliers;
        private DevExpress.XtraEditors.PanelControl pnlLowStock;
        private DevExpress.XtraEditors.LabelControl lblCriticalStockValue;
        private DevExpress.XtraEditors.LabelControl lblCriticalStock;
        private DevExpress.XtraGrid.GridControl gridRecentMovements;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.SimpleButton btnStockStatus;
    }
}