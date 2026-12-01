namespace SmartStock.UI
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLogin = new DevExpress.XtraEditors.PanelControl();
            btnLogin = new DevExpress.XtraEditors.SimpleButton();
            txtPassword = new DevExpress.XtraEditors.TextEdit();
            lblLogin = new DevExpress.XtraEditors.LabelControl();
            txtUsername = new DevExpress.XtraEditors.TextEdit();
            lblSubtitle = new DevExpress.XtraEditors.LabelControl();
            lblTitle = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)pnlLogin).BeginInit();
            pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtUsername.Properties).BeginInit();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.Appearance.BackColor = Color.White;
            pnlLogin.Appearance.Options.UseBackColor = true;
            pnlLogin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(lblLogin);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblSubtitle);
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Location = new Point(300, 70);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(400, 420);
            pnlLogin.TabIndex = 0;
            // 
            // btnLogin
            // 
            btnLogin.Appearance.BackColor = Color.FromArgb(40, 105, 175);
            btnLogin.Appearance.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLogin.Appearance.ForeColor = Color.White;
            btnLogin.Appearance.Options.UseBackColor = true;
            btnLogin.Appearance.Options.UseFont = true;
            btnLogin.Appearance.Options.UseForeColor = true;
            btnLogin.Location = new Point(35, 198);
            btnLogin.LookAndFeel.UseDefaultLookAndFeel = false;
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(320, 45);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "GİRİŞ YAP";
            btnLogin.Click += this.btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(35, 159);
            txtPassword.Name = "txtPassword";
            txtPassword.Properties.NullText = "Şifrenizi giriniz";
            txtPassword.Properties.NullValuePrompt = "Şifrenizi giriniz";
            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Size = new Size(320, 22);
            txtPassword.TabIndex = 5;
            // 
            // lblLogin
            // 
            lblLogin.Appearance.Font = new Font("Microsoft Sans Serif", 14F);
            lblLogin.Appearance.Options.UseFont = true;
            lblLogin.Location = new Point(35, 89);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(144, 29);
            lblLogin.TabIndex = 4;
            lblLogin.Text = "Sisteme Giriş";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(35, 120);
            txtUsername.Name = "txtUsername";
            txtUsername.Properties.Name = "txtUsername";
            txtUsername.Properties.NullText = "Kullanıcı adınızı giriniz";
            txtUsername.Properties.NullValuePrompt = "Kullanıcı adınızı giriniz";
            txtUsername.Size = new Size(320, 22);
            txtUsername.TabIndex = 3;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Appearance.Font = new Font("Segoe UI", 9F);
            lblSubtitle.Appearance.ForeColor = Color.FromArgb(110, 120, 135);
            lblSubtitle.Appearance.Options.UseFont = true;
            lblSubtitle.Appearance.Options.UseForeColor = true;
            lblSubtitle.Location = new Point(75, 49);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(237, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Akıllı Depo ve Stok Yönetim Sistemi";
            // 
            // lblTitle
            // 
            lblTitle.Appearance.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.Appearance.ForeColor = Color.FromArgb(40, 75, 120);
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.Options.UseForeColor = true;
            lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTitle.Location = new Point(98, 3);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(203, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SmartStock";
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(982, 553);
            Controls.Add(pnlLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SmartStock - Giriş";
            ((System.ComponentModel.ISupportInitialize)pnlLogin).EndInit();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtUsername.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlLogin;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl lblSubtitle;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.TextEdit txtUsername;
        private DevExpress.XtraEditors.LabelControl lblLogin;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.SimpleButton btnLogin;
    }
}
