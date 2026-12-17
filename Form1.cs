using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public partial class Form1 : Form
    {
        public static string connStr = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ParcelAutoDB;Integrated Security=True";
        private Button btnSignUp;
        private Button[] roleButtons = new Button[4];

        public Form1()
        {
            InitializeComponent();

            int origX = txtEmail.Left;
            int origY = txtEmail.Top;
            int origW = txtEmail.Width;

            AddSignUpButton();
            UITheme.Apply(this);
            SetupCleanCompactLogin(origX, origY, origW);

                        btnLogin.UseVisualStyleBackColor = false;
            btnLogin.BackColor = Color.FromArgb(22, 163, 74);
            btnLogin.ForeColor = Color.White;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(21, 128, 61);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(22, 163, 74);

                        Task.Run(() =>
            {
                try { AutoCreateDatabase(); } catch { }
            });

            btnLogin.Click += BtnLogin_Click;
            btnTrack.Click += BtnTrack_Click;
        }

        private void SetupCleanCompactLogin(int x, int y, int w)
        {
            foreach (Control c in this.Controls)
            {
                if (c is Panel p && p.Dock == DockStyle.Top)
                {
                    p.Visible = false;
                    break;
                }
            }

            int pullUp = y - 82;
            if (pullUp > 0)
            {
                foreach (Control c in this.Controls)
                {
                    if (c.Visible)
                        c.Top -= pullUp;
                }
                y -= pullUp;
            }

            Panel segContainer = new Panel
            {
                Name = "pnlSegContainer",
                Size = new Size(w, 34),
                Location = new Point(x, y - 62),
                BackColor = Color.FromArgb(15, 23, 42)
            };

            segContainer.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, segContainer.Width - 1, segContainer.Height - 1);
                GraphicsPath path = new GraphicsPath();
                int r = 10;
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseAllFigures();
                segContainer.Region = new Region(path);
                using (Pen pen = new Pen(Color.FromArgb(51, 65, 85), 1f))
                    e.Graphics.DrawPath(pen, path);
            };

            string[] roles = { "Admin", "Company", "Rider", "Customer" };
            string[] emails = { "admin@gmail.com", "company@gmail.com", "rider@gmail.com", "customer@gmail.com" };

            int pad = 3;
            int tabW = (segContainer.Width - (pad * 5)) / 4;

            for (int i = 0; i < roles.Length; i++)
            {
                int index = i;
                string targetEmail = emails[i];

                Button tab = new Button
                {
                    Text = roles[i],
                    Size = new Size(tabW, segContainer.Height - (pad * 2)),
                    Location = new Point(pad + i * (tabW + pad), pad),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(148, 163, 184),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand,
                    Padding = new Padding(0)
                };
                tab.FlatAppearance.BorderSize = 0;
                tab.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);

                tab.Click += (s, e) =>
                {
                    txtEmail.Text = targetEmail;
                    txtPass.Text = "123";
                    HighlightActiveTab(index);
                };

                roleButtons[i] = tab;
                segContainer.Controls.Add(tab);
            }

            this.Controls.Add(segContainer);
            segContainer.BringToFront();

                        this.ClientSize = new Size(this.ClientSize.Width, btnSignUp.Bottom + 28);
        }

        private void HighlightActiveTab(int activeIndex)
        {
            for (int i = 0; i < roleButtons.Length; i++)
            {
                if (i == activeIndex)
                {
                    roleButtons[i].BackColor = Color.FromArgb(14, 165, 233);
                    roleButtons[i].ForeColor = Color.White;
                }
                else
                {
                    roleButtons[i].BackColor = Color.Transparent;
                    roleButtons[i].ForeColor = Color.FromArgb(148, 163, 184);
                }
            }
        }

        private void AddSignUpButton()
        {
            btnSignUp = new Button();
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Text = "CREATE AN ACCOUNT / SIGN UP";
            btnSignUp.Size = new Size(btnTrack.Width, btnTrack.Height);
            btnSignUp.Location = new Point(btnTrack.Left, btnTrack.Bottom + 10);
            btnSignUp.Click += BtnSignUp_Click;

            this.Controls.Add(btnSignUp);
        }

        private void AutoCreateDatabase()
        {
            string masterConn = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True";
            using (SqlConnection con = new SqlConnection(masterConn))
            {
                con.Open();
                new SqlCommand("IF DB_ID('ParcelAutoDB') IS NULL CREATE DATABASE ParcelAutoDB", con).ExecuteNonQuery();
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string sql = @"
                IF OBJECT_ID('Users', 'U') IS NULL
                BEGIN
                    CREATE TABLE Users (UserID INT PRIMARY KEY IDENTITY(1,1), FullName NVARCHAR(100), Email NVARCHAR(100), Password NVARCHAR(100), Role NVARCHAR(20));
                    INSERT INTO Users VALUES ('System Admin', 'admin@gmail.com', '123', 'Admin');
                    INSERT INTO Users VALUES ('Merchant Portal', 'company@gmail.com', '123', 'Company');
                    INSERT INTO Users VALUES ('Rider Portal', 'rider@gmail.com', '123', 'Rider');
                    INSERT INTO Users VALUES ('Customer Portal', 'customer@gmail.com', '123', 'Customer');
                END
                IF OBJECT_ID('Parcels', 'U') IS NULL
                BEGIN
                    CREATE TABLE Parcels (ParcelID INT PRIMARY KEY IDENTITY(1,1), TrackingID NVARCHAR(50), CompanyName NVARCHAR(100), CustomerName NVARCHAR(100), Address NVARCHAR(200), Status NVARCHAR(50), BidAmount DECIMAL(10,2) DEFAULT 0, RiderName NVARCHAR(100) DEFAULT 'Not Assigned', PaymentMethod NVARCHAR(50) DEFAULT 'Cash on Delivery', ParcelWeight NVARCHAR(30) DEFAULT 'Under 1 kg');
                END
                IF COL_LENGTH('Parcels', 'PaymentMethod') IS NULL
                BEGIN
                    ALTER TABLE Parcels ADD PaymentMethod NVARCHAR(50) NOT NULL DEFAULT 'Cash on Delivery' WITH VALUES;
                END
                IF COL_LENGTH('Parcels', 'ParcelWeight') IS NULL
                BEGIN
                    ALTER TABLE Parcels ADD ParcelWeight NVARCHAR(30) NOT NULL DEFAULT 'Under 1 kg' WITH VALUES;
                END
                IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'company@gmail.com')
                    INSERT INTO Users VALUES ('Merchant Portal', 'company@gmail.com', '123', 'Company');
                IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'customer@gmail.com')
                    INSERT INTO Users VALUES ('Customer Portal', 'customer@gmail.com', '123', 'Customer');";
                new SqlCommand(sql, con).ExecuteNonQuery();
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            AutoCreateDatabase();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT FullName, Role FROM Users WHERE Email=@e AND Password=@p", con);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPass.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string role = dr["Role"].ToString();
                    string name = dr["FullName"].ToString();
                    this.Hide();

                    if (role == "Admin") new AdminDashboard().Show();
                    else if (role == "Company") new CompanyDashboard(name).Show();
                    else if (role == "Rider") new RiderDashboard(name).Show();
                    else if (role == "Customer") new CustomerDashboard(name).Show();
                }
                else
                {
                    MessageBox.Show("Invalid Email or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnTrack_Click(object sender, EventArgs e)
        {
            this.Hide();
            new CustomerDashboard("Guest").Show();
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            this.Hide();
            new SignUpForm().Show();
        }
    }
}