namespace smartmed_pharmacy.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.pnlFooter = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTagline1 = new System.Windows.Forms.Label();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlRightArea = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlLoginCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnForgotPassword = new Guna.UI2.WinForms.Guna2Button();
            this.lblCustomerRegistrationOnly = new System.Windows.Forms.Label();
            this.btnRegister = new Guna.UI2.WinForms.Guna2Button();
            this.btnLogin = new Guna.UI2.WinForms.Guna2Button();
            this.cmbLoginAs = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblLoginAs = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.pnlDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.lblUserLogin = new System.Windows.Forms.Label();
            this.pnlLeftBrand = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlBrandInner = new Guna.UI2.WinForms.Guna2Panel();
            this.picPharmacyLogo = new System.Windows.Forms.PictureBox();
            this.pnlBrandLine = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlPharmacy = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlSmartMed = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlFooter.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlRightArea.SuspendLayout();
            this.pnlLoginCard.SuspendLayout();
            this.pnlLeftBrand.SuspendLayout();
            this.pnlBrandInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPharmacyLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.lblTagline1);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.FillColor = System.Drawing.Color.White;
            this.pnlFooter.Location = new System.Drawing.Point(0, 584);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1051, 43);
            this.pnlFooter.TabIndex = 0;
            // 
            // lblTagline1
            // 
            this.lblTagline1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTagline1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTagline1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblTagline1.Location = new System.Drawing.Point(0, 0);
            this.lblTagline1.Name = "lblTagline1";
            this.lblTagline1.Size = new System.Drawing.Size(1051, 43);
            this.lblTagline1.TabIndex = 0;
            this.lblTagline1.Text = "Your trusted pharmacy";
            this.lblTagline1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.pnlRightArea);
            this.pnlContent.Controls.Add(this.pnlLeftBrand);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1051, 584);
            this.pnlContent.TabIndex = 1;
            // 
            // pnlRightArea
            // 
            this.pnlRightArea.Controls.Add(this.pnlLoginCard);
            this.pnlRightArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightArea.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlRightArea.Location = new System.Drawing.Point(377, 0);
            this.pnlRightArea.Name = "pnlRightArea";
            this.pnlRightArea.Size = new System.Drawing.Size(674, 584);
            this.pnlRightArea.TabIndex = 1;
            this.pnlRightArea.Resize += new System.EventHandler(this.pnlRightArea_Resize);
            // 
            // pnlLoginCard
            // 
            this.pnlLoginCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlLoginCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlLoginCard.BorderRadius = 14;
            this.pnlLoginCard.BorderThickness = 1;
            this.pnlLoginCard.Controls.Add(this.btnForgotPassword);
            this.pnlLoginCard.Controls.Add(this.lblCustomerRegistrationOnly);
            this.pnlLoginCard.Controls.Add(this.btnRegister);
            this.pnlLoginCard.Controls.Add(this.btnLogin);
            this.pnlLoginCard.Controls.Add(this.cmbLoginAs);
            this.pnlLoginCard.Controls.Add(this.lblLoginAs);
            this.pnlLoginCard.Controls.Add(this.txtPassword);
            this.pnlLoginCard.Controls.Add(this.lblPassword);
            this.pnlLoginCard.Controls.Add(this.txtUsername);
            this.pnlLoginCard.Controls.Add(this.lblUsername);
            this.pnlLoginCard.Controls.Add(this.pnlDivider);
            this.pnlLoginCard.Controls.Add(this.lblUserLogin);
            this.pnlLoginCard.FillColor = System.Drawing.Color.White;
            this.pnlLoginCard.Location = new System.Drawing.Point(109, 68);
            this.pnlLoginCard.Name = "pnlLoginCard";
            this.pnlLoginCard.ShadowDecoration.BorderRadius = 14;
            this.pnlLoginCard.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(80)))), ((int)(((byte)(50)))));
            this.pnlLoginCard.ShadowDecoration.Depth = 12;
            this.pnlLoginCard.ShadowDecoration.Enabled = true;
            this.pnlLoginCard.Size = new System.Drawing.Size(457, 448);
            this.pnlLoginCard.TabIndex = 0;
            // 
            // btnForgotPassword
            // 
            this.btnForgotPassword.Animated = true;
            this.btnForgotPassword.BackColor = System.Drawing.Color.Transparent;
            this.btnForgotPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnForgotPassword.FillColor = System.Drawing.Color.Transparent;
            this.btnForgotPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Underline);
            this.btnForgotPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnForgotPassword.Location = new System.Drawing.Point(114, 411);
            this.btnForgotPassword.Name = "btnForgotPassword";
            this.btnForgotPassword.Size = new System.Drawing.Size(229, 30);
            this.btnForgotPassword.TabIndex = 11;
            this.btnForgotPassword.Text = "Forgot Password?";
            this.btnForgotPassword.Click += new System.EventHandler(this.btnForgotPassword_Click);
            // 
            // lblCustomerRegistrationOnly
            // 
            this.lblCustomerRegistrationOnly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomerRegistrationOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(120)))), ((int)(((byte)(100)))));
            this.lblCustomerRegistrationOnly.Location = new System.Drawing.Point(34, 375);
            this.lblCustomerRegistrationOnly.Name = "lblCustomerRegistrationOnly";
            this.lblCustomerRegistrationOnly.Size = new System.Drawing.Size(389, 23);
            this.lblCustomerRegistrationOnly.TabIndex = 10;
            this.lblCustomerRegistrationOnly.Text = "Customer Registration Only";
            this.lblCustomerRegistrationOnly.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnRegister
            // 
            this.btnRegister.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnRegister.BorderRadius = 10;
            this.btnRegister.BorderThickness = 2;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FillColor = System.Drawing.Color.White;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnRegister.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.btnRegister.Location = new System.Drawing.Point(34, 322);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(389, 45);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "REGISTER";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BorderRadius = 10;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnLogin.Location = new System.Drawing.Point(34, 267);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(389, 47);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // cmbLoginAs
            // 
            this.cmbLoginAs.BackColor = System.Drawing.Color.Transparent;
            this.cmbLoginAs.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.cmbLoginAs.BorderRadius = 10;
            this.cmbLoginAs.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbLoginAs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoginAs.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.cmbLoginAs.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.cmbLoginAs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLoginAs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.cmbLoginAs.ItemHeight = 32;
            this.cmbLoginAs.Location = new System.Drawing.Point(34, 213);
            this.cmbLoginAs.Name = "cmbLoginAs";
            this.cmbLoginAs.Size = new System.Drawing.Size(388, 38);
            this.cmbLoginAs.TabIndex = 7;
            this.cmbLoginAs.SelectedIndexChanged += new System.EventHandler(this.cmbLoginAs_SelectedIndexChanged);
            // 
            // lblLoginAs
            // 
            this.lblLoginAs.AutoSize = true;
            this.lblLoginAs.BackColor = System.Drawing.Color.White;
            this.lblLoginAs.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoginAs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblLoginAs.Location = new System.Drawing.Point(34, 188);
            this.lblLoginAs.Name = "lblLoginAs";
            this.lblLoginAs.Size = new System.Drawing.Size(75, 23);
            this.lblLoginAs.TabIndex = 6;
            this.lblLoginAs.Text = "Login As";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtPassword.BorderRadius = 10;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.txtPassword.Location = new System.Drawing.Point(34, 139);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtPassword.PlaceholderText = "Enter Password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(389, 41);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.White;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblPassword.Location = new System.Drawing.Point(34, 113);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(82, 23);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtUsername.BorderRadius = 10;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.txtUsername.Location = new System.Drawing.Point(34, 64);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtUsername.PlaceholderText = "Enter Username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(389, 41);
            this.txtUsername.TabIndex = 3;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.BackColor = System.Drawing.Color.White;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblUsername.Location = new System.Drawing.Point(34, 38);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(87, 23);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            // 
            // pnlDivider
            // 
            this.pnlDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlDivider.Location = new System.Drawing.Point(34, 36);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(389, 2);
            this.pnlDivider.TabIndex = 1;
            // 
            // lblUserLogin
            // 
            this.lblUserLogin.BackColor = System.Drawing.Color.White;
            this.lblUserLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblUserLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblUserLogin.Location = new System.Drawing.Point(34, 2);
            this.lblUserLogin.Name = "lblUserLogin";
            this.lblUserLogin.Size = new System.Drawing.Size(389, 32);
            this.lblUserLogin.TabIndex = 0;
            this.lblUserLogin.Text = "User Login";
            this.lblUserLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLeftBrand
            // 
            this.pnlLeftBrand.Controls.Add(this.pnlBrandInner);
            this.pnlLeftBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftBrand.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlLeftBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftBrand.Name = "pnlLeftBrand";
            this.pnlLeftBrand.Size = new System.Drawing.Size(377, 584);
            this.pnlLeftBrand.TabIndex = 0;
            this.pnlLeftBrand.Resize += new System.EventHandler(this.pnlLeftBrand_Resize);
            // 
            // pnlBrandInner
            // 
            this.pnlBrandInner.Controls.Add(this.picPharmacyLogo);
            this.pnlBrandInner.Controls.Add(this.pnlBrandLine);
            this.pnlBrandInner.Controls.Add(this.htmlPharmacy);
            this.pnlBrandInner.Controls.Add(this.htmlSmartMed);
            this.pnlBrandInner.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlBrandInner.Location = new System.Drawing.Point(29, 107);
            this.pnlBrandInner.Name = "pnlBrandInner";
            this.pnlBrandInner.Size = new System.Drawing.Size(320, 320);
            this.pnlBrandInner.TabIndex = 0;
            // 
            // picPharmacyLogo
            // 
            this.picPharmacyLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.picPharmacyLogo.Image = ((System.Drawing.Image)(resources.GetObject("picPharmacyLogo.Image")));
            this.picPharmacyLogo.Location = new System.Drawing.Point(97, 155);
            this.picPharmacyLogo.Name = "picPharmacyLogo";
            this.picPharmacyLogo.Size = new System.Drawing.Size(126, 117);
            this.picPharmacyLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPharmacyLogo.TabIndex = 3;
            this.picPharmacyLogo.TabStop = false;
            // 
            // pnlBrandLine
            // 
            this.pnlBrandLine.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.pnlBrandLine.Location = new System.Drawing.Point(0, 126);
            this.pnlBrandLine.Name = "pnlBrandLine";
            this.pnlBrandLine.Size = new System.Drawing.Size(82, 3);
            this.pnlBrandLine.TabIndex = 2;
            // 
            // htmlPharmacy
            // 
            this.htmlPharmacy.BackColor = System.Drawing.Color.Transparent;
            this.htmlPharmacy.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.htmlPharmacy.ForeColor = System.Drawing.Color.White;
            this.htmlPharmacy.Location = new System.Drawing.Point(0, 60);
            this.htmlPharmacy.Name = "htmlPharmacy";
            this.htmlPharmacy.Size = new System.Drawing.Size(219, 56);
            this.htmlPharmacy.TabIndex = 1;
            this.htmlPharmacy.Text = "PHARMACY";
            // 
            // htmlSmartMed
            // 
            this.htmlSmartMed.BackColor = System.Drawing.Color.Transparent;
            this.htmlSmartMed.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.htmlSmartMed.ForeColor = System.Drawing.Color.White;
            this.htmlSmartMed.Location = new System.Drawing.Point(0, 9);
            this.htmlSmartMed.Name = "htmlSmartMed";
            this.htmlSmartMed.Size = new System.Drawing.Size(223, 56);
            this.htmlSmartMed.TabIndex = 0;
            this.htmlSmartMed.Text = "SMARTMED";
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1051, 627);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnlFooter.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlRightArea.ResumeLayout(false);
            this.pnlLoginCard.ResumeLayout(false);
            this.pnlLoginCard.PerformLayout();
            this.pnlLeftBrand.ResumeLayout(false);
            this.pnlBrandInner.ResumeLayout(false);
            this.pnlBrandInner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPharmacyLogo)).EndInit();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlFooter;
        private System.Windows.Forms.Label lblTagline1;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
        private Guna.UI2.WinForms.Guna2Panel pnlLeftBrand;
        private Guna.UI2.WinForms.Guna2Panel pnlBrandInner;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSmartMed;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlPharmacy;
        private Guna.UI2.WinForms.Guna2Panel pnlBrandLine;
        private System.Windows.Forms.PictureBox picPharmacyLogo;
        private Guna.UI2.WinForms.Guna2Panel pnlRightArea;
        private Guna.UI2.WinForms.Guna2Panel pnlLoginCard;
        private System.Windows.Forms.Label lblUserLogin;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private System.Windows.Forms.Label lblLoginAs;
        private Guna.UI2.WinForms.Guna2ComboBox cmbLoginAs;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private Guna.UI2.WinForms.Guna2Button btnRegister;
        private System.Windows.Forms.Label lblCustomerRegistrationOnly;
        private Guna.UI2.WinForms.Guna2Button btnForgotPassword;
    }
}
