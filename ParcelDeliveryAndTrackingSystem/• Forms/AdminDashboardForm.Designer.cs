namespace ParcelDeliveryAndTrackingSystem.Forms
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblUsers = new System.Windows.Forms.Label();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnSuspend = new System.Windows.Forms.Button();
            this.lblAllParcels = new System.Windows.Forms.Label();
            this.dgvAllParcels = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllParcels)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblHeader.Location = new System.Drawing.Point(20, 15);
            this.lblHeader.Text = "Super Admin Dashboard";

            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(770, 14);
            this.btnLogout.Size = new System.Drawing.Size(90, 30);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStats.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblStats.Location = new System.Drawing.Point(20, 50);
            this.lblStats.Text = "Total Parcels: 0 | Total Revenue: 0 BDT";

            this.lblUsers.AutoSize = true;
            this.lblUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsers.Location = new System.Drawing.Point(20, 85);
            this.lblUsers.Text = "Manage Users & Approve Riders:";

            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.Location = new System.Drawing.Point(23, 110);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(837, 150);

            this.btnApprove.BackColor = System.Drawing.Color.SeaGreen;
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Location = new System.Drawing.Point(23, 268);
            this.btnApprove.Size = new System.Drawing.Size(160, 32);
            this.btnApprove.Text = "Approve / Activate";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);

            this.btnSuspend.BackColor = System.Drawing.Color.DarkOrange;
            this.btnSuspend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuspend.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSuspend.ForeColor = System.Drawing.Color.White;
            this.btnSuspend.Location = new System.Drawing.Point(195, 268);
            this.btnSuspend.Size = new System.Drawing.Size(140, 32);
            this.btnSuspend.Text = "Suspend User";
            this.btnSuspend.UseVisualStyleBackColor = false;
            this.btnSuspend.Click += new System.EventHandler(this.btnSuspend_Click);

            this.lblAllParcels.AutoSize = true;
            this.lblAllParcels.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAllParcels.Location = new System.Drawing.Point(20, 315);
            this.lblAllParcels.Text = "All System Parcels:";

            this.dgvAllParcels.AllowUserToAddRows = false;
            this.dgvAllParcels.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllParcels.BackgroundColor = System.Drawing.Color.White;
            this.dgvAllParcels.Location = new System.Drawing.Point(23, 340);
            this.dgvAllParcels.ReadOnly = true;
            this.dgvAllParcels.Size = new System.Drawing.Size(837, 175);

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(885, 535);
            this.Controls.Add(this.dgvAllParcels);
            this.Controls.Add(this.lblAllParcels);
            this.Controls.Add(this.btnSuspend);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.lblUsers);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblHeader);
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Super Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllParcels)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeader, lblStats, lblUsers, lblAllParcels;
        private System.Windows.Forms.Button btnLogout, btnApprove, btnSuspend;
        private System.Windows.Forms.DataGridView dgvUsers, dgvAllParcels;
    }
}
