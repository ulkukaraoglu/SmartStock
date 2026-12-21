
namespace SmartStock.UI.Forms
{
    partial class FrmPurchaseOrderAdd
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new DevExpress.XtraEditors.LabelControl();
            lblOrderNumber = new DevExpress.XtraEditors.LabelControl();
            txtOrderNumber = new DevExpress.XtraEditors.TextEdit();
            lblSupplier = new DevExpress.XtraEditors.LabelControl();
            cmbSupplier = new DevExpress.XtraEditors.LookUpEdit();
            lblWarehouse = new DevExpress.XtraEditors.LabelControl();
            cmbWarehouse = new DevExpress.XtraEditors.LookUpEdit();
            lblOrderDate = new DevExpress.XtraEditors.LabelControl();
            dtOrderDate = new DevExpress.XtraEditors.DateEdit();
            lblExpectedDate = new DevExpress.XtraEditors.LabelControl();
            dtExpectedDate = new DevExpress.XtraEditors.DateEdit();
            lblDescription = new DevExpress.XtraEditors.LabelControl();
            memoDescription = new DevExpress.XtraEditors.MemoEdit();

            lblProduct = new DevExpress.XtraEditors.LabelControl();
            cmbProduct = new DevExpress.XtraEditors.LookUpEdit();
            lblQuantity = new DevExpress.XtraEditors.LabelControl();
            spnQuantity = new DevExpress.XtraEditors.SpinEdit();
            lblUnitPrice = new DevExpress.XtraEditors.LabelControl();
            spnUnitPrice = new DevExpress.XtraEditors.SpinEdit();

            btnAddProduct = new DevExpress.XtraEditors.SimpleButton();
            btnRemoveProduct = new DevExpress.XtraEditors.SimpleButton();

            gridOrderDetails = new DevExpress.XtraGrid.GridControl();
            gridViewDetails = new DevExpress.XtraGrid.Views.Grid.GridView();

            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();

