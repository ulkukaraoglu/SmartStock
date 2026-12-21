namespace SmartStock.UI.Forms
{
    partial class FrmStockStatus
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
            btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            btnShowCritical = new DevExpress.XtraEditors.SimpleButton();
            btnShowAll = new DevExpress.XtraEditors.SimpleButton();
            gridStockStatus = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)gridStockStatus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(12, 26);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 36);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Yenile";
            // 
            // btnShowCritical
            // 
            btnShowCritical.Location = new Point(159, 26);
            btnShowCritical.Name = "btnShowCritical";
            btnShowCritical.Size = new Size(118, 36);
            btnShowCritical.TabIndex = 1;
            btnShowCritical.Text = "Kritik Stoklar";
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(314, 26);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(118, 36);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Tüm Stoklar";
            // 
            // gridStockStatus
            // 
            gridStockStatus.Location = new Point(12, 82);
            gridStockStatus.MainView = gridView1;
            gridStockStatus.Name = "gridStockStatus";
            gridStockStatus.Size = new Size(776, 356);
            gridStockStatus.TabIndex = 3;
            gridStockStatus.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridStockStatus;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsView.ShowAutoFilterRow = true;
            gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // FrmStockStatus
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gridStockStatus);
            Controls.Add(btnShowAll);
            Controls.Add(btnShowCritical);
            Controls.Add(btnRefresh);
            MaximizeBox = false;
            Name = "FrmStockStatus";
            Text = "Stok Durumu";
            ((System.ComponentModel.ISupportInitialize)gridStockStatus).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnShowCritical;
        private DevExpress.XtraEditors.SimpleButton btnShowAll;
        private DevExpress.XtraGrid.GridControl gridStockStatus;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
    }
}