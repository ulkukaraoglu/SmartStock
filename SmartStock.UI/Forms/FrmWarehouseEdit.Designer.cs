namespace SmartStock.UI.Forms
{
    partial class FrmWarehouseEdit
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
            lblWarehouseName = new DevExpress.XtraEditors.LabelControl();
            txtWarehouseName = new DevExpress.XtraEditors.TextEdit();
            lblAddress = new DevExpress.XtraEditors.LabelControl();
            txtAddress = new DevExpress.XtraEditors.MemoEdit();
            lblDescription = new DevExpress.XtraEditors.LabelControl();
            txtDescription = new DevExpress.XtraEditors.MemoEdit();
            btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtWarehouseName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAddress.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDescription.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblWarehouseName
            // 
            lblWarehouseName.Location = new Point(34, 39);
            lblWarehouseName.Name = "lblWarehouseName";
            lblWarehouseName.Size = new Size(51, 16);
            lblWarehouseName.TabIndex = 0;
            lblWarehouseName.Text = "Depo Adı";
            // 
            // txtWarehouseName
            // 
            txtWarehouseName.Location = new Point(124, 36);
            txtWarehouseName.Name = "txtWarehouseName";
            txtWarehouseName.Size = new Size(156, 22);
            txtWarehouseName.TabIndex = 1;
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(34, 85);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(33, 16);
            lblAddress.TabIndex = 2;
            lblAddress.Text = "Adres";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(124, 83);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(156, 93);
            txtAddress.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.Location = new Point(331, 39);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(51, 16);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Açıklama";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(331, 72);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(189, 120);
            txtDescription.TabIndex = 5;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(142, 220);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(118, 36);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Güncelle";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(308, 220);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "İptal";
            // 
            // FrmWarehouseEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 383);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdate);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtWarehouseName);
            Controls.Add(lblWarehouseName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmWarehouseEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Depo Düzenle";
            ((System.ComponentModel.ISupportInitialize)txtWarehouseName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAddress.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDescription.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblWarehouseName;
        private DevExpress.XtraEditors.TextEdit txtWarehouseName;
        private DevExpress.XtraEditors.LabelControl lblAddress;
        private DevExpress.XtraEditors.MemoEdit txtAddress;
        private DevExpress.XtraEditors.LabelControl lblDescription;
        private DevExpress.XtraEditors.MemoEdit txtDescription;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}