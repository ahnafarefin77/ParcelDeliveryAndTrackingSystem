using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ParcelDeliveryAndTrackingSystem.Database;
using ParcelDeliveryAndTrackingSystem.Models;

namespace ParcelDeliveryAndTrackingSystem.Forms
{
    public partial class CustomerDashboardForm : Form
    {
        public CustomerDashboardForm()
        {
            InitializeComponent();
            lblHeader.Text = UserSession.CurrentUser.GetDashboardTitle();

            dgvMyParcels.EnableHeadersVisualStyles = false;
            dgvMyParcels.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvMyParcels.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvMyParcels.RowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            LoadMyParcels();
        }

        private decimal CalculateCharge()
        {
            decimal weight = numWeight.Value;
            return 60 + (weight * 20);
        }

        private void numWeight_ValueChanged(object sender, EventArgs e)
        {
            lblCharge.Text = $"Delivery Charge: {CalculateCharge():0.00} BDT";
        }

        private void LoadMyParcels()
        {
            string query = @"SELECT 
                                TrackingNumber AS [Tracking No], 
                                ReceiverName AS [Receiver], 
                                ReceiverAddress AS [Address], 
                                WeightKg AS [Weight], 
                                DeliveryCharge AS [Charge], 
                                CurrentStatus AS [Status], 
                                CreatedAt AS [Date] 
                             FROM Parcels 
                             WHERE SenderId = @SenderId 
                             ORDER BY ParcelId DESC";
            SqlParameter[] p = { new SqlParameter("@SenderId", UserSession.CurrentUser.UserId) };
            dgvMyParcels.DataSource = DbHelper.GetData(query, p);
            dgvMyParcels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRecName.Text) || string.IsNullOrWhiteSpace(txtRecPhone.Text) || string.IsNullOrWhiteSpace(txtRecAddress.Text))
            {
                MessageBox.Show("Please fill in receiver details.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPayment.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment method.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPayment.Focus();
                return;
            }

            string trk = "TRK-" + new Random().Next(100, 999);
            decimal charge = CalculateCharge();

            string insertParcel = @"INSERT INTO Parcels (TrackingNumber, SenderId, ReceiverName, ReceiverPhone, ReceiverAddress, WeightKg, DeliveryCharge, PaymentMethod, CurrentStatus)
                                    VALUES (@Trk, @SenderId, @RecName, @RecPhone, @RecAddr, @Weight, @Charge, @Pay, 'Pending');
                                    SELECT SCOPE_IDENTITY();";

            SqlParameter[] p = {
                new SqlParameter("@Trk", trk),
                new SqlParameter("@SenderId", UserSession.CurrentUser.UserId),
                new SqlParameter("@RecName", txtRecName.Text.Trim()),
                new SqlParameter("@RecPhone", txtRecPhone.Text.Trim()),
                new SqlParameter("@RecAddr", txtRecAddress.Text.Trim()),
                new SqlParameter("@Weight", numWeight.Value),
                new SqlParameter("@Charge", charge),
                new SqlParameter("@Pay", cmbPayment.SelectedItem.ToString())
            };

            DataTable dt = DbHelper.GetData(insertParcel, p);
            int newParcelId = Convert.ToInt32(dt.Rows[0][0]);

            string insertLog = "INSERT INTO TrackingLogs (ParcelId, Status, Note) VALUES (@Pid, 'Pending', 'Parcel booked by customer and waiting for rider pickup.')";
            DbHelper.ExecuteQuery(insertLog, new SqlParameter[] { new SqlParameter("@Pid", newParcelId) });

            MessageBox.Show($"Parcel Booked Successfully!\nYour Tracking Number: {trk}", "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtRecName.Clear();
            txtRecPhone.Clear();
            txtRecAddress.Clear();
            cmbPayment.SelectedIndex = -1;
            LoadMyParcels();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.CurrentUser = null;
            this.Close();
        }

        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
