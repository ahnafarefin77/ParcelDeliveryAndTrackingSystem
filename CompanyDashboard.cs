using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public partial class CompanyDashboard : Form
    {

        private ComboBox cmbCourierFilter;
        private Label lblSelectedRiderVal;
        private Label lblSelectedBidVal;

        public CompanyDashboard(string name)
        {
            InitializeComponent();
            UITheme.Apply(this);
            SetupCleanBidManagementUI(name);
            dgv.SelectionChanged += Dgv_SelectionChanged;
            dgv.DataBindingComplete += (s, e) => FormatCompanyGrid();
            LoadData();

            CodeViewer.AttachInput(dgv, "Parcel Table", "CompanyDashboard", "LoadData");
            CodeViewer.Attach(btnLogout, "CompanyDashboard", "btnLogout_Click");
            CodeViewer.Attach(btnAcceptBid, "CompanyDashboard", "btnAcceptBid_Click");
            CodeViewer.Attach(btnRejectBid, "CompanyDashboard", "btnRejectBid_Click");

            CodeViewer.AttachInput(cmbCourierFilter, "Courier Partners", "CompanyDashboard", "SetupCleanBidManagementUI", "LoadData");
        }

        private void SetupCleanBidManagementUI(string name)
        {
            var side = UITheme.BuildWorkspace(this, "Company", name, btnLogout, dgv, "Rider bids");

            cmbCourierFilter = new ComboBox { Name = "cmbCourierFilter", DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCourierFilter.Items.AddRange(new object[]
            {
                "All Couriers", "Pathao Courier", "Steadfast Courier", "RedX Delivery",
                "Sundarban Courier", "eCourier", "Paperfly"
            });
            cmbCourierFilter.SelectedIndex = 0;
            cmbCourierFilter.SelectedIndexChanged += (s, e) => LoadData();
            UITheme.Field(side, "Courier partner", cmbCourierFilter, 20, 18, 260);

            var preview = new RoundedPanel { BackColor = UITheme.Lime, Bounds = new Rectangle(20, 92, 260, 132) };
            side.Controls.Add(preview);
            UITheme.Text(preview, "Selected rider", 9F, FontStyle.Bold, UITheme.Ink, 16, 12);
            lblSelectedRiderVal = UITheme.Text(preview, "Not Assigned", 13F, FontStyle.Bold, UITheme.Ink, 14, 32);
            UITheme.Text(preview, "Bid amount", 9F, FontStyle.Bold, UITheme.Ink, 16, 68);
            lblSelectedBidVal = UITheme.Text(preview, "0.00 BDT", 18F, FontStyle.Bold, UITheme.Ink, 12, 88);

            UITheme.PlaceButton(side, btnAcceptBid, "Accept rider bid", PillKind.Dark, 20, 240, 260);
            UITheme.PlaceButton(side, btnRejectBid, "Reject rider bid", PillKind.Danger, 20, 290, 260);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void btnAcceptBid_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a parcel row first!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ParcelID"].Value);
            string rider = dgv.SelectedRows[0].Cells["RiderName"].Value?.ToString();
            string bid = dgv.SelectedRows[0].Cells["BidAmount"].Value?.ToString();

            if (string.IsNullOrEmpty(rider) || rider == "Not Assigned")
            {
                MessageBox.Show("No rider has placed a bid on this parcel yet!", "No Bid Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Parcels SET Status='Rider Assigned' WHERE ParcelID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show($"Bid of {bid} accepted! Assigned to Rider: {rider}", "Rider Assigned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void btnRejectBid_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a parcel row first!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ParcelID"].Value);
            string rider = dgv.SelectedRows[0].Cells["RiderName"].Value?.ToString();

            if (string.IsNullOrEmpty(rider) || rider == "Not Assigned")
            {
                MessageBox.Show("There is no active bid to reject on this parcel!", "No Bid Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Parcels SET Status='Bidding Open', BidAmount=0, RiderName='Not Assigned' WHERE ParcelID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show($"Bid from {rider} rejected! Parcel is open for bidding again.", "Bid Rejected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0 && dgv.Columns.Contains("RiderName") && dgv.Columns.Contains("BidAmount"))
            {
                string rider = dgv.SelectedRows[0].Cells["RiderName"].Value?.ToString();
                string bid = dgv.SelectedRows[0].Cells["BidAmount"].Value?.ToString();

                lblSelectedRiderVal.Text = string.IsNullOrWhiteSpace(rider) ? "Not Assigned" : rider;
                lblSelectedBidVal.Text = string.IsNullOrWhiteSpace(bid) ? "0.00 BDT" : $"{bid} BDT";
            }
            else
            {
                lblSelectedRiderVal.Text = "No Row Selected";
                lblSelectedBidVal.Text = "0.00 BDT";
            }
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                string selectedCourier = cmbCourierFilter?.SelectedItem?.ToString() ?? "All Couriers";
                SqlDataAdapter da;
                if (selectedCourier == "All Couriers")
                {
                    da = new SqlDataAdapter("SELECT ParcelID, TrackingID, RiderName, CompanyName, Address, PaymentMethod, BidAmount, CreatedAt, Status FROM Parcels ORDER BY ParcelID DESC", con);
                }
                else
                {
                    da = new SqlDataAdapter("SELECT ParcelID, TrackingID, RiderName, CompanyName, Address, PaymentMethod, BidAmount, CreatedAt, Status FROM Parcels WHERE CompanyName = @comp ORDER BY ParcelID DESC", con);
                    da.SelectCommand.Parameters.AddWithValue("@comp", selectedCourier);
                }
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatCompanyGrid();
            }
        }

        private void FormatCompanyGrid()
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
                dgv.Columns["CompanyName"].FillWeight = 25;
            }
            if (dgv.Columns.Contains("Address"))
            {
                dgv.Columns["Address"].HeaderText = "Delivery Address";
                dgv.Columns["Address"].FillWeight = 20;
            }
            if (dgv.Columns.Contains("PaymentMethod"))
            {
                dgv.Columns["PaymentMethod"].HeaderText = "Payment";
                dgv.Columns["PaymentMethod"].FillWeight = 18;
            }
            if (dgv.Columns.Contains("BidAmount"))
            {
                dgv.Columns["BidAmount"].HeaderText = "Bid";
                dgv.Columns["BidAmount"].FillWeight = 15;
            }
            if (dgv.Columns.Contains("Status"))
            {
                dgv.Columns["Status"].HeaderText = "Status";
                dgv.Columns["Status"].FillWeight = 22;
            }
        }

    }
}
