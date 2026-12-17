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

                        foreach (Control c in this.Controls)
            {
                if (c is Panel p && p.Dock == DockStyle.Top)
                {
                    foreach (Control child in p.Controls)
                    {
                        if (child is Label lbl)
                        {
                            lbl.BackColor = Color.Transparent;
                        }
                    }
                }
            }

                        btnRefresh.BackColor = Color.FromArgb(22, 163, 74);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.MouseEnter += (s, e) => btnRefresh.BackColor = Color.FromArgb(21, 128, 61);
            btnRefresh.MouseLeave += (s, e) => btnRefresh.BackColor = Color.FromArgb(22, 163, 74);

                        btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.ForeColor = Color.White;
            btnDelete.MouseEnter += (s, e) => btnDelete.BackColor = Color.FromArgb(185, 28, 28);
            btnDelete.MouseLeave += (s, e) => btnDelete.BackColor = Color.FromArgb(220, 38, 38);

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ScrollBars = ScrollBars.Vertical;
            LoadData();

            btnLogout.Click += (s, e) => { this.Hide(); new Form1().Show(); };
            btnRefresh.Click += (s, e) => LoadData();

            btnDelete.Click += (s, e) =>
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
            };
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT ParcelID, TrackingID, CompanyName, CustomerName, RiderName, BidAmount, Status FROM Parcels ORDER BY ParcelID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                FormatAdminGrid();
            }
        }

        private void FormatAdminGrid()
        {
            if (dgv.Columns.Count == 0) return;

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

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
