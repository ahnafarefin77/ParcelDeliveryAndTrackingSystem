using System;
using System.Data;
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
        private Button[] roleButtons = new Button[4];

        public Form1()
        {
            InitializeComponent();
            UITheme.Apply(this);
            SetupCleanCompactLogin();

            Task.Run(() =>
            {
                try { AutoCreateDatabase(); } catch { }
            });


            CodeViewer.Attach(btnLogin, "Form1", "btnLogin_Click");
            CodeViewer.Attach(btnTrack, "Form1", "btnTrack_Click");
            CodeViewer.Attach(btnSignUp, "Form1", "btnSignUp_Click");
            foreach (Button tab in roleButtons) CodeViewer.Attach(tab, "Form1", "SetupCleanCompactLogin");
            CodeViewer.AttachInput(txtEmail, "Email", "Form1", "btnLogin_Click");
            CodeViewer.AttachInput(txtPass, "Password", "Form1", "btnLogin_Click");
        }

        private void SetupCleanCompactLogin()
        {
            foreach (Control c in Controls) c.Visible = false;
            ClientSize = new Size(900, 560);

            var hero = new RoundedPanel { BackColor = UITheme.Lime, Bounds = new Rectangle(20, 20, 420, 520) };
            var card = new RoundedPanel { BackColor = UITheme.White, Bounds = new Rectangle(460, 20, 420, 520) };
            Controls.Add(hero);
            Controls.Add(card);

            hero.Controls.Add(new BrandPill { Bounds = new Rectangle(20, 24, 156, 38) });
            UITheme.Text(hero, "At your door.\nOn time.", 30F, FontStyle.Bold, UITheme.Ink, 26, 110);
            UITheme.Text(hero, "Live tracking and rider bidding for every parcel.", 10.5F, FontStyle.Regular, UITheme.Ink, 32, 240);
            var art = new Panel { Bounds = new Rectangle(130, 320, 160, 160) };
            art.Paint += (s, e) => BrandPill.DrawBox(e.Graphics, 10, 10, 140, UITheme.Ink, UITheme.Lime);
            hero.Controls.Add(art);

            UITheme.Text(card, "Sign in", 20F, FontStyle.Bold, UITheme.Ink, 36, 28);

            string[] roles = { "Admin", "Company", "Rider", "Customer" };
            string[] emails = { "admin@gmail.com", "company@gmail.com", "rider@gmail.com", "customer@gmail.com" };
            for (int i = 0; i < roles.Length; i++)
            {
                int index = i;
                string targetEmail = emails[i];
                var tab = new Button { Text = roles[i], Tag = PillKind.Light, Bounds = new Rectangle(40 + i * 86, 84, 82, 34) };
                card.Controls.Add(tab);
                UITheme.StyleButton(tab, PillKind.Light);
                tab.Click += (s, e) =>
                {
                    txtEmail.Text = targetEmail;
                    txtPass.Text = "123";
                    HighlightActiveTab(index);
                };
                roleButtons[i] = tab;
            }

            int y = UITheme.Field(card, "Email", txtEmail, 40, 140, 340);
            y = UITheme.Field(card, "Password", txtPass, 40, y, 340);
            UITheme.PlaceButton(card, btnLogin, "Log in", PillKind.Dark, 40, y + 8, 340);
            UITheme.PlaceButton(card, btnTrack, "Track a parcel without signing in", PillKind.Lime, 40, y + 58, 340);
            UITheme.PlaceButton(card, btnSignUp, "Create an account", PillKind.Light, 40, y + 108, 340);
            AcceptButton = btnLogin;
        }

        private void HighlightActiveTab(int activeIndex)
        {
            for (int i = 0; i < roleButtons.Length; i++)
            {
                roleButtons[i].Tag = i == activeIndex ? PillKind.Dark : PillKind.Light;
                roleButtons[i].Invalidate();
            }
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
                    INSERT INTO Users (FullName, Email, Password, Role) VALUES ('System Admin', 'admin@gmail.com', '123', 'Admin');
                    INSERT INTO Users (FullName, Email, Password, Role) VALUES ('Merchant Portal', 'company@gmail.com', '123', 'Company');
                    INSERT INTO Users (FullName, Email, Password, Role) VALUES ('Rider Portal', 'rider@gmail.com', '123', 'Rider');
                    INSERT INTO Users (FullName, Email, Password, Role) VALUES ('Customer Portal', 'customer@gmail.com', '123', 'Customer');
                END
                IF OBJECT_ID('Parcels', 'U') IS NULL
                BEGIN
                    CREATE TABLE Parcels (ParcelID INT PRIMARY KEY IDENTITY(1,1), TrackingID NVARCHAR(50), CompanyName NVARCHAR(100), CustomerName NVARCHAR(100), Address NVARCHAR(200), Status NVARCHAR(50), BidAmount DECIMAL(10,2) DEFAULT 0, RiderName NVARCHAR(100) DEFAULT 'Not Assigned', PaymentMethod NVARCHAR(50) DEFAULT 'Cash on Delivery', ParcelWeight NVARCHAR(30) DEFAULT 'Under 1 kg', CreatedAt DATETIME DEFAULT GETDATE());
                END
                IF COL_LENGTH('Parcels', 'PaymentMethod') IS NULL
                BEGIN
                    ALTER TABLE Parcels ADD PaymentMethod NVARCHAR(50) NOT NULL DEFAULT 'Cash on Delivery' WITH VALUES;
                END
                IF COL_LENGTH('Parcels', 'ParcelWeight') IS NULL
                BEGIN
                    ALTER TABLE Parcels ADD ParcelWeight NVARCHAR(30) NOT NULL DEFAULT 'Under 1 kg' WITH VALUES;
                END
                IF COL_LENGTH('Parcels', 'CreatedAt') IS NULL
                BEGIN
                    ALTER TABLE Parcels ADD CreatedAt DATETIME NULL DEFAULT GETDATE();
                END
                IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'company@gmail.com')
                    INSERT INTO Users (FullName, Email, Password, Role) VALUES ('Merchant Portal', 'company@gmail.com', '123', 'Company');
                IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'customer@gmail.com')
                    INSERT INTO Users (FullName, Email, Password, Role) VALUES ('Customer Portal', 'customer@gmail.com', '123', 'Customer');";
                new SqlCommand(sql, con).ExecuteNonQuery();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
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

        private void btnTrack_Click(object sender, EventArgs e)
        {
            AutoCreateDatabase();
            this.Hide();
            new CustomerDashboard("Guest").Show();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            this.Hide();
            new SignUpForm().Show();
        }
    }
}
