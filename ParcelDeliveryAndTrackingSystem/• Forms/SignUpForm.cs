using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ParcelDeliveryAndTrackingSystem.Database;

namespace ParcelDeliveryAndTrackingSystem.Forms
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string role = cmbRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = (role == "Rider") ? "Pending" : "Active";

            try
            {
                string query = "INSERT INTO Users (FullName, Email, Password, Phone, Address, Role, Status) VALUES (@Name, @Email, @Password, @Phone, @Address, @Role, @Status)";
                SqlParameter[] parameters = {
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Password", password),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Address", address),
                    new SqlParameter("@Role", role),
                    new SqlParameter("@Status", status)
                };

                DbHelper.ExecuteQuery(query, parameters);

                if (role == "Rider")
                    MessageBox.Show("Rider registration submitted! Wait for Admin approval.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Account created successfully! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    MessageBox.Show("This email is already registered!", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
