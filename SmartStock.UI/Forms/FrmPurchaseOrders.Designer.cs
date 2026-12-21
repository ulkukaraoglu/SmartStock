namespace SmartStock.UI.Forms
{
    partial class FrmPurchaseOrders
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
            btnAddOrder = new DevExpress.XtraEditors.SimpleButton();
            btnViewOrder = new DevExpress.XtraEditors.SimpleButton();
            btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            gridPurchaseOrders = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)gridPurchaseOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // btnAddOrder
            // 
            btnAddOrder.Location = new Point(12, 12);
            btnAddOrder.Name = "btnAddOrder";
            btnAddOrder.Size = new Size(118, 36);
            btnAddOrder.TabIndex = 0;
            btnAddOrder.Text = "Yeni Sipariş";
            // 
            // btnViewOrder
            // 
            btnViewOrder.Location = new Point(156, 12);
            btnViewOrder.Name = "btnViewOrder";
            btnViewOrder.Size = new Size(128, 36);
            btnViewOrder.TabIndex = 1;
            btnViewOrder.Text = "Detayları Görüntüle";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(311, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 36);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Yenile";
            // 
            // gridPurchaseOrders
            // 
            gridPurchaseOrders.Location = new Point(12, 54);
            gridPurchaseOrders.MainView = gridView1;
            gridPurchaseOrders.Name = "gridPurchaseOrders";
            gridPurchaseOrders.Size = new Size(776, 384);
            gridPurchaseOrders.TabIndex = 3;
            gridPurchaseOrders.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2, gridColumn3, gridColumn4, gridColumn5, gridColumn6, gridColumn7, gridColumn8, gridColumn9 });
            gridView1.GridControl = gridPurchaseOrders;
            gridView1.Name = "gridView1";
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "Sipariş ID";
            gridColumn1.FieldName = "PurchaseOrderId";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 94;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "Sipariş No";
            gridColumn2.FieldName = "OrderNumber";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 94;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "Tedarikçi";
            gridColumn3.FieldName = "SupplierName";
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
            gridColumn5.Caption = "Sipariş Tarihi";
            gridColumn5.FieldName = "OrderDate";
            gridColumn5.MinWidth = 25;
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;
            gridColumn5.Width = 94;
            // 
            // gridColumn6
            // 
            gridColumn6.Caption = "Beklenen Teslimat";
            gridColumn6.FieldName = "ExpectedDate";
            gridColumn6.MinWidth = 25;
            gridColumn6.Name = "gridColumn6";
            gridColumn6.Visible = true;
            gridColumn6.VisibleIndex = 5;
            gridColumn6.Width = 94;
            // 
            // gridColumn7
            // 
            gridColumn7.Caption = "Durum";
            gridColumn7.FieldName = "Status";
            gridColumn7.MinWidth = 25;
            gridColumn7.Name = "gridColumn7";
            gridColumn7.Visible = true;
            gridColumn7.VisibleIndex = 6;
            gridColumn7.Width = 94;
            // 
            // gridColumn8
            // 
            gridColumn8.Caption = "Toplam Tutar";
            gridColumn8.FieldName = "TotalAmount";
            gridColumn8.MinWidth = 25;
            gridColumn8.Name = "gridColumn8";
            gridColumn8.Visible = true;
            gridColumn8.VisibleIndex = 7;
            gridColumn8.Width = 94;
            // 
            // gridColumn9
            // 
            gridColumn9.Caption = "Oluşturan";
            gridColumn9.FieldName = "CreatorName";
            gridColumn9.MinWidth = 25;
            gridColumn9.Name = "gridColumn9";
            gridColumn9.Visible = true;
            gridColumn9.VisibleIndex = 8;
            gridColumn9.Width = 94;
            // 
            // FrmPurchaseOrders
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gridPurchaseOrders);
            Controls.Add(btnRefresh);
            Controls.Add(btnViewOrder);
            Controls.Add(btnAddOrder);
            Name = "FrmPurchaseOrders";
            Text = "Satın Alma Siparişleri";
            ((System.ComponentModel.ISupportInitialize)gridPurchaseOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnAddOrder;
        private DevExpress.XtraEditors.SimpleButton btnViewOrder;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraGrid.GridControl gridPurchaseOrders;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
    }
}