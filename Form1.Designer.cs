namespace ParcelDeliveryAndTrackingSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnSignUp;
        private System.Windows.Forms.Button btnTrack;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnTrack = new System.Windows.Forms.Button();
            this.btnSignUp = new System.Windows.Forms.Button();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();

            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(450, 80);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(55, 25);
            this.lblTitle.Size = new System.Drawing.Size(350, 35);
            this.lblTitle.Text = "PARCEL DELIVERY SYSTEM";

            this.lbl1.Location = new System.Drawing.Point(75, 110);
            this.lbl1.Text = "Email:";
            this.lbl1.ForeColor = System.Drawing.Color.Indigo;

            this.txtEmail.Location = new System.Drawing.Point(75, 135);
            this.txtEmail.Size = new System.Drawing.Size(280, 25);

            this.lbl2.Location = new System.Drawing.Point(75, 175);
            this.lbl2.Text = "Password:";
            this.lbl2.ForeColor = System.Drawing.Color.Indigo;

            this.txtPass.Location = new System.Drawing.Point(75, 200);
            this.txtPass.PasswordChar = '*';
            this.txtPass.Size = new System.Drawing.Size(280, 25);

            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(128, 0, 128);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Location = new System.Drawing.Point(75, 245);
            this.btnLogin.Size = new System.Drawing.Size(280, 38);
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnTrack.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnTrack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrack.ForeColor = System.Drawing.Color.White;
            this.btnTrack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTrack.Location = new System.Drawing.Point(75, 295);
            this.btnTrack.Size = new System.Drawing.Size(280, 35);
            this.btnTrack.Text = "CUSTOMER TRACK PARCEL";
            this.btnTrack.Click += new System.EventHandler(this.btnTrack_Click);

            this.btnSignUp.Location = new System.Drawing.Point(75, 340);
            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Size = new System.Drawing.Size(200, 35);
            this.btnSignUp.Text = "Create an account";
            this.btnSignUp.Click += new System.EventHandler(this.btnSignUp_Click);
            this.Controls.Add(this.btnSignUp);

            this.BackColor = System.Drawing.Color.FromArgb(248, 245, 255);
            this.ClientSize = new System.Drawing.Size(450, 400);
            this.Controls.Add(this.btnTrack);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.pnlTop);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
