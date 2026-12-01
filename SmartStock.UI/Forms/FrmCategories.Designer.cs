namespace SmartStock.UI.Forms
{
    partial class FrmCategories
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
            pnlHeader = new DevExpress.XtraEditors.PanelControl();
            btnAddCategory = new DevExpress.XtraEditors.SimpleButton();
            btnEditCategory = new DevExpress.XtraEditors.SimpleButton();
            btnDeleteCategory = new DevExpress.XtraEditors.SimpleButton();
            btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            gridCategories = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlHeader).BeginInit();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCategories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(btnDeleteCategory);
            pnlHeader.Controls.Add(btnEditCategory);
            pnlHeader.Controls.Add(btnAddCategory);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 75);
            pnlHeader.TabIndex = 0;
            // 
            // btnAddCategory
            // 
            btnAddCategory.Location = new Point(74, 26);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(118, 36);
            btnAddCategory.TabIndex = 0;
            btnAddCategory.Text = "+ Yeni Kategori";
            // 
            // btnEditCategory
            // 
            btnEditCategory.Location = new Point(300, 26);
            btnEditCategory.Name = "btnEditCategory";
            btnEditCategory.Size = new Size(118, 36);
            btnEditCategory.TabIndex = 1;
            btnEditCategory.Text = "Düzenle";
            // 
            // btnDeleteCategory
            // 
            btnDeleteCategory.Location = new Point(521, 26);
            btnDeleteCategory.Name = "btnDeleteCategory";
            btnDeleteCategory.Size = new Size(118, 36);
            btnDeleteCategory.TabIndex = 2;
            btnDeleteCategory.Text = "Pasife Al";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(791, 26);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 36);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Yenile";
            // 
            // gridCategories
            // 
            gridCategories.Location = new Point(12, 93);
            gridCategories.MainView = gridView1;
            gridCategories.Name = "gridCategories";
            gridCategories.Size = new Size(947, 498);
            gridCategories.TabIndex = 1;
            gridCategories.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2 });
            gridView1.GridControl = gridCategories;
            gridView1.Name = "gridView1";
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "Kategori Adı";
            gridColumn1.FieldName = "CategoryName";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 94;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "Durum";
            gridColumn2.FieldName = "Status";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 94;
            // 
            // FrmCategories
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 603);
            Controls.Add(gridCategories);
            Controls.Add(pnlHeader);
            Name = "FrmCategories";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kategori Yönetimi";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pnlHeader).EndInit();
            pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridCategories).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlHeader;
        private DevExpress.XtraEditors.SimpleButton btnAddCategory;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnDeleteCategory;
        private DevExpress.XtraEditors.SimpleButton btnEditCategory;
        private DevExpress.XtraGrid.GridControl gridCategories;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
    }
}