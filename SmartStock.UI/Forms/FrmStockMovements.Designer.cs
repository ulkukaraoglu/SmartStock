namespace SmartStock.UI.Forms
{
    partial class FrmStockMovements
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
            btnAddMovement = new DevExpress.XtraEditors.SimpleButton();
            btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            btnFilter = new DevExpress.XtraEditors.SimpleButton();
            gridMovements = new DevExpress.XtraGrid.GridControl();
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
            gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)gridMovements).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // btnAddMovement
            // 
            btnAddMovement.Location = new Point(84, 21);
            btnAddMovement.Name = "btnAddMovement";
            btnAddMovement.Size = new Size(118, 36);
            btnAddMovement.TabIndex = 0;
            btnAddMovement.Text = "Yeni Hareket";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(541, 21);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 36);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Yenile";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(939, 21);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(118, 36);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Filtrele";
            // 
            // gridMovements
            // 
            gridMovements.Location = new Point(12, 81);
            gridMovements.MainView = gridView1;
            gridMovements.Name = "gridMovements";
            gridMovements.Size = new Size(1158, 560);
            gridMovements.TabIndex = 3;
            gridMovements.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2, gridColumn3, gridColumn4, gridColumn5, gridColumn6, gridColumn7, gridColumn8, gridColumn9, gridColumn10 });
            gridView1.GridControl = gridMovements;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsView.ColumnAutoWidth = false;
            gridView1.OptionsView.ShowAutoFilterRow = true;
            gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "Hareket No";
            gridColumn1.FieldName = "MovementId";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 94;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "Ürün";
            gridColumn2.FieldName = "ProductName";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 94;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "Depo";
            gridColumn3.FieldName = "WarehouseName";
            gridColumn3.MinWidth = 25;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 94;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "Hareket Türü";
            gridColumn4.FieldName = "MovementType";
            gridColumn4.MinWidth = 25;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 3;
            gridColumn4.Width = 94;
            // 
            // gridColumn5
            // 
            gridColumn5.Caption = "Miktar";
            gridColumn5.FieldName = "Quantity";
            gridColumn5.MinWidth = 25;
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;
            gridColumn5.Width = 94;
            // 
            // gridColumn6
            // 
            gridColumn6.Caption = "Birim Fiyat";
            gridColumn6.FieldName = "UnitPrice";
            gridColumn6.MinWidth = 25;
            gridColumn6.Name = "gridColumn6";
            gridColumn6.Visible = true;
            gridColumn6.VisibleIndex = 5;
            gridColumn6.Width = 94;
            // 
            // gridColumn7
            // 
            gridColumn7.Caption = "İşlem Tarihi";
            gridColumn7.FieldName = "MovementDate";
            gridColumn7.MinWidth = 25;
            gridColumn7.Name = "gridColumn7";
            gridColumn7.Visible = true;
            gridColumn7.VisibleIndex = 6;
            gridColumn7.Width = 94;
            // 
            // gridColumn8
            // 
            gridColumn8.Caption = "Referans No";
            gridColumn8.FieldName = "ReferenceNumber";
            gridColumn8.MinWidth = 25;
            gridColumn8.Name = "gridColumn8";
            gridColumn8.Visible = true;
            gridColumn8.VisibleIndex = 7;
            gridColumn8.Width = 94;
            // 
            // gridColumn9
            // 
            gridColumn9.Caption = "Açıklama";
            gridColumn9.FieldName = "Description";
            gridColumn9.MinWidth = 25;
            gridColumn9.Name = "gridColumn9";
            gridColumn9.Visible = true;
            gridColumn9.VisibleIndex = 8;
            gridColumn9.Width = 94;
            // 
            // gridColumn10
            // 
            gridColumn10.Caption = "İşlemi Yapan";
            gridColumn10.FieldName = "CreatorName";
            gridColumn10.MinWidth = 25;
            gridColumn10.Name = "gridColumn10";
            gridColumn10.Visible = true;
            gridColumn10.VisibleIndex = 9;
            gridColumn10.Width = 94;
            // 
            // FrmStockMovements
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 653);
            Controls.Add(gridMovements);
            Controls.Add(btnFilter);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddMovement);
            MinimumSize = new Size(1000, 600);
            Name = "FrmStockMovements";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stok Hareketleri Yönetimi";
            ((System.ComponentModel.ISupportInitialize)gridMovements).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnAddMovement;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnFilter;
        private DevExpress.XtraGrid.GridControl gridMovements;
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
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
    }
}