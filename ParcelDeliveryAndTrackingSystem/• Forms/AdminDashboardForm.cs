using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ParcelDeliveryAndTrackingSystem.Database;
using ParcelDeliveryAndTrackingSystem.Models;

namespace ParcelDeliveryAndTrackingSystem.Forms
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            lblHeader.Text = UserSession.CurrentUser.GetDashboardTitle();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            dgvUsers.DataSource = DbHelper.GetData("SELECT UserId, FullName, Email, Phone, Role, Status FROM Users WHERE Role != 'Admin'");
            dgvAllParcels.DataSource = DbHelper.GetData("SELECT TrackingNumber, ReceiverName, ReceiverAddress, WeightKg, DeliveryCharge, PaymentMethod, CurrentStatus FROM Parcels ORDER BY ParcelId DESC");

            DataTable dtStats = DbHelper.GetData("SELECT COUNT(*) AS TotalCount, ISNULL(SUM(DeliveryCharge), 0) AS TotalRev FROM Parcels");
            lblStats.Text = $"Total Parcels: {dtStats.Rows[0]["TotalCount"]} | Total Revenue: {dtStats.Rows[0]["TotalRev"]} BDT";
        }

        private void UpdateUserStatus(string newStatus)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user row first.", "Select User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);
            DbHelper.ExecuteQuery("UPDATE Users SET Status = @Status WHERE UserId = @Id", new SqlParameter[] {
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@Id", userId)
            });
            MessageBox.Show("User status updated to " + newStatus, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDashboardData();
        }

        private void btnApprove_Click(object sender, EventArgs e) => UpdateUserStatus("Active");
        private void btnSuspend_Click(object sender, EventArgs e) => UpdateUserStatus("Suspended");

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.CurrentUser = null;
            this.Close();
        }
    }
}
