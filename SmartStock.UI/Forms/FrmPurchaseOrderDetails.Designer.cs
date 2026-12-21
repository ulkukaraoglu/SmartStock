
namespace SmartStock.UI.Forms
{
    partial class FrmPurchaseOrderDetails
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOrderNumber;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblWarehouse;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.Label lblExpectedDate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCreator;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnReceive;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblWarehouse = new System.Windows.Forms.Label();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.lblExpectedDate = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCreator = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnReceive = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(25, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SATIN ALMA SİPARİŞ DETAYLARI";

            // lblOrderNumber
            this.lblOrderNumber.Location = new System.Drawing.Point(25, 80);
            this.lblOrderNumber.Name = "lblOrderNumber";
            this.lblOrderNumber.Size = new System.Drawing.Size(400, 25);
            this.lblOrderNumber.TabIndex = 1;
            this.lblOrderNumber.Text = "Sipariş No:";

            // lblSupplier
            this.lblSupplier.Location = new System.Drawing.Point(25, 115);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(400, 25);
            this.lblSupplier.TabIndex = 2;
            this.lblSupplier.Text = "Tedarikçi:";

            // lblWarehouse
            this.lblWarehouse.Location = new System.Drawing.Point(25, 150);
            this.lblWarehouse.Name = "lblWarehouse";
            this.lblWarehouse.Size = new System.Drawing.Size(400, 25);
            this.lblWarehouse.TabIndex = 3;
            this.lblWarehouse.Text = "Depo:";

            // lblOrderDate
            this.lblOrderDate.Location = new System.Drawing.Point(480, 80);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(400, 25);
            this.lblOrderDate.TabIndex = 4;
            this.lblOrderDate.Text = "Sipariş Tarihi:";

            // lblExpectedDate
            this.lblExpectedDate.Location = new System.Drawing.Point(480, 115);
            this.lblExpectedDate.Name = "lblExpectedDate";
            this.lblExpectedDate.Size = new System.Drawing.Size(400, 25);
            this.lblExpectedDate.TabIndex = 5;
            this.lblExpectedDate.Text = "Beklenen Teslim:";

            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(480, 150);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(400, 25);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Durum:";

            // lblCreator
            this.lblCreator.Location = new System.Drawing.Point(25, 185);
            this.lblCreator.Name = "lblCreator";
            this.lblCreator.Size = new System.Drawing.Size(400, 25);
            this.lblCreator.TabIndex = 7;
            this.lblCreator.Text = "Oluşturan:";

            // dgvDetails
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            this.dgvDetails.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Location = new System.Drawing.Point(25, 235);
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.Size = new System.Drawing.Size(880, 290);
            this.dgvDetails.TabIndex = 8;

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "DetailId",
                DataPropertyName = "DetailId",
                Visible = false
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "ProductId",
                DataPropertyName = "ProductId",
                Visible = false
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                HeaderText = "Ürün Kodu",
                Name = "ProductCode",
                DataPropertyName = "ProductCode"
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                HeaderText = "Ürün Adı",
                Name = "ProductName",
                DataPropertyName = "ProductName",
                FillWeight = 180
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                HeaderText = "Sipariş Miktarı",
                Name = "Quantity",
                DataPropertyName = "Quantity"
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                HeaderText = "Teslim Alınan",
                Name = "ReceivedQuantity",
                DataPropertyName = "ReceivedQuantity"
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                HeaderText = "Bekleyen",
                Name = "RemainingQuantity",
                DataPropertyName = "RemainingQuantity"
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                HeaderText = "Birim Fiyat",
                Name = "UnitPrice",
                DataPropertyName = "UnitPrice",
                DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            this.dgvDetails.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                HeaderText = "Satır Toplamı",
                Name = "LineTotal",
                DataPropertyName = "LineTotal",
                DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // lblTotal
            this.lblTotal.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(25, 540);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(400, 30);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "Genel Toplam: 0,00 TL";

            // btnReceive
            this.btnReceive.Location = new System.Drawing.Point(620, 535);
            this.btnReceive.Name = "btnReceive";
            this.btnReceive.Size = new System.Drawing.Size(170, 35);
            this.btnReceive.TabIndex = 10;
            this.btnReceive.Text = "Teslim Al";
            this.btnReceive.UseVisualStyleBackColor = true;

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(805, 535);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = true;

            // FrmPurchaseOrderDetails
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblOrderNumber);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.lblWarehouse);
            this.Controls.Add(this.lblOrderDate);
            this.Controls.Add(this.lblExpectedDate);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblCreator);
            this.Controls.Add(this.dgvDetails);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnReceive);
            this.Controls.Add(this.btnClose);
            this.MinimumSize = new System.Drawing.Size(850, 550);
            this.Name = "FrmPurchaseOrderDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Satın Alma Sipariş Detayları";

            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
