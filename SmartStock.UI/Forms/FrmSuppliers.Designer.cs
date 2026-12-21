
namespace SmartStock.UI.Forms
{
    partial class FrmSuppliers
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnAddSupplier = new DevExpress.XtraEditors.SimpleButton();
            btnEditSupplier = new DevExpress.XtraEditors.SimpleButton();
            btnDeactivateSupplier = new DevExpress.XtraEditors.SimpleButton();
            btnDeleteSupplier = new DevExpress.XtraEditors.SimpleButton();
            btnRefresh = new DevExpress.XtraEditors.SimpleButton();

            gridSuppliers = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();

            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();

            ((System.ComponentModel.ISupportInitialize)gridSuppliers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();

            SuspendLayout();

            // btnAddSupplier
            btnAddSupplier.Location = new Point(21, 12);
            btnAddSupplier.Name = "btnAddSupplier";
            btnAddSupplier.Size = new Size(132, 36);
            btnAddSupplier.TabIndex = 0;
            btnAddSupplier.Text = "Yeni Tedarikçi";

            // btnEditSupplier
            btnEditSupplier.Location = new Point(198, 12);
            btnEditSupplier.Name = "btnEditSupplier";
            btnEditSupplier.Size = new Size(132, 36);
            btnEditSupplier.TabIndex = 1;
            btnEditSupplier.Text = "Düzenle";

            // btnDeactivateSupplier
            btnDeactivateSupplier.Location = new Point(385, 12);
            btnDeactivateSupplier.Name = "btnDeactivateSupplier";
            btnDeactivateSupplier.Size = new Size(132, 36);
            btnDeactivateSupplier.TabIndex = 2;
            btnDeactivateSupplier.Text = "Pasife Al";

            // btnDeleteSupplier
            btnDeleteSupplier.Location = new Point(564, 12);
            btnDeleteSupplier.Name = "btnDeleteSupplier";
            btnDeleteSupplier.Size = new Size(132, 36);
            btnDeleteSupplier.TabIndex = 3;
            btnDeleteSupplier.Text = "Sil";

            // btnRefresh
            btnRefresh.Location = new Point(726, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(132, 36);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Yenile";

            // gridSuppliers
            gridSuppliers.Location = new Point(12, 65);
            gridSuppliers.MainView = gridView1;
            gridSuppliers.Name = "gridSuppliers";
            gridSuppliers.Size = new Size(858, 426);
            gridSuppliers.TabIndex = 5;
            gridSuppliers.ViewCollection.AddRange(
                new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });

            // gridView1
            gridView1.Columns.AddRange(
                new DevExpress.XtraGrid.Columns.GridColumn[]
                {
                    gridColumn1,
                    gridColumn2,
                    gridColumn3,
                    gridColumn4,
                    gridColumn5,
                    gridColumn6,
                    gridColumn7,
                    gridColumn8
                });

            gridView1.GridControl = gridSuppliers;
            gridView1.Name = "gridView1";

            // gridColumn1 - SupplierId
            gridColumn1.Caption = "ID";
            gridColumn1.FieldName = "SupplierId";
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;

            // gridColumn2 - SupplierName
            gridColumn2.Caption = "Tedarikçi Adı";
            gridColumn2.FieldName = "SupplierName";
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;

            // gridColumn3 - ContactPerson
            gridColumn3.Caption = "İlgili Kişi";
            gridColumn3.FieldName = "ContactPerson";
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;

            // gridColumn4 - Phone
            gridColumn4.Caption = "Telefon";
            gridColumn4.FieldName = "Phone";
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 3;

            // gridColumn5 - Email
            gridColumn5.Caption = "E-posta";
            gridColumn5.FieldName = "Email";
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;

            // gridColumn6 - Address
            gridColumn6.Caption = "Adres";
            gridColumn6.FieldName = "Address";
            gridColumn6.Name = "gridColumn6";
            gridColumn6.Visible = true;
            gridColumn6.VisibleIndex = 5;

            // gridColumn7 - TaxNumber
            gridColumn7.Caption = "Vergi No";
            gridColumn7.FieldName = "TaxNumber";
            gridColumn7.Name = "gridColumn7";
            gridColumn7.Visible = true;
            gridColumn7.VisibleIndex = 6;

            // gridColumn8 - Status
            gridColumn8.Caption = "Durum";
            gridColumn8.FieldName = "Status";
            gridColumn8.Name = "gridColumn8";
            gridColumn8.Visible = true;
            gridColumn8.VisibleIndex = 7;

            // FrmSuppliers
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 503);

            Controls.Add(gridSuppliers);
            Controls.Add(btnRefresh);
            Controls.Add(btnDeleteSupplier);
            Controls.Add(btnDeactivateSupplier);
            Controls.Add(btnEditSupplier);
            Controls.Add(btnAddSupplier);

            Name = "FrmSuppliers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tedarikçi Yönetimi";

            ((System.ComponentModel.ISupportInitialize)gridSuppliers).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();

            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnAddSupplier;
        private DevExpress.XtraEditors.SimpleButton btnEditSupplier;
        private DevExpress.XtraEditors.SimpleButton btnDeactivateSupplier;
        private DevExpress.XtraEditors.SimpleButton btnDeleteSupplier;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;

        private DevExpress.XtraGrid.GridControl gridSuppliers;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;

        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
    }
}
