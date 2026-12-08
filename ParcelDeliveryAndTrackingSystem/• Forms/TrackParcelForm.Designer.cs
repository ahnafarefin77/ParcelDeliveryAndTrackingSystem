namespace ParcelDeliveryAndTrackingSystem.Forms
{
    partial class TrackParcelForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTracking = new System.Windows.Forms.Label();
            this.txtTrackingNo = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblStatusSummary = new System.Windows.Forms.Label();
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblTitle.Location = new System.Drawing.Point(175, 20);
            this.lblTitle.Text = "Live Parcel Tracking";

            this.lblTracking.AutoSize = true;
            this.lblTracking.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTracking.Location = new System.Drawing.Point(40, 75);
            this.lblTracking.Text = "Enter Tracking Number (e.g., TRK-1001):";

            this.txtTrackingNo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTrackingNo.Location = new System.Drawing.Point(43, 100);
            this.txtTrackingNo.Size = new System.Drawing.Size(340, 27);

            this.btnSearch.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(395, 98);
            this.btnSearch.Size = new System.Drawing.Size(120, 31);
            this.btnSearch.Text = "Track Now";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.lblStatusSummary.AutoSize = true;
            this.lblStatusSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusSummary.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblStatusSummary.Location = new System.Drawing.Point(40, 145);
            this.lblStatusSummary.Text = "Parcel Details: Please enter a Tracking Number to search.";

            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLogs.BackgroundColor = System.Drawing.Color.White;
            this.dgvLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLogs.Location = new System.Drawing.Point(43, 185);
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.Size = new System.Drawing.Size(472, 180);

            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClose.Location = new System.Drawing.Point(415, 380);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(560, 430);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvLogs);
            this.Controls.Add(this.lblStatusSummary);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtTrackingNo);
            this.Controls.Add(this.lblTracking);
            this.Controls.Add(this.lblTitle);
            this.Name = "TrackParcelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Live Parcel Tracking";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblTracking, lblStatusSummary;
        private System.Windows.Forms.TextBox txtTrackingNo;
        private System.Windows.Forms.Button btnSearch, btnClose;
        private System.Windows.Forms.DataGridView dgvLogs;
    }
}
