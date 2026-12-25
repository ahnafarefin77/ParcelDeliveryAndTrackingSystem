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
        private System.Windows.Forms.Button btnRejectBid;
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
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnAcceptBid = new System.Windows.Forms.Button();
            this.btnRejectBid = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.l1 = new System.Windows.Forms.Label();
            this.l2 = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(0)))), ((int)(((byte)(130)))));
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(780, 60);
            this.pnlTop.TabIndex = 7;
            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(675, 15);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(85, 30);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 28);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "COMPANY PANEL";
            this.txtCustomer.Location = new System.Drawing.Point(20, 105);
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Size = new System.Drawing.Size(200, 20);
            this.txtCustomer.TabIndex = 5;
            this.txtAddress.Location = new System.Drawing.Point(20, 170);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(200, 20);
            this.txtAddress.TabIndex = 3;
            this.btnAcceptBid.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnAcceptBid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcceptBid.ForeColor = System.Drawing.Color.White;
            this.btnAcceptBid.Location = new System.Drawing.Point(20, 265);
            this.btnAcceptBid.Name = "btnAcceptBid";
            this.btnAcceptBid.Size = new System.Drawing.Size(200, 35);
            this.btnAcceptBid.TabIndex = 1;
            this.btnAcceptBid.Text = "Accept Rider Bid";
            this.btnAcceptBid.UseVisualStyleBackColor = false;
            this.btnAcceptBid.Click += new System.EventHandler(this.btnAcceptBid_Click);
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.Location = new System.Drawing.Point(240, 80);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(520, 350);
            this.dgv.TabIndex = 0;
            this.l1.ForeColor = System.Drawing.Color.Indigo;
            this.l1.Location = new System.Drawing.Point(20, 80);
            this.l1.Name = "l1";
            this.l1.Size = new System.Drawing.Size(100, 23);
            this.l1.TabIndex = 6;
            this.l1.Text = "Customer Name:";
            this.l2.ForeColor = System.Drawing.Color.Indigo;
            this.l2.Location = new System.Drawing.Point(20, 145);
            this.l2.Name = "l2";
            this.l2.Size = new System.Drawing.Size(100, 23);
            this.l2.TabIndex = 4;
            this.l2.Text = "Delivery Address:";
            this.btnRejectBid.Location = new System.Drawing.Point(20, 310);
            this.btnRejectBid.Name = "btnRejectBid";
            this.btnRejectBid.Size = new System.Drawing.Size(200, 35);
            this.btnRejectBid.Text = "Reject Rider Bid";
            this.btnRejectBid.Click += new System.EventHandler(this.btnRejectBid_Click);
            this.Controls.Add(this.btnRejectBid);

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(780, 450);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btnAcceptBid);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.l2);
            this.Controls.Add(this.txtCustomer);
            this.Controls.Add(this.l1);
            this.Controls.Add(this.pnlTop);
            this.Name = "CompanyDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
