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
        private Button btnSendParcel;
        private Label lblFloatingTracking;

        public CustomerDashboard(string name = "Guest")
        {
            InitializeComponent();
            isGuest = (name == "Guest");

            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            if (!isGuest)
            {
                BuildSendParcelSection();
            }

            UITheme.Apply(this);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        btnSearch.BackColor = Color.FromArgb(22, 163, 74);
            btnSearch.ForeColor = Color.White;
            btnSearch.MouseEnter += (s, e) => btnSearch.BackColor = Color.FromArgb(21, 128, 61);
            btnSearch.MouseLeave += (s, e) => btnSearch.BackColor = Color.FromArgb(22, 163, 74);

                        if (btnSendParcel != null)
            {
                btnSendParcel.BackColor = Color.FromArgb(22, 163, 74);
                btnSendParcel.ForeColor = Color.White;
                btnSendParcel.MouseEnter += (s, e) => btnSendParcel.BackColor = Color.FromArgb(21, 128, 61);
                btnSendParcel.MouseLeave += (s, e) => btnSendParcel.BackColor = Color.FromArgb(22, 163, 74);
            }

            foreach (Control c in this.Controls)
            {
                if (c is Panel p && p.Dock == DockStyle.Top)
                {
                    foreach (Control child in p.Controls)
                    {
                        if (child is Label lbl)
                        {
                            lbl.BackColor = Color.Transparent;
                            if (!isGuest) lbl.Text = "CUSTOMER PARCEL BOOKING PORTAL";
                        }
                    }

                    if (!isGuest)
                    {
                        AddTopTrackingBadge(p);
                    }
                }
            }

            if (isGuest)
            {
                foreach (Control c in this.Controls)
                {
                    if (c is Label lbl && lbl.Text.Contains("PAT-123"))
                    {
                        lbl.Text = "Enter your 3-digit Tracking ID above (e.g. 356)";
                    }
                }
                LoadParcels("__NONE__");
            }
            else
            {
                SetupCompactCustomerLayout();
                LoadAllCustomerParcels();
            }

            btnBack.Click += (s, e) => { this.Hide(); new Form1().Show(); };
            btnSearch.Click += (s, e) =>
            {
                string trk = txtTrackID.Text.Trim();
                if (string.IsNullOrEmpty(trk))
                {
                    MessageBox.Show("Please enter a valid 3-digit Tracking ID!", "Tracking ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LoadParcels(trk);
            };
        }

        private void AddTopTrackingBadge(Panel topPanel)
        {
            lblFloatingTracking = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(2, 132, 199),
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(195, 32),
                Location = new Point(btnBack.Left - 210, (topPanel.Height - 32) / 2),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            lblFloatingTracking.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, lblFloatingTracking.Width, lblFloatingTracking.Height);
                GraphicsPath path = new GraphicsPath();
                int r = 10;
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseAllFigures();
                lblFloatingTracking.Region = new Region(path);
            };

            topPanel.Controls.Add(lblFloatingTracking);
            lblFloatingTracking.BringToFront();
        }

        private void SetupCompactCustomerLayout()
        {
            foreach (Control c in this.Controls)
            {
                if (c == txtTrackID || c.Name == "wrap_txtTrackID" || c == btnSearch || c.Name == "pnlKPIContainer")
                {
                    c.Visible = false;
                }
                else if (c is Label lbl && (lbl.Text.Contains("PAT-123") || lbl.Text.Contains("Tracking")))
                {
                    lbl.Visible = false;
                }
            }

            int headerBottom = 65;
            foreach (Control c in this.Controls)
            {
                if (c is Panel p && p.Dock == DockStyle.Top)
                {
                    headerBottom = p.Bottom;
                    break;
                }
            }

            dgv.Top = headerBottom + 14;
            dgv.Height = 145;

            foreach (Control c in this.Controls)
            {
                if (c.Name == "pnlSendBooking")
                {
                    c.Top = dgv.Bottom + 14;
                    this.ClientSize = new Size(this.ClientSize.Width, c.Bottom + 18);
                    break;
                }
            }
        }

        private void BuildSendParcelSection()
        {
            Panel pnlSend = new Panel();
            pnlSend.Name = "pnlSendBooking";
            pnlSend.Location = new Point(dgv.Left, dgv.Bottom + 14);
            pnlSend.Size = new Size(dgv.Width, 132);

            int topRowW = (pnlSend.Width - 52) / 3;

            Label lblSend = new Label { Text = "Your Name (Sender):", Location = new Point(14, 12), AutoSize = true };
            txtSender = new TextBox { Name = "txtSender", Location = new Point(14, 32), Width = topRowW };

            Label lblRec = new Label { Text = "Receiver Name:", Location = new Point(26 + topRowW, 12), AutoSize = true };
            txtReceiver = new TextBox { Name = "txtReceiver", Location = new Point(26 + topRowW, 32), Width = topRowW };

            Label lblAddr = new Label { Text = "Delivery Address:", Location = new Point(38 + (topRowW * 2), 12), AutoSize = true };
            txtDestAddress = new TextBox { Name = "txtDestAddress", Location = new Point(38 + (topRowW * 2), 32), Width = topRowW };

            Label lblComp = new Label { Text = "Courier Service:", Location = new Point(14, 70), AutoSize = true };
            cmbCourier = new ComboBox
            {
                Name = "cmbCourier",
                Location = new Point(14, 90),
                Width = 148,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCourier.Items.AddRange(new object[]
            {
                "Pathao Courier",
                "Steadfast Courier",
                "RedX Delivery",
                "Sundarban Courier",
                "eCourier",
                "Paperfly"
            });
            cmbCourier.SelectedIndex = 0;

            Label lblWeight = new Label { Text = "Parcel Weight:", Location = new Point(172, 70), AutoSize = true };
            cmbWeight = new ComboBox
            {
                Name = "cmbWeight",
                Location = new Point(172, 90),
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbWeight.Items.AddRange(new object[]
            {
                "Under 1 kg",
                "1 - 2 kg",
                "2 - 5 kg",
                "5 - 10 kg",
                "10+ kg"
            });
            cmbWeight.SelectedIndex = 0;

            Label lblPay = new Label { Text = "Payment Method:", Location = new Point(302, 70), AutoSize = true };
            cmbPayment = new ComboBox
            {
                Name = "cmbPayment",
                Location = new Point(302, 90),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPayment.Items.AddRange(new object[]
            {
                "bKash",
                "Nagad",
                "Rocket",
                "Cash on Delivery"
            });
            cmbPayment.SelectedIndex = 0;

            btnSendParcel = new Button
            {
                Name = "btnSendParcel",
                Text = "SEND PARCEL",
                Location = new Point(454, 86),
                Size = new Size(pnlSend.Width - 468, 32)
            };
            btnSendParcel.Click += BtnSendParcel_Click;

            pnlSend.Controls.AddRange(new Control[]
            {
                lblSend, txtSender, lblRec, txtReceiver, lblAddr, txtDestAddress,
                lblComp, cmbCourier, lblWeight, cmbWeight, lblPay, cmbPayment, btnSendParcel
            });
            this.Controls.Add(pnlSend);
        }

        private void BtnSendParcel_Click(object sender, EventArgs e)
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
                string q = "SELECT CompanyName, Address, RiderName, BidAmount, Status FROM Parcels WHERE TrackingID = @t";
                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@t", trackId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatGridColumns();
                if (trackId != "NONE" && dt.Rows.Count == 0)
                {
                    MessageBox.Show("No parcel found with this Tracking ID!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void LoadAllCustomerParcels()
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                string q = "SELECT CompanyName, Address, RiderName, BidAmount, Status FROM Parcels ORDER BY ParcelID DESC";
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