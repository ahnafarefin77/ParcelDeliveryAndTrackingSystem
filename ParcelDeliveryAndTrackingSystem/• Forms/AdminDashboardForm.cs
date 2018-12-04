
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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

            btnApprove.Text = "Approve";

            button1.Text = "Delete User";
            button1.BackColor = Color.Crimson;
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;

            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvUsers.RowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvAllParcels.EnableHeadersVisualStyles = false;
            dgvAllParcels.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvAllParcels.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvAllParcels.RowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvAllParcels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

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

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user row first.", "Select User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);
            string userName = dgvUsers.SelectedRows[0].Cells["FullName"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete '{userName}' and all their parcels?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                DbHelper.ExecuteQuery("DELETE FROM TrackingLogs WHERE ParcelId IN (SELECT ParcelId FROM Parcels WHERE SenderId = @Id OR RiderId = @Id)", new SqlParameter[] {
                    new SqlParameter("@Id", userId)
                });

                DbHelper.ExecuteQuery("DELETE FROM Parcels WHERE SenderId = @Id OR RiderId = @Id", new SqlParameter[] {
                    new SqlParameter("@Id", userId)
                });

                DbHelper.ExecuteQuery("DELETE FROM Users WHERE UserId = @Id", new SqlParameter[] {
                    new SqlParameter("@Id", userId)
                });

                MessageBox.Show("User deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDashboardData();
            }
        }
    }
}
