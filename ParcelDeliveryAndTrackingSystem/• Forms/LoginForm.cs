using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ParcelDeliveryAndTrackingSystem.Database;
using ParcelDeliveryAndTrackingSystem.Models;

namespace ParcelDeliveryAndTrackingSystem.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Email and Password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";
            SqlParameter[] parameters = {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };

            DataTable dt = DbHelper.GetData(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                string status = row["Status"].ToString();
                string role = row["Role"].ToString();

                if (status != "Active")
                {
                    MessageBox.Show("Your account is currently " + status + ". Please wait for Admin approval.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                User user;
                if (role == "Admin") user = new AdminUser();
                else if (role == "Rider") user = new RiderUser();
                else user = new CustomerUser();

                user.UserId = Convert.ToInt32(row["UserId"]);
                user.FullName = row["FullName"].ToString();
                user.Email = row["Email"].ToString();
                user.Role = role;

                UserSession.CurrentUser = user;
                this.Hide();

                if (role == "Admin")
                    new AdminDashboardForm().ShowDialog();
                else if (role == "Rider")
                    new RiderDashboardForm().ShowDialog();
                else
                    new CustomerDashboardForm().ShowDialog();

                txtPassword.Clear();
                this.Show();
            }
            else
            {
                MessageBox.Show("Invalid Email or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            new SignUpForm().ShowDialog();
        }

        private void btnTrack_Click(object sender, EventArgs e)
        {
            new TrackParcelForm().ShowDialog();
        }
    }
}
