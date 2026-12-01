namespace SmartStock.UI.Forms
{
    partial class FrmProductEdit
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
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            txtMinimumStock = new DevExpress.XtraEditors.TextEdit();
            lblMinimumStock = new DevExpress.XtraEditors.LabelControl();
            txtSalePrice = new DevExpress.XtraEditors.TextEdit();
            lblSalePrice = new DevExpress.XtraEditors.LabelControl();
            txtPurchasePrice = new DevExpress.XtraEditors.TextEdit();
            lblPurchasePrice = new DevExpress.XtraEditors.LabelControl();
            cmbUnit = new DevExpress.XtraEditors.ComboBoxEdit();
            lblUnit = new DevExpress.XtraEditors.LabelControl();
            cmbCategory = new DevExpress.XtraEditors.ComboBoxEdit();
            lblCategory = new DevExpress.XtraEditors.LabelControl();
            txtProductName = new DevExpress.XtraEditors.TextEdit();
            lblProductName = new DevExpress.XtraEditors.LabelControl();
            txtProductCode = new DevExpress.XtraEditors.TextEdit();
            lblTitle = new DevExpress.XtraEditors.LabelControl();
            lblProductCode = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)txtMinimumStock.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSalePrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPurchasePrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbUnit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtProductName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtProductCode.Properties).BeginInit();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(325, 549);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.TabIndex = 33;
            btnCancel.Text = "İptal";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(449, 549);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 36);
            btnSave.TabIndex = 32;
            btnSave.Text = "Güncelle";
            // 
            // txtMinimumStock
            // 
            txtMinimumStock.Location = new Point(23, 502);
            txtMinimumStock.Name = "txtMinimumStock";
            txtMinimumStock.Size = new Size(156, 22);
            txtMinimumStock.TabIndex = 31;
            // 
            // lblMinimumStock
            // 
            lblMinimumStock.Location = new Point(23, 480);
            lblMinimumStock.Name = "lblMinimumStock";
            lblMinimumStock.Size = new Size(82, 16);
            lblMinimumStock.TabIndex = 30;
            lblMinimumStock.Text = "Minimum Stok";
            // 
            // txtSalePrice
            // 
            txtSalePrice.Location = new Point(238, 408);
            txtSalePrice.Name = "txtSalePrice";
            txtSalePrice.Size = new Size(156, 22);
            txtSalePrice.TabIndex = 29;
            // 
            // lblSalePrice
            // 
            lblSalePrice.Location = new Point(238, 377);
            lblSalePrice.Name = "lblSalePrice";
            lblSalePrice.Size = new Size(62, 16);
            lblSalePrice.TabIndex = 28;
            lblSalePrice.Text = "Satış Fiyatı";
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.Location = new Point(16, 408);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(156, 22);
            txtPurchasePrice.TabIndex = 27;
            // 
            // lblPurchasePrice
            // 
            lblPurchasePrice.Location = new Point(16, 386);
            lblPurchasePrice.Name = "lblPurchasePrice";
            lblPurchasePrice.Size = new Size(54, 16);
            lblPurchasePrice.TabIndex = 26;
            lblPurchasePrice.Text = "Alış Fiyatı";
            // 
            // cmbUnit
            // 
            cmbUnit.Location = new Point(16, 335);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbUnit.Size = new Size(156, 22);
            cmbUnit.TabIndex = 25;
            // 
            // lblUnit
            // 
            lblUnit.Location = new Point(16, 304);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(29, 16);
            lblUnit.TabIndex = 24;
            lblUnit.Text = "Birim";
            // 
            // cmbCategory
            // 
            cmbCategory.Location = new Point(16, 256);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCategory.Size = new Size(156, 22);
            cmbCategory.TabIndex = 23;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(23, 218);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(47, 16);
            lblCategory.TabIndex = 22;
            lblCategory.Text = "Kategori";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(16, 177);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(156, 22);
            txtProductName.TabIndex = 21;
            // 
            // lblProductName
            // 
            lblProductName.Location = new Point(23, 140);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(49, 16);
            lblProductName.TabIndex = 20;
            lblProductName.Text = "Ürün Adı";
            // 
            // txtProductCode
            // 
            txtProductCode.Location = new Point(16, 99);
            txtProductCode.Name = "txtProductCode";
            txtProductCode.Size = new Size(156, 22);
            txtProductCode.TabIndex = 19;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(16, 17);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(76, 16);
            lblTitle.TabIndex = 18;
            lblTitle.Text = "Ürün Düzenle";
            // 
            // lblProductCode
            // 
            lblProductCode.Location = new Point(16, 65);
            lblProductCode.Name = "lblProductCode";
            lblProductCode.Size = new Size(59, 16);
            lblProductCode.TabIndex = 17;
            lblProductCode.Text = "Ürün Kodu";
            // 
            // FrmProductEdit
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
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmProductEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ürün Düzenle";
            ((System.ComponentModel.ISupportInitialize)txtMinimumStock.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSalePrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPurchasePrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbUnit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtProductName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtProductCode.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.TextEdit txtMinimumStock;
        private DevExpress.XtraEditors.LabelControl lblMinimumStock;
        private DevExpress.XtraEditors.TextEdit txtSalePrice;
        private DevExpress.XtraEditors.LabelControl lblSalePrice;
        private DevExpress.XtraEditors.TextEdit txtPurchasePrice;
        private DevExpress.XtraEditors.LabelControl lblPurchasePrice;
        private DevExpress.XtraEditors.ComboBoxEdit cmbUnit;
        private DevExpress.XtraEditors.LabelControl lblUnit;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCategory;
        private DevExpress.XtraEditors.LabelControl lblCategory;
        private DevExpress.XtraEditors.TextEdit txtProductName;
        private DevExpress.XtraEditors.LabelControl lblProductName;
        private DevExpress.XtraEditors.TextEdit txtProductCode;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblProductCode;
    }
}