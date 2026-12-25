using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public partial class SignUpForm : Form
    {

        public SignUpForm()
        {
            InitializeComponent();
            UITheme.Apply(this);

            if (cmbRole.Items.Count > 0 && cmbRole.SelectedIndex == -1)
                cmbRole.SelectedIndex = 0;

            SetupCleanSignUpUI();

            CodeViewer.Attach(btnSignUp, "SignUpForm", "btnSignUp_Click");
            CodeViewer.Attach(btnBackToLogin, "SignUpForm", "btnBackToLogin_Click");
            CodeViewer.AttachInput(txtFullName, "Full Name", "SignUpForm", "btnSignUp_Click");
            CodeViewer.AttachInput(txtEmail, "Email", "SignUpForm", "btnSignUp_Click");
            CodeViewer.AttachInput(txtPassword, "Password", "SignUpForm", "btnSignUp_Click");
            CodeViewer.AttachInput(cmbRole, "Role", "SignUpForm", "btnSignUp_Click");
        }

        private void SetupCleanSignUpUI()
        {
            foreach (Control c in Controls) c.Visible = false;
            ClientSize = new Size(460, 560);

            var card = new RoundedPanel { BackColor = UITheme.White, Bounds = new Rectangle(20, 20, 420, 520) };
            Controls.Add(card);
            card.Controls.Add(new BrandPill { Bounds = new Rectangle(40, 24, 156, 38) });
            UITheme.Text(card, "Create your account", 18F, FontStyle.Bold, UITheme.Ink, 36, 76);

            int y = UITheme.Field(card, "Full name", txtFullName, 40, 124, 340);
            y = UITheme.Field(card, "Email", txtEmail, 40, y, 340);
            y = UITheme.Field(card, "Password", txtPassword, 40, y, 340);
            y = UITheme.Field(card, "Role", cmbRole, 40, y, 340);
            UITheme.PlaceButton(card, btnSignUp, "Create account", PillKind.Dark, 40, y + 8, 340);
            UITheme.PlaceButton(card, btnBackToLogin, "Back to login", PillKind.Light, 40, y + 58, 340);
            AcceptButton = btnSignUp;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(Form1.connStr))
            {
                con.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email=@e", con);
                checkCmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show("This email is already registered!", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SqlCommand cmd = new SqlCommand("INSERT INTO Users (FullName, Email, Password, Role) VALUES (@n, @e, @p, @r)", con);
                cmd.Parameters.AddWithValue("@n", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem?.ToString() ?? "Customer");
                cmd.ExecuteNonQuery();

                MessageBox.Show("Account created successfully! Please login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                new Form1().Show();
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }
    }
}
