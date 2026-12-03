using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ParcelDeliveryAndTrackingSystem.Database;
using ParcelDeliveryAndTrackingSystem.Models;

namespace ParcelDeliveryAndTrackingSystem.Forms
{
    public partial class RiderDashboardForm : Form
    {
        public RiderDashboardForm()
        {
            InitializeComponent();
            lblHeader.Text = UserSession.CurrentUser.GetDashboardTitle();
            LoadParcels();
        }

        private void LoadParcels()
        {
            string query = "SELECT ParcelId, TrackingNumber, ReceiverName, ReceiverPhone, ReceiverAddress, DeliveryCharge, PaymentMethod, CurrentStatus FROM Parcels ORDER BY ParcelId DESC";
            dgvParcels.DataSource = DbHelper.GetData(query);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvParcels.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a parcel row first.", "Select Parcel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int parcelId = Convert.ToInt32(dgvParcels.SelectedRows[0].Cells["ParcelId"].Value);
            string newStatus = cmbStatus.SelectedItem.ToString();
            string note = string.IsNullOrWhiteSpace(txtNote.Text) ? $"Parcel status updated to {newStatus} by rider." : txtNote.Text.Trim();

            string updateParcel = "UPDATE Parcels SET CurrentStatus = @Status, RiderId = @RiderId WHERE ParcelId = @Pid";
            SqlParameter[] p1 = {
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@RiderId", UserSession.CurrentUser.UserId),
                new SqlParameter("@Pid", parcelId)
            };
            DbHelper.ExecuteQuery(updateParcel, p1);

            string insertLog = "INSERT INTO TrackingLogs (ParcelId, Status, Note) VALUES (@Pid, @Status, @Note)";
            SqlParameter[] p2 = {
                new SqlParameter("@Pid", parcelId),
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@Note", note)
            };
            DbHelper.ExecuteQuery(insertLog, p2);

            MessageBox.Show("Parcel status updated to: " + newStatus, "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNote.Clear();
            LoadParcels();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.CurrentUser = null;
            this.Close();
        }
    }
}
