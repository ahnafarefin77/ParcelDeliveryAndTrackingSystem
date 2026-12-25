using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public partial class CustomerDashboard : Form
    {

        private bool isGuest;
        private TextBox txtSender;
        private TextBox txtReceiver;
        private TextBox txtDestAddress;
        private ComboBox cmbCourier;
        private ComboBox cmbWeight;
        private ComboBox cmbPayment;
        private Label lblFloatingTracking;
        private DeliveryHeroCard hero;

        public CustomerDashboard(string name = "Guest")
        {
            InitializeComponent();
            isGuest = (name == "Guest");
            UITheme.Apply(this);
            BuildLayout(name);
            dgv.DataSourceChanged += (s, e) => LoadHero();
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0) LoadHero(Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ParcelID"].Value));
            };

            dgv.DataBindingComplete += (s, e) => FormatGridColumns();
            if (isGuest) LoadParcels("__NONE__");
            else LoadAllCustomerParcels();

            CodeViewer.AttachInput(dgv, "Parcel Table", "CustomerDashboard", "LoadAllCustomerParcels", "LoadParcels");
            CodeViewer.AttachInput(hero, "Delivery Progress", "CustomerDashboard", "LoadHero");
            CodeViewer.Attach(btnBack, "CustomerDashboard", "btnBack_Click");
            CodeViewer.Attach(btnSearch, "CustomerDashboard", "btnSearch_Click");
            CodeViewer.Attach(btnSendParcel, "CustomerDashboard", "btnSendParcel_Click");

            CodeViewer.AttachInput(txtSender, "Sender Name", "CustomerDashboard", "BuildSendParcelSection", "btnSendParcel_Click");
            CodeViewer.AttachInput(txtReceiver, "Receiver Name", "CustomerDashboard", "BuildSendParcelSection", "btnSendParcel_Click");
            CodeViewer.AttachInput(txtDestAddress, "Delivery Address", "CustomerDashboard", "BuildSendParcelSection", "btnSendParcel_Click");
            CodeViewer.AttachInput(cmbCourier, "Courier Service", "CustomerDashboard", "BuildSendParcelSection", "btnSendParcel_Click");
            CodeViewer.AttachInput(cmbWeight, "Parcel Weight", "CustomerDashboard", "BuildSendParcelSection", "btnSendParcel_Click");
            CodeViewer.AttachInput(cmbPayment, "Payment Method", "CustomerDashboard", "BuildSendParcelSection", "btnSendParcel_Click");
            CodeViewer.AttachInput(txtTrackID, "Tracking ID", "CustomerDashboard", "btnSearch_Click");
        }

        private void BuildLayout(string name)
        {
            Panel nav;
            Panel body = UITheme.BuildShell(this, "Customer", name, btnBack, dgv, out nav);
            if (isGuest) btnBack.Text = "Back";

            UITheme.GridCard(body, dgv, isGuest ? "Tracking result" : "Shipment history");
            UITheme.Gap(body, DockStyle.Left);
            var side = UITheme.Card(body, DockStyle.Left, 380);
            side.AutoScroll = true;
            UITheme.Gap(body, DockStyle.Top);
            hero = new DeliveryHeroCard { Dock = DockStyle.Top, Height = 190 };
            body.Controls.Add(hero);

            if (isGuest)
            {
                UITheme.Text(side, "Track a parcel", 13F, FontStyle.Bold, UITheme.Ink, 20, 14);
                int y = UITheme.Field(side, "3-digit tracking ID (e.g. 356)", txtTrackID, 20, 52, 340);
                UITheme.PlaceButton(side, btnSearch, "Track parcel", PillKind.Dark, 20, y, 340);
                AcceptButton = btnSearch;
            }
            else
            {
                BuildSendParcelSection(side);
                lblFloatingTracking = new PillLabel { Font = UITheme.F(9.5F, FontStyle.Bold), Visible = false };
                lblFloatingTracking.ForeColor = UITheme.Ink;
                lblFloatingTracking.Bounds = new Rectangle(858, 19, 188, 30);
                lblFloatingTracking.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                nav.Controls.Add(lblFloatingTracking);
            }
        }

        private void BuildSendParcelSection(Control side)
        {
            txtSender = new TextBox { Name = "txtSender" };
            txtReceiver = new TextBox { Name = "txtReceiver" };
            txtDestAddress = new TextBox { Name = "txtDestAddress" };
            cmbCourier = NewList("cmbCourier", "Pathao Courier", "Steadfast Courier", "RedX Delivery", "Sundarban Courier", "eCourier", "Paperfly");
            cmbWeight = NewList("cmbWeight", "Under 1 kg", "1 - 2 kg", "2 - 5 kg", "5 - 10 kg", "10+ kg");
            cmbPayment = NewList("cmbPayment", "bKash", "Nagad", "Rocket", "Cash on Delivery");

            UITheme.Text(side, "Book a parcel", 13F, FontStyle.Bold, UITheme.Ink, 20, 10);
            UITheme.Field(side, "Your name (sender)", txtSender, 20, 40, 164);
            UITheme.Field(side, "Receiver name", txtReceiver, 196, 40, 164);
            UITheme.Field(side, "Delivery address", txtDestAddress, 20, 106, 340);
            UITheme.Field(side, "Courier service", cmbCourier, 20, 172, 164);
            UITheme.Field(side, "Parcel weight", cmbWeight, 196, 172, 164);
            UITheme.Field(side, "Payment method", cmbPayment, 20, 238, 340);

            UITheme.PlaceButton(side, btnSendParcel, "Send parcel", PillKind.Dark, 20, 310, 340);
        }

        private static ComboBox NewList(string name, params object[] items)
        {
            var cmb = new ComboBox { Name = name, DropDownStyle = ComboBoxStyle.DropDownList };
            cmb.Items.AddRange(items);
            cmb.SelectedIndex = 0;
            return cmb;
        }

        private void LoadHero(int? parcelId = null)
        {
            string trk = txtTrackID.Text.Trim();
            if (parcelId == null && isGuest && trk.Length == 0)
            {
                hero.ShowEmpty("Track your delivery", "Enter a tracking ID to see its progress.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Form1.connStr))
                {
                    con.Open();
                    bool hasDate = new SqlCommand("SELECT COL_LENGTH('Parcels', 'CreatedAt')", con).ExecuteScalar() != DBNull.Value;
                    string q = "SELECT TOP 1 TrackingID, CompanyName, Address, Status, "
                        + (hasDate ? "CreatedAt" : "CAST(NULL AS DATETIME) AS CreatedAt")
                        + " FROM Parcels WHERE " + (parcelId != null ? "ParcelID = @id" : isGuest ? "TrackingID = @t" : "Status <> 'Delivered'")
                        + " ORDER BY ParcelID DESC";
                    SqlCommand cmd = new SqlCommand(q, con);
                    if (parcelId != null) cmd.Parameters.AddWithValue("@id", parcelId.Value);
                    else if (isGuest) cmd.Parameters.AddWithValue("@t", trk);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            hero.ShowParcel(r["TrackingID"].ToString(), r["CompanyName"] + " to " + r["Address"],
                                r["Status"].ToString(), r["CreatedAt"] as DateTime?);
                        else if (isGuest)
                            hero.ShowEmpty("No parcel found", "Check the tracking ID and try again.");
                        else
                            hero.ShowEmpty("No active delivery", "Book a parcel to see its progress here.");
                    }
                }
            }
            catch (SqlException ex)
            {
                hero.ShowEmpty("Delivery status unavailable", ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string trk = txtTrackID.Text.Trim();
            if (string.IsNullOrEmpty(trk))
            {
                MessageBox.Show("Please enter a valid 3-digit Tracking ID!", "Tracking ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadParcels(trk);
        }

        private void btnSendParcel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSender.Text) || string.IsNullOrWhiteSpace(txtReceiver.Text) || string.IsNullOrWhiteSpace(txtDestAddress.Text))
            {
                
MessageBox.Show("Please enter Your Name, Receiver Name, and Address!", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                con.Open();
                string trk = new Random().Next(100, 1000).ToString();
                string customerInfo = $"{txtReceiver.Text.Trim()} (From: {txtSender.Text.Trim()})";
                string payMethod = cmbPayment.SelectedItem.ToString();
                string weight = cmbWeight.SelectedItem.ToString();
                SqlCommand cmd = new SqlCommand("INSERT INTO Parcels (TrackingID, CompanyName, CustomerName, Address, Status, PaymentMethod, ParcelWeight) VALUES (@t, @comp, @c, @a, 'Bidding Open', @pm, @w)", con);
                cmd.Parameters.AddWithValue("@t", trk);
                cmd.Parameters.AddWithValue("@comp", cmbCourier.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@c", customerInfo);
                cmd.Parameters.AddWithValue("@a", txtDestAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@pm", payMethod);
                cmd.Parameters.AddWithValue("@w", weight);
                cmd.ExecuteNonQuery();
                if (lblFloatingTracking != null)
                {
                    lblFloatingTracking.Text = $"TRACKING ID: {trk}";
                    lblFloatingTracking.Visible = true;
                }
                txtSender.Clear();
                txtReceiver.Clear();
                txtDestAddress.Clear();
                LoadAllCustomerParcels();
            }
        }

        private void LoadParcels(string trackId)
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                string q = "SELECT ParcelID, CompanyName, Address, RiderName, BidAmount, CreatedAt, Status FROM Parcels WHERE TrackingID = @t";
                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@t", trackId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatGridColumns();
                if (trackId != "__NONE__" && dt.Rows.Count == 0)
                {
                    MessageBox.Show("No parcel found with this Tracking ID!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void LoadAllCustomerParcels()
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                string q = "SELECT ParcelID, CompanyName, Address, RiderName, BidAmount, CreatedAt, Status FROM Parcels ORDER BY ParcelID DESC";
                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatGridColumns();
            }
        }

        private void FormatGridColumns()
        {
            if (dgv.Columns.Count == 0) return;
            if (dgv.Columns.Contains("ParcelID")) dgv.Columns["ParcelID"].Visible = false;
            UITheme.FormatBookedColumn(dgv);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.2F);
            if (dgv.Columns.Contains("CompanyName"))
            {
                dgv.Columns["CompanyName"].HeaderText = "Courier Company";
                dgv.Columns["CompanyName"].FillWeight = 24;
            }
            if (dgv.Columns.Contains("Address"))
            {
                dgv.Columns["Address"].HeaderText = "Delivery Address";
                dgv.Columns["Address"].FillWeight = 22;
            }
            if (dgv.Columns.Contains("RiderName"))
            {
                dgv.Columns["RiderName"].HeaderText = "Rider Name";
                dgv.Columns["RiderName"].FillWeight = 20;
            }
            if (dgv.Columns.Contains("BidAmount"))
            {
                dgv.Columns["BidAmount"].HeaderText = "Fee (BDT)";
                dgv.Columns["BidAmount"].FillWeight = 14;
            }
            if (dgv.Columns.Contains("Status"))
            {
                dgv.Columns["Status"].HeaderText = "Delivery Status";
                dgv.Columns["Status"].FillWeight = 20;
            }
        }
    }
}
