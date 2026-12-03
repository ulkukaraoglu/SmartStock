namespace SmartStock.UI.Forms
{
    partial class FrmCategoryEdit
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
            lblCategoryName = new DevExpress.XtraEditors.LabelControl();
            txtCategoryName = new DevExpress.XtraEditors.TextEdit();
            btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtCategoryName.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblCategoryName
            // 
            lblCategoryName.Location = new Point(27, 42);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(69, 16);
            lblCategoryName.TabIndex = 0;
            lblCategoryName.Text = "Kategori Adı";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(27, 82);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(156, 22);
            txtCategoryName.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(43, 155);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(118, 36);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Güncelle";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(180, 155);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "İptal";
            // 
            // FrmCategoryEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 203);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdate);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCategoryEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kategori Düzenle";
            ((System.ComponentModel.ISupportInitialize)txtCategoryName.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblCategoryName;
        private DevExpress.XtraEditors.TextEdit txtCategoryName;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}