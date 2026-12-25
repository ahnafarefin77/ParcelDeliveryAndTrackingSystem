namespace ParcelDeliveryAndTrackingSystem
{
    partial class RiderDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TextBox txtBid;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnBid;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.Label l2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.txtBid = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnBid = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.l1 = new System.Windows.Forms.Label();
            this.l2 = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(780, 60);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Size = new System.Drawing.Size(500, 28);
            this.lblTitle.Text = "RIDER BIDDING PANEL";

            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(675, 15);
            this.btnLogout.Size = new System.Drawing.Size(85, 30);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.l1.Location = new System.Drawing.Point(20, 80); this.l1.Text = "Your Bid Amount (Tk):"; this.l1.ForeColor = System.Drawing.Color.Indigo;
            this.txtBid.Location = new System.Drawing.Point(20, 105); this.txtBid.Size = new System.Drawing.Size(200, 25);

            this.btnBid.BackColor = System.Drawing.Color.FromArgb(128, 0, 128);
            this.btnBid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBid.ForeColor = System.Drawing.Color.White;
            this.btnBid.Location = new System.Drawing.Point(20, 145);
            this.btnBid.Size = new System.Drawing.Size(200, 35);
            this.btnBid.Text = "Submit Bid";
            this.btnBid.Click += new System.EventHandler(this.btnBid_Click);

            this.l2.Location = new System.Drawing.Point(20, 200); this.l2.Text = "Update Status:"; this.l2.ForeColor = System.Drawing.Color.Indigo;
            this.cmbStatus.Location = new System.Drawing.Point(20, 225); this.cmbStatus.Size = new System.Drawing.Size(200, 25);
            this.cmbStatus.Items.AddRange(new object[] { "Picked Up", "In Transit", "Delivered" });

            this.btnUpdate.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(20, 265);
            this.btnUpdate.Size = new System.Drawing.Size(200, 35);
            this.btnUpdate.Text = "Update Delivery Status";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.dgv.Location = new System.Drawing.Point(240, 80);
            this.dgv.Size = new System.Drawing.Size(520, 350);
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.BackColor = System.Drawing.Color.FromArgb(248, 245, 255);
            this.ClientSize = new System.Drawing.Size(780, 450);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.dgv, this.btnUpdate, this.cmbStatus, this.l2, this.btnBid, this.txtBid, this.l1, this.pnlTop });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
