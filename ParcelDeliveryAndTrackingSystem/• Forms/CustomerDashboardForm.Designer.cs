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
            this.btnBook = new System.Windows.Forms.Button();
            this.lblCharge = new System.Windows.Forms.Label();
            this.cmbPayment = new System.Windows.Forms.ComboBox();
            this.lblPayment = new System.Windows.Forms.Label();
            this.numWeight = new System.Windows.Forms.NumericUpDown();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtRecAddress = new System.Windows.Forms.TextBox();
            this.lblRecAddress = new System.Windows.Forms.Label();
            this.txtRecPhone = new System.Windows.Forms.TextBox();
            this.lblRecPhone = new System.Windows.Forms.Label();
            this.txtRecName = new System.Windows.Forms.TextBox();
            this.lblRecName = new System.Windows.Forms.Label();
            this.lblMyParcels = new System.Windows.Forms.Label();
            this.dgvMyParcels = new System.Windows.Forms.DataGridView();
            this.grpBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyParcels)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblHeader.Location = new System.Drawing.Point(20, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(200, 32);
            this.lblHeader.TabIndex = 4;
            this.lblHeader.Text = "Customer Portal";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(750, 14);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(90, 30);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // grpBook
            // 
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
            this.grpBook.Name = "grpBook";
            this.grpBook.Size = new System.Drawing.Size(290, 410);
            this.grpBook.TabIndex = 2;
            this.grpBook.TabStop = false;
            this.grpBook.Text = "Book a New Parcel";
            // 
            // btnBook
            // 
            this.btnBook.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.Location = new System.Drawing.Point(18, 350);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(250, 38);
            this.btnBook.TabIndex = 0;
            this.btnBook.Text = "Confirm Booking";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // lblCharge
            // 
            this.lblCharge.AutoSize = true;
            this.lblCharge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCharge.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblCharge.Location = new System.Drawing.Point(15, 310);
            this.lblCharge.Name = "lblCharge";
            this.lblCharge.Size = new System.Drawing.Size(226, 25);
            this.lblCharge.TabIndex = 1;
            this.lblCharge.Text = "Delivery Charge: 80 BDT";
            // 
            // cmbPayment
            // 
            this.cmbPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPayment.Items.AddRange(new object[] {
            "Cash on Delivery",
            "bKash / Nagad",
            "Card"});
            this.cmbPayment.Location = new System.Drawing.Point(18, 270);
            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Size = new System.Drawing.Size(250, 29);
            this.cmbPayment.TabIndex = 2;
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPayment.Location = new System.Drawing.Point(15, 250);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(131, 21);
            this.lblPayment.TabIndex = 3;
            this.lblPayment.Text = "Payment Method:";
            // 
            // numWeight
            // 
            this.numWeight.DecimalPlaces = 1;
            this.numWeight.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numWeight.Location = new System.Drawing.Point(18, 215);
            this.numWeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numWeight.Name = "numWeight";
            this.numWeight.Size = new System.Drawing.Size(250, 29);
            this.numWeight.TabIndex = 4;
            this.numWeight.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numWeight.ValueChanged += new System.EventHandler(this.numWeight_ValueChanged);
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblWeight.Location = new System.Drawing.Point(15, 195);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(95, 21);
            this.lblWeight.TabIndex = 5;
            this.lblWeight.Text = "Weight (KG):";
            // 
            // txtRecAddress
            // 
            this.txtRecAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRecAddress.Location = new System.Drawing.Point(18, 160);
            this.txtRecAddress.Name = "txtRecAddress";
            this.txtRecAddress.Size = new System.Drawing.Size(250, 29);
            this.txtRecAddress.TabIndex = 6;
            // 
            // lblRecAddress
            // 
            this.lblRecAddress.AutoSize = true;
            this.lblRecAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecAddress.Location = new System.Drawing.Point(15, 140);
            this.lblRecAddress.Name = "lblRecAddress";
            this.lblRecAddress.Size = new System.Drawing.Size(130, 21);
            this.lblRecAddress.TabIndex = 7;
            this.lblRecAddress.Text = "Delivery Address:";
            // 
            // txtRecPhone
            // 
            this.txtRecPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRecPhone.Location = new System.Drawing.Point(18, 105);
            this.txtRecPhone.Name = "txtRecPhone";
            this.txtRecPhone.Size = new System.Drawing.Size(250, 29);
            this.txtRecPhone.TabIndex = 8;
            // 
            // lblRecPhone
            // 
            this.lblRecPhone.AutoSize = true;
            this.lblRecPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecPhone.Location = new System.Drawing.Point(15, 85);
            this.lblRecPhone.Name = "lblRecPhone";
            this.lblRecPhone.Size = new System.Drawing.Size(120, 21);
            this.lblRecPhone.TabIndex = 9;
            this.lblRecPhone.Text = "Receiver Phone:";
            // 
            // txtRecName
            // 
            this.txtRecName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRecName.Location = new System.Drawing.Point(18, 50);
            this.txtRecName.Name = "txtRecName";
            this.txtRecName.Size = new System.Drawing.Size(250, 29);
            this.txtRecName.TabIndex = 10;
            // 
            // lblRecName
            // 
            this.lblRecName.AutoSize = true;
            this.lblRecName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecName.Location = new System.Drawing.Point(15, 30);
            this.lblRecName.Name = "lblRecName";
            this.lblRecName.Size = new System.Drawing.Size(118, 21);
            this.lblRecName.TabIndex = 11;
            this.lblRecName.Text = "Receiver Name:";
            // 
            // lblMyParcels
            // 
            this.lblMyParcels.AutoSize = true;
            this.lblMyParcels.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMyParcels.Location = new System.Drawing.Point(325, 58);
            this.lblMyParcels.Name = "lblMyParcels";
            this.lblMyParcels.Size = new System.Drawing.Size(489, 25);
            this.lblMyParcels.TabIndex = 1;
            this.lblMyParcels.Text = "My Booked Parcels (Copy Tracking Number to Track):";
            // 
            // dgvMyParcels
            // 
            this.dgvMyParcels.AllowUserToAddRows = false;
            this.dgvMyParcels.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyParcels.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyParcels.ColumnHeadersHeight = 29;
            this.dgvMyParcels.Location = new System.Drawing.Point(328, 88);
            this.dgvMyParcels.Name = "dgvMyParcels";
            this.dgvMyParcels.ReadOnly = true;
            this.dgvMyParcels.RowHeadersWidth = 51;
            this.dgvMyParcels.Size = new System.Drawing.Size(512, 377);
            this.dgvMyParcels.TabIndex = 0;
            // 
            // CustomerDashboardForm
            // 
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
            this.Load += new System.EventHandler(this.CustomerDashboardForm_Load);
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