            lblTotal = new DevExpress.XtraEditors.LabelControl();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)txtOrderNumber.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbSupplier.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbWarehouse.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtOrderDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtOrderDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtExpectedDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtExpectedDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoDescription.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbProduct.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnQuantity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnUnitPrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridOrderDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewDetails).BeginInit();

            SuspendLayout();

            // Form Title
            lblTitle.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 32);
            lblTitle.Text = "Yeni Satın Alma Siparişi";

            // Order Number
            lblOrderNumber.Location = new Point(25, 75);
            lblOrderNumber.Name = "lblOrderNumber";
            lblOrderNumber.Text = "Sipariş No";

            txtOrderNumber.Location = new Point(25, 98);
            txtOrderNumber.Name = "txtOrderNumber";
            txtOrderNumber.Size = new Size(200, 28);
            txtOrderNumber.Properties.ReadOnly = true;

            // Supplier
            lblSupplier.Location = new Point(250, 75);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Text = "Tedarikçi";

            cmbSupplier.Location = new Point(250, 98);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(230, 28);
            cmbSupplier.Properties.NullText = "Tedarikçi seçiniz";
            cmbSupplier.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[]
                {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
                });

            // Warehouse
            lblWarehouse.Location = new Point(505, 75);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Text = "Depo";

            cmbWarehouse.Location = new Point(505, 98);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(230, 28);
            cmbWarehouse.Properties.NullText = "Depo seçiniz";
            cmbWarehouse.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[]
                {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
                });

            // Order Date
            lblOrderDate.Location = new Point(25, 145);
            lblOrderDate.Name = "lblOrderDate";
            lblOrderDate.Text = "Sipariş Tarihi";

            dtOrderDate.Location = new Point(25, 168);
            dtOrderDate.Name = "dtOrderDate";
            dtOrderDate.Size = new Size(200, 28);
            dtOrderDate.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[]
                {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
                });
            dtOrderDate.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dtOrderDate.Properties.DisplayFormat.FormatType =
                DevExpress.Utils.FormatType.DateTime;
            dtOrderDate.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dtOrderDate.Properties.EditFormat.FormatType =
                DevExpress.Utils.FormatType.DateTime;

            // Expected Date
            lblExpectedDate.Location = new Point(250, 145);
            lblExpectedDate.Name = "lblExpectedDate";
            lblExpectedDate.Text = "Beklenen Teslimat";

            dtExpectedDate.Location = new Point(250, 168);
            dtExpectedDate.Name = "dtExpectedDate";
            dtExpectedDate.Size = new Size(230, 28);
            dtExpectedDate.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[]
                {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
                });
            dtExpectedDate.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dtExpectedDate.Properties.DisplayFormat.FormatType =
                DevExpress.Utils.FormatType.DateTime;

            // Description
            lblDescription.Location = new Point(505, 145);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Açıklama";

            memoDescription.Location = new Point(505, 168);
            memoDescription.Name = "memoDescription";
            memoDescription.Size = new Size(230, 55);

            // Product
            lblProduct.Location = new Point(25, 245);
            lblProduct.Name = "lblProduct";
            lblProduct.Text = "Ürün";

            cmbProduct.Location = new Point(25, 268);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(250, 28);
            cmbProduct.Properties.NullText = "Ürün seçiniz";
            cmbProduct.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[]
                {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
                });

            // Quantity
            lblQuantity.Location = new Point(295, 245);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Miktar";

            spnQuantity.Location = new Point(295, 268);
            spnQuantity.Name = "spnQuantity";
            spnQuantity.Size = new Size(120, 28);
            spnQuantity.Properties.IsFloatValue = false;
            spnQuantity.Properties.MinValue = 1;
            spnQuantity.Properties.MaxValue = 1000000;
            spnQuantity.Value = 1;

            // Unit Price
            lblUnitPrice.Location = new Point(435, 245);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Text = "Birim Fiyat";

            spnUnitPrice.Location = new Point(435, 268);
            spnUnitPrice.Name = "spnUnitPrice";
            spnUnitPrice.Size = new Size(140, 28);
            spnUnitPrice.Properties.IsFloatValue = true;
            spnUnitPrice.Properties.MinValue = 0;
            spnUnitPrice.Properties.MaxValue = 100000000;
            spnUnitPrice.Properties.Increment = 1;
            spnUnitPrice.Properties.MaskSettings.Set(
                "mask", "n2");

            // Add Product Button
            btnAddProduct.Location = new Point(595, 265);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(140, 34);
            btnAddProduct.Text = "Ürün Ekle";

            // Remove Product Button
            btnRemoveProduct.Location = new Point(25, 315);
            btnRemoveProduct.Name = "btnRemoveProduct";
            btnRemoveProduct.Size = new Size(140, 34);
            btnRemoveProduct.Text = "Ürünü Kaldır";

            // Grid Columns
            gridColumn1.Caption = "Ürün ID";
            gridColumn1.FieldName = "ProductId";
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;

            gridColumn2.Caption = "Ürün Kodu";
            gridColumn2.FieldName = "ProductCode";
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;

            gridColumn3.Caption = "Ürün Adı";
            gridColumn3.FieldName = "ProductName";
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;

            gridColumn4.Caption = "Miktar";
            gridColumn4.FieldName = "Quantity";
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;

            gridColumn5.Caption = "Birim Fiyat";
            gridColumn5.FieldName = "UnitPrice";
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;

            gridColumn6.Caption = "Satır Toplamı";
            gridColumn6.FieldName = "LineTotal";
            gridColumn6.Name = "gridColumn6";
            gridColumn6.Visible = true;

            // Grid
            gridOrderDetails.Location = new Point(25, 365);
            gridOrderDetails.Name = "gridOrderDetails";
            gridOrderDetails.Size = new Size(710, 220);
            gridOrderDetails.MainView = gridViewDetails;
            gridOrderDetails.ViewCollection.AddRange(
                new DevExpress.XtraGrid.Views.Base.BaseView[]
                {
                    gridViewDetails
                });

            gridViewDetails.Columns.AddRange(
                new DevExpress.XtraGrid.Columns.GridColumn[]
                {
                    gridColumn1,
                    gridColumn2,
                    gridColumn3,
                    gridColumn4,
                    gridColumn5,
                    gridColumn6
                });

            gridViewDetails.GridControl = gridOrderDetails;
            gridViewDetails.Name = "gridViewDetails";
            gridViewDetails.OptionsView.ShowGroupPanel = false;
            gridViewDetails.OptionsBehavior.Editable = false;

            // Total
            lblTotal.Appearance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTotal.Appearance.Options.UseFont = true;
            lblTotal.Location = new Point(25, 610);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(250, 25);
            lblTotal.Text = "Genel Toplam: 0,00 TL";

            // Save
            btnSave.Location = new Point(450, 605);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 40);
            btnSave.Text = "Siparişi Kaydet";

            // Cancel
            btnCancel.Location = new Point(620, 605);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 40);
            btnCancel.Text = "İptal";

            // Form
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 680);
            Controls.Add(lblTitle);

            Controls.Add(lblOrderNumber);
            Controls.Add(txtOrderNumber);
            Controls.Add(lblSupplier);
            Controls.Add(cmbSupplier);
            Controls.Add(lblWarehouse);
            Controls.Add(cmbWarehouse);

            Controls.Add(lblOrderDate);
            Controls.Add(dtOrderDate);
            Controls.Add(lblExpectedDate);
            Controls.Add(dtExpectedDate);
            Controls.Add(lblDescription);
            Controls.Add(memoDescription);

            Controls.Add(lblProduct);
            Controls.Add(cmbProduct);
            Controls.Add(lblQuantity);
            Controls.Add(spnQuantity);
            Controls.Add(lblUnitPrice);
            Controls.Add(spnUnitPrice);

            Controls.Add(btnAddProduct);
            Controls.Add(btnRemoveProduct);
            Controls.Add(gridOrderDetails);

            Controls.Add(lblTotal);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);

            Name = "FrmPurchaseOrderAdd";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Satın Alma Siparişi Oluşturma";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            ((System.ComponentModel.ISupportInitialize)txtOrderNumber.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbSupplier.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbWarehouse.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtOrderDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtOrderDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtExpectedDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtExpectedDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoDescription.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbProduct.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnQuantity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnUnitPrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridOrderDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewDetails).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitle;

        private DevExpress.XtraEditors.LabelControl lblOrderNumber;
        private DevExpress.XtraEditors.TextEdit txtOrderNumber;

        private DevExpress.XtraEditors.LabelControl lblSupplier;
        private DevExpress.XtraEditors.LookUpEdit cmbSupplier;

        private DevExpress.XtraEditors.LabelControl lblWarehouse;
        private DevExpress.XtraEditors.LookUpEdit cmbWarehouse;

        private DevExpress.XtraEditors.LabelControl lblOrderDate;
        private DevExpress.XtraEditors.DateEdit dtOrderDate;

        private DevExpress.XtraEditors.LabelControl lblExpectedDate;
        private DevExpress.XtraEditors.DateEdit dtExpectedDate;

        private DevExpress.XtraEditors.LabelControl lblDescription;
        private DevExpress.XtraEditors.MemoEdit memoDescription;

        private DevExpress.XtraEditors.LabelControl lblProduct;
        private DevExpress.XtraEditors.LookUpEdit cmbProduct;

        private DevExpress.XtraEditors.LabelControl lblQuantity;
        private DevExpress.XtraEditors.SpinEdit spnQuantity;

        private DevExpress.XtraEditors.LabelControl lblUnitPrice;
        private DevExpress.XtraEditors.SpinEdit spnUnitPrice;

        private DevExpress.XtraEditors.SimpleButton btnAddProduct;
        private DevExpress.XtraEditors.SimpleButton btnRemoveProduct;

        private DevExpress.XtraGrid.GridControl gridOrderDetails;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewDetails;

        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;

        private DevExpress.XtraEditors.LabelControl lblTotal;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
