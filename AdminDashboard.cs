using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public partial class AdminDashboard : Form
    {

        public AdminDashboard()
        {
            InitializeComponent();
            UITheme.Apply(this);
            BuildLayout();
            dgv.DataBindingComplete += (s, e) => FormatAdminGrid();
            LoadData();

            CodeViewer.AttachInput(dgv, "Parcel Table", "AdminDashboard", "LoadData");
            CodeViewer.Attach(btnLogout, "AdminDashboard", "btnLogout_Click");
            CodeViewer.Attach(btnRefresh, "AdminDashboard", "btnRefresh_Click");
            CodeViewer.Attach(btnDelete, "AdminDashboard", "btnDelete_Click");
        }

        private void BuildLayout()
        {
            var side = UITheme.BuildWorkspace(this, "Admin", "System", btnLogout, dgv, "Parcel control");
            UITheme.Text(side, "Actions", 13F, FontStyle.Bold, UITheme.Ink, 20, 18);
            UITheme.PlaceButton(side, btnRefresh, "Refresh list", PillKind.Dark, 20, 58, 260);
            UITheme.PlaceButton(side, btnDelete, "Delete selected parcel", PillKind.Danger, 20, 108, 260);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a parcel row to delete!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ParcelID"].Value);
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this parcel?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(Form1.connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Parcels WHERE ParcelID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    LoadData();
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT ParcelID, TrackingID, CompanyName, CustomerName, Address, RiderName, BidAmount, CreatedAt, Status FROM Parcels ORDER BY ParcelID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatAdminGrid();
            }
        }

        private void FormatAdminGrid()
        {
            if (dgv.Columns.Count == 0) return;
            UITheme.FormatBookedColumn(dgv);

            if (dgv.Columns.Contains("ParcelID")) dgv.Columns["ParcelID"].Visible = false;

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            if (dgv.Columns.Contains("TrackingID"))
            {
                dgv.Columns["TrackingID"].HeaderText = "ID";
                dgv.Columns["TrackingID"].FillWeight = 10;
            }
            if (dgv.Columns.Contains("CompanyName"))
            {
                dgv.Columns["CompanyName"].HeaderText = "Courier";
                dgv.Columns["CompanyName"].FillWeight = 22;
            }
            if (dgv.Columns.Contains("CustomerName"))
            {
                dgv.Columns["CustomerName"].HeaderText = "Receiver (Sender)";
                dgv.Columns["CustomerName"].FillWeight = 26;
            }
            if (dgv.Columns.Contains("Address"))
            {
                dgv.Columns["Address"].HeaderText = "Delivery Address";
                dgv.Columns["Address"].FillWeight = 20;
            }
            if (dgv.Columns.Contains("RiderName"))
            {
                dgv.Columns["RiderName"].HeaderText = "Rider";
                dgv.Columns["RiderName"].FillWeight = 16;
            }
            if (dgv.Columns.Contains("BidAmount"))
            {
                dgv.Columns["BidAmount"].HeaderText = "Fee";
                dgv.Columns["BidAmount"].FillWeight = 11;
            }
            if (dgv.Columns.Contains("Status"))
            {
                dgv.Columns["Status"].HeaderText = "Status";
                dgv.Columns["Status"].FillWeight = 15;
            }
        }

    }
}
