
namespace SmartStock.UI.Forms
{
    partial class FrmSupplierAdd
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
            lblSupplierName = new DevExpress.XtraEditors.LabelControl();
            txtSupplierName = new DevExpress.XtraEditors.TextEdit();
            lblContactPerson = new DevExpress.XtraEditors.LabelControl();
            txtContactPerson = new DevExpress.XtraEditors.TextEdit();
            lblPhone = new DevExpress.XtraEditors.LabelControl();
            txtPhone = new DevExpress.XtraEditors.TextEdit();
            lblEmail = new DevExpress.XtraEditors.LabelControl();
            txtEmail = new DevExpress.XtraEditors.TextEdit();
            lblAddress = new DevExpress.XtraEditors.LabelControl();
            txtAddress = new DevExpress.XtraEditors.MemoEdit();
            lblTaxNumber = new DevExpress.XtraEditors.LabelControl();
            txtTaxNumber = new DevExpress.XtraEditors.TextEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)txtSupplierName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtContactPerson.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPhone.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEmail.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAddress.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTaxNumber.Properties).BeginInit();

            SuspendLayout();

            // lblSupplierName
            lblSupplierName.Location = new Point(23, 27);
            lblSupplierName.Name = "lblSupplierName";
            lblSupplierName.Size = new Size(74, 16);
            lblSupplierName.TabIndex = 0;
            lblSupplierName.Text = "Tedarikçi Adı";

            // txtSupplierName
            txtSupplierName.Location = new Point(23, 58);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(192, 22);
            txtSupplierName.TabIndex = 1;
            txtSupplierName.Properties.MaxLength = 150;

            // lblContactPerson
            lblContactPerson.Location = new Point(23, 115);
            lblContactPerson.Name = "lblContactPerson";
            lblContactPerson.Size = new Size(46, 16);
            lblContactPerson.TabIndex = 2;
            lblContactPerson.Text = "İlgili Kişi";

            // txtContactPerson
            txtContactPerson.Location = new Point(23, 150);
            txtContactPerson.Name = "txtContactPerson";
            txtContactPerson.Size = new Size(192, 22);
            txtContactPerson.TabIndex = 3;

            // lblPhone
            lblPhone.Location = new Point(268, 197);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(43, 16);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Telefon";

            // txtPhone
            txtPhone.Location = new Point(268, 236);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(192, 22);
            txtPhone.TabIndex = 5;

            // lblEmail
            lblEmail.Location = new Point(268, 30);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(43, 16);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "E-posta";

            // txtEmail
            txtEmail.Location = new Point(268, 58);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(192, 22);
            txtEmail.TabIndex = 8;

            // lblAddress
            lblAddress.Location = new Point(23, 197);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(33, 16);
            lblAddress.TabIndex = 9;
            lblAddress.Text = "Adres";

            // txtAddress
            txtAddress.Location = new Point(23, 234);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(192, 120);
            txtAddress.TabIndex = 10;

            // lblTaxNumber
            lblTaxNumber.Location = new Point(268, 116);
            lblTaxNumber.Name = "lblTaxNumber";
            lblTaxNumber.Size = new Size(88, 16);
            lblTaxNumber.TabIndex = 11;
            lblTaxNumber.Text = "Vergi Numarası";

            // txtTaxNumber
            txtTaxNumber.Location = new Point(268, 150);
            txtTaxNumber.Name = "txtTaxNumber";
            txtTaxNumber.Size = new Size(192, 22);
            txtTaxNumber.TabIndex = 12;

            // btnSave
            btnSave.Location = new Point(452, 442);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 36);
            btnSave.TabIndex = 13;
            btnSave.Text = "Kaydet";

            // btnCancel
            btnCancel.Location = new Point(303, 442);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "İptal";

            // FrmSupplierAdd
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 503);

            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtTaxNumber);
            Controls.Add(lblTaxNumber);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtContactPerson);
            Controls.Add(lblContactPerson);
            Controls.Add(txtSupplierName);
            Controls.Add(lblSupplierName);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSupplierAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni Tedarikçi Ekle";

            ((System.ComponentModel.ISupportInitialize)txtSupplierName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtContactPerson.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPhone.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEmail.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAddress.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTaxNumber.Properties).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblSupplierName;
        private DevExpress.XtraEditors.TextEdit txtSupplierName;

        private DevExpress.XtraEditors.LabelControl lblContactPerson;
        private DevExpress.XtraEditors.TextEdit txtContactPerson;

        private DevExpress.XtraEditors.LabelControl lblPhone;
        private DevExpress.XtraEditors.TextEdit txtPhone;

        private DevExpress.XtraEditors.LabelControl lblEmail;
        private DevExpress.XtraEditors.TextEdit txtEmail;

        private DevExpress.XtraEditors.LabelControl lblAddress;
        private DevExpress.XtraEditors.MemoEdit txtAddress;

        private DevExpress.XtraEditors.LabelControl lblTaxNumber;
        private DevExpress.XtraEditors.TextEdit txtTaxNumber;

        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
