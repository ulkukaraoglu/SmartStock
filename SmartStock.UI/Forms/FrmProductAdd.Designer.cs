namespace SmartStock.UI.Forms
{
    partial class FrmProductAdd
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
            lblProductCode = new DevExpress.XtraEditors.LabelControl();
            lblTitle = new DevExpress.XtraEditors.LabelControl();
            txtProductCode = new DevExpress.XtraEditors.TextEdit();
            lblProductName = new DevExpress.XtraEditors.LabelControl();
            txtProductName = new DevExpress.XtraEditors.TextEdit();
            lblCategory = new DevExpress.XtraEditors.LabelControl();
            cmbCategory = new DevExpress.XtraEditors.ComboBoxEdit();
            lblUnit = new DevExpress.XtraEditors.LabelControl();
            cmbUnit = new DevExpress.XtraEditors.ComboBoxEdit();
            lblPurchasePrice = new DevExpress.XtraEditors.LabelControl();
            txtPurchasePrice = new DevExpress.XtraEditors.TextEdit();
            lblSalePrice = new DevExpress.XtraEditors.LabelControl();
            txtSalePrice = new DevExpress.XtraEditors.TextEdit();
            lblMinimumStock = new DevExpress.XtraEditors.LabelControl();
            txtMinimumStock = new DevExpress.XtraEditors.TextEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtProductCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtProductName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbUnit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPurchasePrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSalePrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMinimumStock.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblProductCode
            // 
            lblProductCode.Location = new Point(24, 71);
            lblProductCode.Name = "lblProductCode";
            lblProductCode.Size = new Size(59, 16);
            lblProductCode.TabIndex = 0;
            lblProductCode.Text = "Ürün Kodu";
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(24, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(82, 16);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Yeni Ürün Ekle";
            // 
            // txtProductCode
            // 
            txtProductCode.Location = new Point(24, 105);
            txtProductCode.Name = "txtProductCode";
            txtProductCode.Size = new Size(156, 22);
            txtProductCode.TabIndex = 2;
            // 
            // lblProductName
            // 
            lblProductName.Location = new Point(31, 146);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(49, 16);
            lblProductName.TabIndex = 3;
            lblProductName.Text = "Ürün Adı";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(24, 183);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(156, 22);
            txtProductName.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(31, 224);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(47, 16);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Kategori";
            // 
            // cmbCategory
            // 
            cmbCategory.Location = new Point(24, 262);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCategory.Size = new Size(156, 22);
            cmbCategory.TabIndex = 6;
            // 
            // lblUnit
            // 
            lblUnit.Location = new Point(24, 310);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(29, 16);
            lblUnit.TabIndex = 7;
            lblUnit.Text = "Birim";
            // 
            // cmbUnit
            // 
            cmbUnit.Location = new Point(24, 341);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbUnit.Size = new Size(156, 22);
            cmbUnit.TabIndex = 8;
            // 
            // lblPurchasePrice
            // 
            lblPurchasePrice.Location = new Point(24, 392);
            lblPurchasePrice.Name = "lblPurchasePrice";
            lblPurchasePrice.Size = new Size(54, 16);
            lblPurchasePrice.TabIndex = 9;
            lblPurchasePrice.Text = "Alış Fiyatı";
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.Location = new Point(24, 414);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(156, 22);
            txtPurchasePrice.TabIndex = 10;
            // 
            // lblSalePrice
            // 
            lblSalePrice.Location = new Point(246, 383);
            lblSalePrice.Name = "lblSalePrice";
            lblSalePrice.Size = new Size(62, 16);
            lblSalePrice.TabIndex = 11;
            lblSalePrice.Text = "Satış Fiyatı";
            // 
            // txtSalePrice
            // 
            txtSalePrice.Location = new Point(246, 414);
            txtSalePrice.Name = "txtSalePrice";
            txtSalePrice.Size = new Size(156, 22);
            txtSalePrice.TabIndex = 12;
            // 
            // lblMinimumStock
            // 
            lblMinimumStock.Location = new Point(31, 486);
            lblMinimumStock.Name = "lblMinimumStock";
            lblMinimumStock.Size = new Size(82, 16);
            lblMinimumStock.TabIndex = 13;
            lblMinimumStock.Text = "Minimum Stok";
            // 
            // txtMinimumStock
            // 
            txtMinimumStock.Location = new Point(31, 508);
            txtMinimumStock.Name = "txtMinimumStock";
            txtMinimumStock.Size = new Size(156, 22);
            txtMinimumStock.TabIndex = 14;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(457, 555);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 36);
            btnSave.TabIndex = 15;
            btnSave.Text = "Kaydet";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(333, 555);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "İptal";
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmProductAdd
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 603);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtMinimumStock);
            Controls.Add(lblMinimumStock);
            Controls.Add(txtSalePrice);
            Controls.Add(lblSalePrice);
            Controls.Add(txtPurchasePrice);
            Controls.Add(lblPurchasePrice);
            Controls.Add(cmbUnit);
            Controls.Add(lblUnit);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtProductName);
            Controls.Add(lblProductName);
            Controls.Add(txtProductCode);
            Controls.Add(lblTitle);
            Controls.Add(lblProductCode);
            Name = "FrmProductAdd";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yeni Ürün";
            ((System.ComponentModel.ISupportInitialize)txtProductCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtProductName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbUnit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPurchasePrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSalePrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMinimumStock.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblProductCode;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.TextEdit txtProductCode;
        private DevExpress.XtraEditors.LabelControl lblProductName;
        private DevExpress.XtraEditors.TextEdit txtProductName;
        private DevExpress.XtraEditors.LabelControl lblCategory;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCategory;
        private DevExpress.XtraEditors.LabelControl lblUnit;
        private DevExpress.XtraEditors.ComboBoxEdit cmbUnit;
        private DevExpress.XtraEditors.LabelControl lblPurchasePrice;
        private DevExpress.XtraEditors.TextEdit txtPurchasePrice;
        private DevExpress.XtraEditors.LabelControl lblSalePrice;
        private DevExpress.XtraEditors.TextEdit txtSalePrice;
        private DevExpress.XtraEditors.LabelControl lblMinimumStock;
        private DevExpress.XtraEditors.TextEdit txtMinimumStock;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}