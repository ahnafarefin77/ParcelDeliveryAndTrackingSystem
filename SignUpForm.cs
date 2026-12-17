using System;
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

            this.Shown += (s, e) =>
            {
                SetupCleanSignUpUI();
                btnSignUp.Focus();
            };
            SetupCleanSignUpUI();
        }

        private void SetupCleanSignUpUI()
        {
            if (panelHeader != null)
            {
                foreach (Control child in panelHeader.Controls)
                {
                    if (child is Label lbl)
                    {
                        lbl.Parent = this;
                        lbl.BackColor = Color.Transparent;
                        lbl.ForeColor = Color.White;
                        lbl.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
                        lbl.AutoSize = false;
                        lbl.Size = new Size(this.ClientSize.Width, 36);
                        lbl.Location = new Point(0, 34);
                        lbl.TextAlign = ContentAlignment.MiddleCenter;
                        lbl.BringToFront();
                        break;
                    }
                }
                panelHeader.Visible = false;
            }

                        cmbRole.DrawMode = DrawMode.OwnerDrawFixed;
            cmbRole.ItemHeight = 26;
            cmbRole.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                Color bg = ((e.State & DrawItemState.Selected) == DrawItemState.Selected && cmbRole.DroppedDown)
                    ? Color.FromArgb(46, 62, 92)
                    : Color.FromArgb(23, 32, 51);
                using (SolidBrush bgBrush = new SolidBrush(bg))
                using (SolidBrush txtBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillRectangle(bgBrush, e.Bounds);
                    e.Graphics.DrawString(cmbRole.Items[e.Index].ToString(), e.Font, txtBrush, e.Bounds.X + 8, e.Bounds.Y + 4);
                }
            };

            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.BackColor = Color.FromArgb(22, 163, 74);
            btnSignUp.ForeColor = Color.White;
            btnSignUp.MouseEnter += (s, e) => btnSignUp.BackColor = Color.FromArgb(21, 128, 61);
            btnSignUp.MouseLeave += (s, e) => btnSignUp.BackColor = Color.FromArgb(22, 163, 74);
            btnSignUp.Invalidate();

            btnBackToLogin.UseVisualStyleBackColor = false;
            btnBackToLogin.BackColor = Color.FromArgb(220, 38, 38);
            btnBackToLogin.ForeColor = Color.White;
            btnBackToLogin.MouseEnter += (s, e) => btnBackToLogin.BackColor = Color.FromArgb(185, 28, 28);
            btnBackToLogin.MouseLeave += (s, e) => btnBackToLogin.BackColor = Color.FromArgb(220, 38, 38);
            btnBackToLogin.Invalidate();

                        Control oldCard = null;
            foreach (Control c in this.Controls)
            {
                if (c.Name == "pnlAuthCard")
                {
                    oldCard = c;
                    break;
                }
            }
            if (oldCard != null)
            {
                oldCard.Location = new Point(40, 18);
                oldCard.Size = new Size(this.ClientSize.Width - 80, (btnBackToLogin.Bottom + 24) - 18);
                oldCard.SendToBack();
                oldCard.Invalidate();
                this.ClientSize = new Size(this.ClientSize.Width, oldCard.Bottom + 18);
            }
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