namespace SmartStock.UI.Forms
{
    partial class FrmWarehouses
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
            btnAddWarehouse = new DevExpress.XtraEditors.SimpleButton();
            btnEditWarehouse = new DevExpress.XtraEditors.SimpleButton();
            btnDeleteWarehouse = new DevExpress.XtraEditors.SimpleButton();
            btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            gridWarehouses = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            btnDeletePermanently = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridWarehouses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // btnAddWarehouse
            // 
            btnAddWarehouse.Location = new Point(28, 34);
            btnAddWarehouse.Name = "btnAddWarehouse";
            btnAddWarehouse.Size = new Size(118, 36);
            btnAddWarehouse.TabIndex = 1;
            btnAddWarehouse.Text = "Yeni Depo";
            // 
            // btnEditWarehouse
            // 
            btnEditWarehouse.Location = new Point(199, 34);
            btnEditWarehouse.Name = "btnEditWarehouse";
            btnEditWarehouse.Size = new Size(118, 36);
            btnEditWarehouse.TabIndex = 2;
            btnEditWarehouse.Text = "Düzenle";
            // 
            // btnDeleteWarehouse
            // 
            btnDeleteWarehouse.Location = new Point(364, 34);
            btnDeleteWarehouse.Name = "btnDeleteWarehouse";
            btnDeleteWarehouse.Size = new Size(118, 36);
            btnDeleteWarehouse.TabIndex = 3;
            btnDeleteWarehouse.Text = "Pasife Al";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(653, 34);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 36);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Yenile";
            // 
            // gridWarehouses
            // 
            gridWarehouses.Location = new Point(25, 89);
            gridWarehouses.MainView = gridView1;
            gridWarehouses.Name = "gridWarehouses";
            gridWarehouses.Size = new Size(746, 349);
            gridWarehouses.TabIndex = 5;
            gridWarehouses.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2, gridColumn3, gridColumn4, gridColumn5 });
            gridView1.GridControl = gridWarehouses;
            gridView1.Name = "gridView1";
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "ID";
            gridColumn1.FieldName = "WarehouseId";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 94;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "Depo Adı";
            gridColumn2.FieldName = "WarehouseName";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 94;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "Adres";
            gridColumn3.FieldName = "Address";
            gridColumn3.MinWidth = 25;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 94;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "Açıklama";
            gridColumn4.FieldName = "Description";
            gridColumn4.MinWidth = 25;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 3;
            gridColumn4.Width = 94;
            // 
            // gridColumn5
            // 
            gridColumn5.Caption = "Durum";
            gridColumn5.FieldName = "Status";
            gridColumn5.MinWidth = 25;
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;
            gridColumn5.Width = 94;
            // 
            // btnDeletePermanently
            // 
            btnDeletePermanently.Location = new Point(514, 34);
            btnDeletePermanently.Name = "btnDeletePermanently";
            btnDeletePermanently.Size = new Size(118, 36);
            btnDeletePermanently.TabIndex = 6;
            btnDeletePermanently.Text = "Sil";
            // 
            // FrmWarehouses
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeletePermanently);
            Controls.Add(gridWarehouses);
            Controls.Add(btnRefresh);
            Controls.Add(btnDeleteWarehouse);
            Controls.Add(btnEditWarehouse);
            Controls.Add(btnAddWarehouse);
            Name = "FrmWarehouses";
            Text = "Depo Yönetimi";
            ((System.ComponentModel.ISupportInitialize)gridWarehouses).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblPageTitle;
        private DevExpress.XtraEditors.SimpleButton btnAddWarehouse;
        private DevExpress.XtraEditors.SimpleButton btnEditWarehouse;
        private DevExpress.XtraEditors.SimpleButton btnDeleteWarehouse;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraGrid.GridControl gridWarehouses;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.SimpleButton btnDeletePermanently;
    }
}