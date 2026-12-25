namespace ParcelDeliveryAndTrackingSystem
{
    partial class CustomerDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.TextBox txtTrackID;
        private System.Windows.Forms.Button btnSendParcel;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.DataGridView dgv;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.txtTrackID = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSendParcel = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.pnlTop.Controls.Add(this.btnBack);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(700, 60);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Size = new System.Drawing.Size(400, 30);
            this.lblTitle.Text = "LIVE PARCEL TRACKING";

            this.btnBack.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(580, 15);
            this.btnBack.Size = new System.Drawing.Size(95, 30);
            this.btnBack.Text = "Back to Login";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.txtTrackID.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTrackID.Location = new System.Drawing.Point(20, 80);
            this.txtTrackID.Size = new System.Drawing.Size(250, 27);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(128, 0, 128);
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.Location = new System.Drawing.Point(285, 78);
            this.btnSearch.Size = new System.Drawing.Size(130, 32);
            this.btnSearch.Text = "Track Now";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.Indigo;
            this.lblResult.Location = new System.Drawing.Point(20, 120);
            this.lblResult.Size = new System.Drawing.Size(650, 25);
            this.lblResult.Text = "Enter your Tracking ID above (e.g. PAT-123 or STE-456)";

            this.dgv.Location = new System.Drawing.Point(20, 155);
            this.dgv.Size = new System.Drawing.Size(655, 250);
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ReadOnly = true;

            this.btnSendParcel.Location = new System.Drawing.Point(20, 415);
            this.btnSendParcel.Name = "btnSendParcel";
            this.btnSendParcel.Size = new System.Drawing.Size(200, 35);
            this.btnSendParcel.Text = "Send Parcel";
            this.btnSendParcel.Click += new System.EventHandler(this.btnSendParcel_Click);
            this.Controls.Add(this.btnSendParcel);

            this.BackColor = System.Drawing.Color.FromArgb(248, 245, 255);
            this.ClientSize = new System.Drawing.Size(700, 465);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.dgv, this.lblResult, this.btnSearch, this.txtTrackID, this.pnlTop });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
