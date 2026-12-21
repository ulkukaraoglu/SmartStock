
namespace SmartStock.UI.Forms
{
    partial class FrmSupplierEdit
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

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

            btnUpdate = new DevExpress.XtraEditors.SimpleButton();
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
            lblSupplierName.Text = "Tedarikçi Adı";

            // txtSupplierName
            txtSupplierName.Location = new Point(23, 58);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(192, 22);
            txtSupplierName.Properties.MaxLength = 150;
            txtSupplierName.TabIndex = 0;

            // lblContactPerson
            lblContactPerson.Location = new Point(23, 115);
            lblContactPerson.Name = "lblContactPerson";
            lblContactPerson.Text = "İlgili Kişi";

            // txtContactPerson
            txtContactPerson.Location = new Point(23, 150);
            txtContactPerson.Name = "txtContactPerson";
            txtContactPerson.Size = new Size(192, 22);
            txtContactPerson.TabIndex = 1;

            // lblPhone
            lblPhone.Location = new Point(268, 197);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Telefon";

            // txtPhone
            txtPhone.Location = new Point(268, 236);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(192, 22);
            txtPhone.TabIndex = 2;

            // lblEmail
            lblEmail.Location = new Point(268, 30);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "E-posta";

            // txtEmail
            txtEmail.Location = new Point(268, 58);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(192, 22);
            txtEmail.TabIndex = 3;

            // lblAddress
            lblAddress.Location = new Point(23, 197);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Adres";

            // txtAddress
            txtAddress.Location = new Point(23, 234);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(192, 120);
            txtAddress.TabIndex = 4;

            // lblTaxNumber
            lblTaxNumber.Location = new Point(268, 116);
            lblTaxNumber.Name = "lblTaxNumber";
            lblTaxNumber.Text = "Vergi Numarası";

            // txtTaxNumber
            txtTaxNumber.Location = new Point(268, 150);
            txtTaxNumber.Name = "txtTaxNumber";
            txtTaxNumber.Size = new Size(192, 22);
            txtTaxNumber.TabIndex = 5;

            // btnUpdate
            btnUpdate.Location = new Point(452, 442);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(118, 36);
            btnUpdate.Text = "Güncelle";
            btnUpdate.TabIndex = 6;

            // btnCancel
            btnCancel.Location = new Point(303, 442);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.Text = "İptal";
            btnCancel.TabIndex = 7;

            // FrmSupplierEdit
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 503);

            Controls.Add(btnCancel);
            Controls.Add(btnUpdate);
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
            Name = "FrmSupplierEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tedarikçi Düzenle";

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

        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
