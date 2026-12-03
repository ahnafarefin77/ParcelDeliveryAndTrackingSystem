using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ParcelDeliveryAndTrackingSystem.Database;

namespace ParcelDeliveryAndTrackingSystem.Forms
{
    public partial class TrackParcelForm : Form
    {
        public TrackParcelForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string trk = txtTrackingNo.Text.Trim();
            if (string.IsNullOrEmpty(trk))
            {
                MessageBox.Show("Please enter a Tracking Number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string parcelQuery = "SELECT ParcelId, ReceiverName, ReceiverAddress, WeightKg, DeliveryCharge, CurrentStatus FROM Parcels WHERE TrackingNumber = @Trk";
            SqlParameter[] p = { new SqlParameter("@Trk", trk) };
            DataTable dtParcel = DbHelper.GetData(parcelQuery, p);

            if (dtParcel.Rows.Count == 0)
            {
                lblStatusSummary.Text = "No parcel found with Tracking Number: " + trk;
                dgvLogs.DataSource = null;
                MessageBox.Show("Invalid Tracking Number!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow row = dtParcel.Rows[0];
            int parcelId = Convert.ToInt32(row["ParcelId"]);
            lblStatusSummary.Text = $"Receiver: {row["ReceiverName"]} | Address: {row["ReceiverAddress"]} | Status: [{row["CurrentStatus"]}]";

            string logQuery = "SELECT Status, Note AS [Tracking Update], UpdatedAt AS [Date & Time] FROM TrackingLogs WHERE ParcelId = @ParcelId ORDER BY UpdatedAt DESC";
            SqlParameter[] pLog = { new SqlParameter("@ParcelId", parcelId) };
            dgvLogs.DataSource = DbHelper.GetData(logQuery, pLog);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
