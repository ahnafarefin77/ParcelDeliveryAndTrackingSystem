using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public partial class RiderDashboard : Form
    {

        public static string LastRiderName = "";
        private TextBox txtRiderInput;

        public RiderDashboard(string name)
        {
            InitializeComponent();
            UITheme.Apply(this);
            AddRiderNameInput();
            BuildLayout(name);
            dgv.SelectionChanged += Dgv_SelectionChanged;

            if (!string.IsNullOrEmpty(LastRiderName))
            {
                txtRiderInput.Text = LastRiderName;
            }

            dgv.DataBindingComplete += (s, e) => FormatRiderGrid();
            LoadData();

            CodeViewer.AttachInput(dgv, "Parcel Table", "RiderDashboard", "LoadData");
            CodeViewer.Attach(btnLogout, "RiderDashboard", "btnLogout_Click");
            CodeViewer.Attach(btnBid, "RiderDashboard", "btnBid_Click");
            CodeViewer.Attach(btnUpdate, "RiderDashboard", "btnUpdate_Click");

            CodeViewer.AttachInput(txtBid, "Bid Amount", "RiderDashboard", "btnBid_Click");
            CodeViewer.AttachInput(txtRiderInput, "Rider Name", "RiderDashboard", "AddRiderNameInput", "btnBid_Click");
            CodeViewer.AttachInput(cmbStatus, "Delivery Status", "RiderDashboard", "btnUpdate_Click");
        }

        private void AddRiderNameInput()
        {
            txtRiderInput = new TextBox { Name = "txtRiderInput" };
        }

        private void BuildLayout(string name)
        {
            var side = UITheme.BuildWorkspace(this, "Rider", name, btnLogout, dgv, "Parcels for riders");
            UITheme.Text(side, "Place a bid", 13F, FontStyle.Bold, UITheme.Ink, 20, 14);
            int y = UITheme.Field(side, "Rider name", txtRiderInput, 20, 46, 260);
            y = UITheme.Field(side, "Bid amount (BDT)", txtBid, 20, y, 260);
            UITheme.PlaceButton(side, btnBid, "Place bid", PillKind.Dark, 20, y, 260);
            UITheme.Text(side, "Update delivery", 13F, FontStyle.Bold, UITheme.Ink, 20, y + 58);
            y = UITheme.Field(side, "Delivery status", cmbStatus, 20, y + 90, 260);
            UITheme.PlaceButton(side, btnUpdate, "Update status", PillKind.Lime, 20, y, 260);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void btnBid_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a parcel row to place a bid!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentStatus = dgv.SelectedRows[0].Cells["Status"].Value?.ToString() ?? "";
            string existingRider = dgv.SelectedRows[0].Cells["RiderName"].Value?.ToString() ?? "";

            if (currentStatus != "Bidding Open")
            {
                MessageBox.Show($"Bidding is closed for this parcel! Current Status: '{currentStatus}' (Rider: {existingRider}).", "Bidding Closed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRiderInput.Text))
            {
                MessageBox.Show("Please enter your Rider Name!", "Name Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtBid.Text.Trim(), out decimal bidAmount) || bidAmount <= 0)
            {
                MessageBox.Show("Please enter a valid bid amount!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LastRiderName = txtRiderInput.Text.Trim();
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ParcelID"].Value);

            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Parcels SET BidAmount=@b, RiderName=@r, Status='Bid Placed' WHERE ParcelID=@id AND Status='Bidding Open'", con);
                cmd.Parameters.AddWithValue("@b", bidAmount);
                cmd.Parameters.AddWithValue("@r", LastRiderName);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show($"Bid of {bidAmount} BDT placed by {LastRiderName}! Waiting for Company approval.", "Bid Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBid.Clear();
                LoadData();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a parcel row to update status!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentStatus = dgv.SelectedRows[0].Cells["Status"].Value?.ToString() ?? "";
            string assignedRider = dgv.SelectedRows[0].Cells["RiderName"].Value?.ToString() ?? "";

            if (currentStatus == "Bidding Open" || currentStatus == "Bid Placed")
            {
                MessageBox.Show("You cannot update delivery status until the Company accepts the bid and assigns a rider!", "Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentStatus == "Delivered")
            {
                MessageBox.Show("This parcel has already been marked as Delivered!", "Already Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbStatus.Text))
            {
                MessageBox.Show("Please select a delivery status!", "Status Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ParcelID"].Value);

            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Parcels SET Status=@st WHERE ParcelID=@id", con);
                cmd.Parameters.AddWithValue("@st", cmbStatus.Text);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show($"Parcel status updated to '{cmbStatus.Text}' by {assignedRider}!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0 && dgv.Columns.Contains("RiderName"))
            {
                string assignedRider = dgv.SelectedRows[0].Cells["RiderName"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(assignedRider) && assignedRider != "Not Assigned")
                {
                    txtRiderInput.Text = assignedRider;
                    LastRiderName = assignedRider;
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT ParcelID, TrackingID, RiderName, CompanyName, Address, ParcelWeight, PaymentMethod, CreatedAt, Status FROM Parcels ORDER BY ParcelID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatRiderGrid();
            }
        }

        private void FormatRiderGrid()
        {
            if (dgv.Columns.Count == 0) return;
            UITheme.FormatBookedColumn(dgv);

            if (dgv.Columns.Contains("ParcelID")) dgv.Columns["ParcelID"].Visible = false;
            if (dgv.Columns.Contains("RiderName")) dgv.Columns["RiderName"].Visible = false;
            if (dgv.Columns.Contains("TrackingID")) dgv.Columns["TrackingID"].Visible = false;

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            if (dgv.Columns.Contains("CompanyName"))
            {
                dgv.Columns["CompanyName"].HeaderText = "Courier";
                dgv.Columns["CompanyName"].FillWeight = 24;
            }
            if (dgv.Columns.Contains("Address"))
            {
                dgv.Columns["Address"].HeaderText = "Delivery Address";
                dgv.Columns["Address"].FillWeight = 20;
            }
            if (dgv.Columns.Contains("ParcelWeight"))
            {
                dgv.Columns["ParcelWeight"].HeaderText = "Weight";
                dgv.Columns["ParcelWeight"].FillWeight = 18;
            }
            if (dgv.Columns.Contains("PaymentMethod"))
            {
                dgv.Columns["PaymentMethod"].HeaderText = "Payment";
                dgv.Columns["PaymentMethod"].FillWeight = 18;
            }
            if (dgv.Columns.Contains("Status"))
            {
                dgv.Columns["Status"].HeaderText = "Status";
                dgv.Columns["Status"].FillWeight = 20;
            }
        }
    }
}
