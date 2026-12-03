namespace ParcelDeliveryAndTrackingSystem.Forms
{
    partial class CustomerDashboardForm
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
            this.grpBook = new System.Windows.Forms.GroupBox();
            this.lblRecName = new System.Windows.Forms.Label();
            this.txtRecName = new System.Windows.Forms.TextBox();
            this.lblRecPhone = new System.Windows.Forms.Label();
            this.txtRecPhone = new System.Windows.Forms.TextBox();
            this.lblRecAddress = new System.Windows.Forms.Label();
            this.txtRecAddress = new System.Windows.Forms.TextBox();
            this.lblWeight = new System.Windows.Forms.Label();
            this.numWeight = new System.Windows.Forms.NumericUpDown();
            this.lblPayment = new System.Windows.Forms.Label();
            this.cmbPayment = new System.Windows.Forms.ComboBox();
            this.lblCharge = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.lblMyParcels = new System.Windows.Forms.Label();
            this.dgvMyParcels = new System.Windows.Forms.DataGridView();
            this.grpBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyParcels)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblHeader.Location = new System.Drawing.Point(20, 15);
            this.lblHeader.Text = "Customer Portal";

            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(750, 14);
            this.btnLogout.Size = new System.Drawing.Size(90, 30);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.grpBook.Controls.Add(this.btnBook);
            this.grpBook.Controls.Add(this.lblCharge);
            this.grpBook.Controls.Add(this.cmbPayment);
            this.grpBook.Controls.Add(this.lblPayment);
            this.grpBook.Controls.Add(this.numWeight);
            this.grpBook.Controls.Add(this.lblWeight);
            this.grpBook.Controls.Add(this.txtRecAddress);
            this.grpBook.Controls.Add(this.lblRecAddress);
            this.grpBook.Controls.Add(this.txtRecPhone);
            this.grpBook.Controls.Add(this.lblRecPhone);
            this.grpBook.Controls.Add(this.txtRecName);
            this.grpBook.Controls.Add(this.lblRecName);
            this.grpBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBook.Location = new System.Drawing.Point(20, 55);
            this.grpBook.Size = new System.Drawing.Size(290, 410);
            this.grpBook.TabStop = false;
            this.grpBook.Text = "Book a New Parcel";

            this.lblRecName.AutoSize = true;
            this.lblRecName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecName.Location = new System.Drawing.Point(15, 30);
            this.lblRecName.Text = "Receiver Name:";

            this.txtRecName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRecName.Location = new System.Drawing.Point(18, 50);
            this.txtRecName.Size = new System.Drawing.Size(250, 24);

            this.lblRecPhone.AutoSize = true;
            this.lblRecPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecPhone.Location = new System.Drawing.Point(15, 85);
            this.lblRecPhone.Text = "Receiver Phone:";

            this.txtRecPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRecPhone.Location = new System.Drawing.Point(18, 105);
            this.txtRecPhone.Size = new System.Drawing.Size(250, 24);

            this.lblRecAddress.AutoSize = true;
            this.lblRecAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecAddress.Location = new System.Drawing.Point(15, 140);
            this.lblRecAddress.Text = "Delivery Address:";

            this.txtRecAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRecAddress.Location = new System.Drawing.Point(18, 160);
            this.txtRecAddress.Size = new System.Drawing.Size(250, 24);

            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblWeight.Location = new System.Drawing.Point(15, 195);
            this.lblWeight.Text = "Weight (KG):";

            this.numWeight.DecimalPlaces = 1;
            this.numWeight.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numWeight.Location = new System.Drawing.Point(18, 215);
            this.numWeight.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numWeight.Size = new System.Drawing.Size(250, 24);
            this.numWeight.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numWeight.ValueChanged += new System.EventHandler(this.numWeight_ValueChanged);

            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPayment.Location = new System.Drawing.Point(15, 250);
            this.lblPayment.Text = "Payment Method:";

            this.cmbPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPayment.Items.AddRange(new object[] { "Cash on Delivery", "bKash / Nagad", "Card" });
            this.cmbPayment.Location = new System.Drawing.Point(18, 270);
            this.cmbPayment.Size = new System.Drawing.Size(250, 24);
            this.cmbPayment.SelectedIndex = 0;

            this.lblCharge.AutoSize = true;
            this.lblCharge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCharge.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblCharge.Location = new System.Drawing.Point(15, 310);
            this.lblCharge.Text = "Delivery Charge: 80 BDT";

            this.btnBook.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.Location = new System.Drawing.Point(18, 350);
            this.btnBook.Size = new System.Drawing.Size(250, 38);
            this.btnBook.Text = "Confirm Booking";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);

            this.lblMyParcels.AutoSize = true;
            this.lblMyParcels.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMyParcels.Location = new System.Drawing.Point(325, 58);
            this.lblMyParcels.Text = "My Booked Parcels (Copy Tracking Number to Track):";

            this.dgvMyParcels.AllowUserToAddRows = false;
            this.dgvMyParcels.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyParcels.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyParcels.Location = new System.Drawing.Point(328, 88);
            this.dgvMyParcels.ReadOnly = true;
            this.dgvMyParcels.Size = new System.Drawing.Size(512, 377);

            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(860, 490);
            this.Controls.Add(this.dgvMyParcels);
            this.Controls.Add(this.lblMyParcels);
            this.Controls.Add(this.grpBook);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblHeader);
            this.Name = "CustomerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Dashboard";
            this.grpBook.ResumeLayout(false);
            this.grpBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyParcels)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblRecName;
        private System.Windows.Forms.Label lblRecPhone;
        private System.Windows.Forms.Label lblRecAddress;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblCharge;
        private System.Windows.Forms.Label lblMyParcels;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.GroupBox grpBook;
        private System.Windows.Forms.TextBox txtRecName;
        private System.Windows.Forms.TextBox txtRecPhone;
        private System.Windows.Forms.TextBox txtRecAddress;
        private System.Windows.Forms.NumericUpDown numWeight;
        private System.Windows.Forms.ComboBox cmbPayment;
        private System.Windows.Forms.DataGridView dgvMyParcels;
    }
}

