namespace SmartStock.UI.Forms
{
    partial class FrmCategoryAdd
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
            lblCategoryName = new Label();
            txtCategoryName = new DevExpress.XtraEditors.TextEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtCategoryName.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(136, 39);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(93, 20);
            lblCategoryName.TabIndex = 0;
            lblCategoryName.Text = "Kategori Adı";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(103, 83);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(156, 22);
            txtCategoryName.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(33, 139);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 36);
            btnSave.TabIndex = 2;
            btnSave.Text = "Kaydet";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(215, 139);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 36);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "İptal";
            // 
            // FrmCategoryAdd
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 203);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCategoryAdd";
            Text = "Yeni Kategori";
            ((System.ComponentModel.ISupportInitialize)txtCategoryName.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCategoryName;
        private DevExpress.XtraEditors.TextEdit txtCategoryName;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}