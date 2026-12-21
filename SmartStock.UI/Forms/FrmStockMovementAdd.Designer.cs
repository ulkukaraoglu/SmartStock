
namespace SmartStock.UI.Forms
{
    partial class FrmStockMovementAdd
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
            lblProduct = new DevExpress.XtraEditors.LabelControl();
            cmbProduct = new DevExpress.XtraEditors.LookUpEdit();
            lblWarehouse = new DevExpress.XtraEditors.LabelControl();
            cmbWarehouse = new DevExpress.XtraEditors.LookUpEdit();
            lblMovementType = new DevExpress.XtraEditors.LabelControl();
            cmbMovementType = new DevExpress.XtraEditors.ComboBoxEdit();
            lblQuantity = new DevExpress.XtraEditors.LabelControl();
            spnQuantity = new DevExpress.XtraEditors.SpinEdit();
            lblUnitPrice = new DevExpress.XtraEditors.LabelControl();
            spnUnitPrice = new DevExpress.XtraEditors.SpinEdit();
            lblReferenceNumber = new DevExpress.XtraEditors.LabelControl();
            txtReferenceNumber = new DevExpress.XtraEditors.TextEdit();
            lblDescription = new DevExpress.XtraEditors.LabelControl();
            memoDescription = new DevExpress.XtraEditors.MemoEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            lblTargetWarehouse = new DevExpress.XtraEditors.LabelControl();
            cmbTargetWarehouse = new DevExpress.XtraEditors.LookUpEdit();
            ((System.ComponentModel.ISupportInitialize)cmbProduct.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbWarehouse.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbMovementType.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnQuantity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnUnitPrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtReferenceNumber.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoDescription.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbTargetWarehouse.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblProduct
            // 
            lblProduct.Location = new Point(12, 23);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(27, 16);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "Ürün";
            // 
            // cmbProduct
            // 
            cmbProduct.Location = new Point(12, 59);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbProduct.Size = new Size(156, 22);
            cmbProduct.TabIndex = 1;
            // 
            // lblWarehouse
            // 
            lblWarehouse.Location = new Point(12, 109);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(29, 16);
            lblWarehouse.TabIndex = 2;
            lblWarehouse.Text = "Depo";
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.Location = new Point(12, 142);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbWarehouse.Size = new Size(156, 22);
            cmbWarehouse.TabIndex = 3;
            // 
            // lblMovementType
            // 
            lblMovementType.Location = new Point(12, 190);
            lblMovementType.Name = "lblMovementType";
            lblMovementType.Size = new Size(75, 16);
            lblMovementType.TabIndex = 4;
            lblMovementType.Text = "Hareket Türü";
            // 
            // cmbMovementType
            // 
            cmbMovementType.Location = new Point(12, 221);
            cmbMovementType.Name = "cmbMovementType";
            cmbMovementType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbMovementType.Size = new Size(156, 22);
            cmbMovementType.TabIndex = 5;
            // 
            // lblQuantity
            // 
            lblQuantity.Location = new Point(32, 261);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(35, 16);
            lblQuantity.TabIndex = 6;
            lblQuantity.Text = "Miktar";
            // 
            // spnQuantity
            // 
            spnQuantity.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnQuantity.Location = new Point(12, 296);
            spnQuantity.Name = "spnQuantity";
            spnQuantity.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnQuantity.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            spnQuantity.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnQuantity.Size = new Size(75, 24);
            spnQuantity.TabIndex = 7;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.Location = new Point(111, 261);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(60, 16);
            lblUnitPrice.TabIndex = 8;
            lblUnitPrice.Text = "Birim Fiyat";
            // 
            // spnUnitPrice
            // 
            spnUnitPrice.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnUnitPrice.Location = new Point(111, 296);
            spnUnitPrice.Name = "spnUnitPrice";
            spnUnitPrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnUnitPrice.Properties.MaxValue = new decimal(new int[] { 100000000, 0, 0, 0 });
            spnUnitPrice.Size = new Size(57, 24);
            spnUnitPrice.TabIndex = 9;
            // 
            // lblReferenceNumber
            // 
            lblReferenceNumber.Location = new Point(236, 23);
            lblReferenceNumber.Name = "lblReferenceNumber";
            lblReferenceNumber.Size = new Size(70, 16);
            lblReferenceNumber.TabIndex = 10;
            lblReferenceNumber.Text = "Referans No";
            // 
            // txtReferenceNumber
            // 
            txtReferenceNumber.Location = new Point(236, 59);
            txtReferenceNumber.Name = "txtReferenceNumber";
            txtReferenceNumber.Size = new Size(197, 22);
            txtReferenceNumber.TabIndex = 11;
            // 
            // lblDescription
            // 
            lblDescription.Location = new Point(236, 190);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(51, 16);
            lblDescription.TabIndex = 12;
            lblDescription.Text = "Açıklama";
            // 
            // memoDescription
            // 
            memoDescription.Location = new Point(236, 217);
            memoDescription.Name = "memoDescription";
            memoDescription.Size = new Size(197, 103);
            memoDescription.TabIndex = 13;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(282, 481);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 36);
            btnSave.TabIndex = 14;
            btnSave.Text = "Kaydet";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(433, 481);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "İptal";
            // 
            // lblTargetWarehouse
            // 
            lblTargetWarehouse.Location = new Point(240, 109);
            lblTargetWarehouse.Name = "lblTargetWarehouse";
            lblTargetWarehouse.Size = new Size(66, 16);
            lblTargetWarehouse.TabIndex = 16;
            lblTargetWarehouse.Text = "Hedef Depo";
            // 
            // cmbTargetWarehouse
            // 
            cmbTargetWarehouse.Location = new Point(236, 142);
            cmbTargetWarehouse.Name = "cmbTargetWarehouse";
            cmbTargetWarehouse.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTargetWarehouse.Size = new Size(156, 22);
            cmbTargetWarehouse.TabIndex = 17;
            // 
            // FrmStockMovementAdd
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 529);
            Controls.Add(cmbTargetWarehouse);
            Controls.Add(lblTargetWarehouse);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(memoDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtReferenceNumber);
            Controls.Add(lblReferenceNumber);
            Controls.Add(spnUnitPrice);
            Controls.Add(lblUnitPrice);
            Controls.Add(spnQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(cmbMovementType);
            Controls.Add(lblMovementType);
            Controls.Add(cmbWarehouse);
            Controls.Add(lblWarehouse);
            Controls.Add(cmbProduct);
            Controls.Add(lblProduct);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmStockMovementAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni Stok Hareketi";
            ((System.ComponentModel.ISupportInitialize)cmbProduct.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbWarehouse.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbMovementType.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnQuantity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnUnitPrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtReferenceNumber.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoDescription.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbTargetWarehouse.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblProduct;
        private DevExpress.XtraEditors.LookUpEdit cmbProduct;
        private DevExpress.XtraEditors.LabelControl lblWarehouse;
        private DevExpress.XtraEditors.LookUpEdit cmbWarehouse;
        private DevExpress.XtraEditors.LabelControl lblMovementType;
        private DevExpress.XtraEditors.ComboBoxEdit cmbMovementType;
        private DevExpress.XtraEditors.LabelControl lblQuantity;
        private DevExpress.XtraEditors.SpinEdit spnQuantity;
        private DevExpress.XtraEditors.LabelControl lblUnitPrice;
        private DevExpress.XtraEditors.SpinEdit spnUnitPrice;
        private DevExpress.XtraEditors.LabelControl lblReferenceNumber;
        private DevExpress.XtraEditors.TextEdit txtReferenceNumber;
        private DevExpress.XtraEditors.LabelControl lblDescription;
        private DevExpress.XtraEditors.MemoEdit memoDescription;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.LabelControl lblTargetWarehouse;
        private DevExpress.XtraEditors.LookUpEdit cmbTargetWarehouse;
    }
}
