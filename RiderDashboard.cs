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
            AddRiderNameInput();
            UITheme.Apply(this);

                        StyleCustomButton(btnBid, Color.FromArgb(220, 38, 38), Color.FromArgb(185, 28, 28));

                        StyleCustomButton(btnUpdate, Color.FromArgb(22, 163, 74), Color.FromArgb(21, 128, 61));

            lblTitle.Text = "RIDER BIDDING & DELIVERY PANEL";
            lblTitle.BackColor = Color.Transparent;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionChanged += Dgv_SelectionChanged;

            if (!string.IsNullOrEmpty(LastRiderName))
            {
                txtRiderInput.Text = LastRiderName;
            }

            LoadData();

            btnLogout.Click += (s, e) => { this.Hide(); new Form1().Show(); };

            btnBid.Click += (s, e) =>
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
            };

            btnUpdate.Click += (s, e) =>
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
            };
        }

        private void StyleCustomButton(Button btn, Color normalColor, Color hoverColor)
        {
            btn.BackColor = normalColor;
            btn.ForeColor = Color.White;
            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = normalColor;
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

        private void AddRiderNameInput()
        {
            Control parent = txtBid.Parent;
            Label lblRName = new Label
            {
                Text = "Rider Name:",
                Location = new Point(txtBid.Left, txtBid.Bottom + 12),
                AutoSize = true
            };
            txtRiderInput = new TextBox
            {
                Name = "txtRiderInput",
                Location = new Point(txtBid.Left, lblRName.Bottom + 5),
                Width = txtBid.Width
            };

            parent.Controls.Add(lblRName);
            parent.Controls.Add(txtRiderInput);

            foreach (Control c in parent.Controls)
            {
                if (c != lblRName && c != txtRiderInput && c.Top > txtBid.Bottom)
                {
                    c.Top += 58;
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT ParcelID, RiderName, CompanyName, Address, ParcelWeight, PaymentMethod, Status FROM Parcels ORDER BY ParcelID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatRiderGrid();
            }
        }

        private void FormatRiderGrid()
        {
            if (dgv.Columns.Count == 0) return;

            if (dgv.Columns.Contains("ParcelID")) dgv.Columns["ParcelID"].Visible = false;
            if (dgv.Columns.Contains("RiderName")) dgv.Columns["RiderName"].Visible = false;

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            if (dgv.Columns.Contains("CompanyName"))
            {
                dgv.Columns["CompanyName"].HeaderText = "Courier";
                dgv.Columns["CompanyName"].FillWeight = 24;
            }
            if (dgv.Columns.Contains("Address"))
            {
                dgv.Columns["Address"].HeaderText = "Address";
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
