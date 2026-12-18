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
        private Button btnRejectBid;
        private Label lblSelectedRiderVal;
        private Label lblSelectedBidVal;

        public CompanyDashboard(string name)
        {
            InitializeComponent();
            SetupCleanBidManagementUI();
            UITheme.Apply(this);

                        btnAcceptBid.BackColor = Color.FromArgb(22, 163, 74);
            btnAcceptBid.ForeColor = Color.White;
            btnAcceptBid.MouseEnter += (s, e) => btnAcceptBid.BackColor = Color.FromArgb(21, 128, 61);
            btnAcceptBid.MouseLeave += (s, e) => btnAcceptBid.BackColor = Color.FromArgb(22, 163, 74);

                        btnRejectBid.BackColor = Color.FromArgb(220, 38, 38);
            btnRejectBid.ForeColor = Color.White;
            btnRejectBid.MouseEnter += (s, e) => btnRejectBid.BackColor = Color.FromArgb(185, 28, 28);
            btnRejectBid.MouseLeave += (s, e) => btnRejectBid.BackColor = Color.FromArgb(220, 38, 38);

            lblTitle.Text = "MERCHANT & COURIER DASHBOARD";
            lblTitle.BackColor = Color.Transparent;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionChanged += Dgv_SelectionChanged;

            LoadData();

            btnLogout.Click += (s, e) => { this.Hide(); new Form1().Show(); };

            btnAcceptBid.Click += (s, e) =>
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
            };

            btnRejectBid.Click += (s, e) =>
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
            };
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

        private void SetupCleanBidManagementUI()
        {
            Control parent = btnAcceptBid.Parent;
            int startX = btnAcceptBid.Left;
            int width = btnAcceptBid.Width;

            txtCustomer.Visible = false;
            txtAddress.Visible = false;
            btnCreate.Visible = false;

            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl && lbl != lblTitle)
                {
                    lbl.Visible = false;
                }
            }

            Label lblCourier = new Label
            {
                Text = "COURIER PARTNERS:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(startX, 88),
                AutoSize = true
            };

            cmbCourierFilter = new ComboBox
            {
                Name = "cmbCourierFilter",
                Location = new Point(startX, 110),
                Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCourierFilter.Items.AddRange(new object[]
            {
                "All Couriers",
                "Pathao Courier",
                "Steadfast Courier",
                "RedX Delivery",
                "Sundarban Courier",
                "eCourier",
                "Paperfly"
            });
            cmbCourierFilter.SelectedIndex = 0;
            cmbCourierFilter.SelectedIndexChanged += (s, e) => LoadData();

            btnAcceptBid.Location = new Point(startX, 152);
            btnAcceptBid.Size = new Size(width, 36);
            btnAcceptBid.Text = "Accept Rider Bid";

            btnRejectBid = new Button
            {
                Name = "btnRejectBid",
                Text = "Reject Rider Bid",
                Location = new Point(startX, 196),
                Size = new Size(width, 36)
            };

            Panel pnlBidPreview = new Panel
            {
                Name = "pnlBidPreview",
                Location = new Point(startX, 246),
                Size = new Size(width, 132),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            pnlBidPreview.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, pnlBidPreview.Width - 1, pnlBidPreview.Height - 1);
                GraphicsPath path = new GraphicsPath();
                int r = 12;
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseAllFigures();
                pnlBidPreview.Region = new Region(path);
                using (Pen pen = new Pen(Color.FromArgb(14, 165, 233), 1.5f))
                    e.Graphics.DrawPath(pen, path);
            };

            Label lblRiderTitle = new Label
            {
                Text = "SELECTED RIDER:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(12, 10),
                AutoSize = true
            };

            lblSelectedRiderVal = new Label
            {
                Text = "Not Assigned",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 28),
                AutoSize = true
            };

            Label lblBidTitle = new Label
            {
                Text = "RIDER BID AMOUNT:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(12, 68),
                AutoSize = true
            };

            lblSelectedBidVal = new Label
            {
                Text = "0.00 BDT",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Location = new Point(10, 86),
                AutoSize = true
            };

            pnlBidPreview.Controls.AddRange(new Control[] { lblRiderTitle, lblSelectedRiderVal, lblBidTitle, lblSelectedBidVal });

            parent.Controls.Add(lblCourier);
            parent.Controls.Add(cmbCourierFilter);
            parent.Controls.Add(btnRejectBid);
            parent.Controls.Add(pnlBidPreview);
        }

        private void LoadData()
        {
            
using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                string selectedCourier = cmbCourierFilter?.SelectedItem?.ToString() ?? "All Couriers";
                SqlDataAdapter da;
                if (selectedCourier == "All Couriers")
                {
                    da = new SqlDataAdapter("SELECT ParcelID, RiderName, CompanyName, Address, PaymentMethod, BidAmount, Status FROM Parcels ORDER BY ParcelID DESC", con);
                }
                else
                {
                    da = new SqlDataAdapter("SELECT ParcelID, RiderName, CompanyName, Address, PaymentMethod, BidAmount, Status FROM Parcels WHERE CompanyName = @comp ORDER BY ParcelID DESC", con);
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
            if (dgv.Columns.Contains("ParcelID")) dgv.Columns["ParcelID"].Visible = false;
            if (dgv.Columns.Contains("RiderName")) dgv.Columns["RiderName"].Visible = false;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            if (dgv.Columns.Contains("CompanyName"))
            {
                dgv.Columns["CompanyName"].HeaderText = "Courier";
                dgv.Columns["CompanyName"].FillWeight = 25;
            }
            if (dgv.Columns.Contains("Address"))
            {
                dgv.Columns["Address"].HeaderText = "Address";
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