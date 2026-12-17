namespace ParcelDeliveryAndTrackingSystem
{
    partial class CompanyDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnAcceptBid;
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
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnAcceptBid = new System.Windows.Forms.Button();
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
            this.lblTitle.Text = "COMPANY PANEL";

            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(675, 15);
            this.btnLogout.Size = new System.Drawing.Size(85, 30);
            this.btnLogout.Text = "Logout";

            this.l1.Location = new System.Drawing.Point(20, 80); this.l1.Text = "Customer Name:"; this.l1.ForeColor = System.Drawing.Color.Indigo;
            this.txtCustomer.Location = new System.Drawing.Point(20, 105); this.txtCustomer.Size = new System.Drawing.Size(200, 25);

            this.l2.Location = new System.Drawing.Point(20, 145); this.l2.Text = "Delivery Address:"; this.l2.ForeColor = System.Drawing.Color.Indigo;
            this.txtAddress.Location = new System.Drawing.Point(20, 170); this.txtAddress.Size = new System.Drawing.Size(200, 25);

            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(128, 0, 128);
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(20, 215);
            this.btnCreate.Size = new System.Drawing.Size(200, 35);
            this.btnCreate.Text = "Post Parcel for Bid";

            this.btnAcceptBid.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnAcceptBid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcceptBid.ForeColor = System.Drawing.Color.White;
            this.btnAcceptBid.Location = new System.Drawing.Point(20, 265);
            this.btnAcceptBid.Size = new System.Drawing.Size(200, 35);
            this.btnAcceptBid.Text = "Accept Rider Bid";

            this.dgv.Location = new System.Drawing.Point(240, 80);
            this.dgv.Size = new System.Drawing.Size(520, 350);
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.BackColor = System.Drawing.Color.FromArgb(248, 245, 255);
            this.ClientSize = new System.Drawing.Size(780, 450);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.dgv, this.btnAcceptBid, this.btnCreate, this.txtAddress, this.l2, this.txtCustomer, this.l1, this.pnlTop });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
