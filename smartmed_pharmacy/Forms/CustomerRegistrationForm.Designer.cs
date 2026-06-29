namespace smartmed_pharmacy.Forms
{
    partial class CustomerRegistrationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerRegistrationForm));
            this.pnlFooter = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTagline2 = new System.Windows.Forms.Label();
            this.lblTagline1 = new System.Windows.Forms.Label();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlRightArea = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlRegisterCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnBackToLogin = new Guna.UI2.WinForms.Guna2Button();
            this.btnRegister = new Guna.UI2.WinForms.Guna2Button();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.pnlDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCreateAccount = new System.Windows.Forms.Label();
            this.pnlLeftBrand = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlBrandInner = new Guna.UI2.WinForms.Guna2Panel();
            this.picPharmacyLogo = new System.Windows.Forms.PictureBox();
            this.pnlBrandLine = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlPharmacy = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlSmartMed = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlFooter.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlRightArea.SuspendLayout();
            this.pnlRegisterCard.SuspendLayout();
            this.pnlLeftBrand.SuspendLayout();
            this.pnlBrandInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPharmacyLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.lblTagline2);
            this.pnlFooter.Controls.Add(this.lblTagline1);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.FillColor = System.Drawing.Color.White;
            this.pnlFooter.Location = new System.Drawing.Point(0, 684);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1051, 56);
            this.pnlFooter.TabIndex = 0;
            // 
            // lblTagline2
            // 
            this.lblTagline2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTagline2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTagline2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(120)))), ((int)(((byte)(100)))));
            this.lblTagline2.Location = new System.Drawing.Point(0, 28);
            this.lblTagline2.Name = "lblTagline2";
            this.lblTagline2.Size = new System.Drawing.Size(1051, 28);
            this.lblTagline2.TabIndex = 1;
            this.lblTagline2.Text = "Manage your medicines easily";
            this.lblTagline2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTagline1
            // 
            this.lblTagline1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTagline1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTagline1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblTagline1.Location = new System.Drawing.Point(0, 0);
            this.lblTagline1.Name = "lblTagline1";
            this.lblTagline1.Size = new System.Drawing.Size(1051, 28);
            this.lblTagline1.TabIndex = 0;
            this.lblTagline1.Text = "Join SmartMed Pharmacy";
            this.lblTagline1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.pnlRightArea);
            this.pnlContent.Controls.Add(this.pnlLeftBrand);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1051, 684);
            this.pnlContent.TabIndex = 1;
            // 
            // pnlRightArea
            // 
            this.pnlRightArea.Controls.Add(this.pnlRegisterCard);
            this.pnlRightArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightArea.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlRightArea.Location = new System.Drawing.Point(377, 0);
            this.pnlRightArea.Name = "pnlRightArea";
            this.pnlRightArea.Size = new System.Drawing.Size(674, 684);
            this.pnlRightArea.TabIndex = 1;
            this.pnlRightArea.Resize += new System.EventHandler(this.pnlRightArea_Resize);
            // 
            // pnlRegisterCard
            // 
            this.pnlRegisterCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlRegisterCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlRegisterCard.BorderRadius = 14;
            this.pnlRegisterCard.BorderThickness = 1;
            this.pnlRegisterCard.Controls.Add(this.btnBackToLogin);
            this.pnlRegisterCard.Controls.Add(this.btnRegister);
            this.pnlRegisterCard.Controls.Add(this.txtConfirmPassword);
            this.pnlRegisterCard.Controls.Add(this.lblConfirmPassword);
            this.pnlRegisterCard.Controls.Add(this.txtPassword);
            this.pnlRegisterCard.Controls.Add(this.lblPassword);
            this.pnlRegisterCard.Controls.Add(this.txtPhone);
            this.pnlRegisterCard.Controls.Add(this.lblPhone);
            this.pnlRegisterCard.Controls.Add(this.txtEmail);
            this.pnlRegisterCard.Controls.Add(this.lblEmail);
            this.pnlRegisterCard.Controls.Add(this.txtUsername);
            this.pnlRegisterCard.Controls.Add(this.lblUsername);
            this.pnlRegisterCard.Controls.Add(this.txtFullName);
            this.pnlRegisterCard.Controls.Add(this.lblFullName);
            this.pnlRegisterCard.Controls.Add(this.pnlDivider);
            this.pnlRegisterCard.Controls.Add(this.lblCreateAccount);
            this.pnlRegisterCard.FillColor = System.Drawing.Color.White;
            this.pnlRegisterCard.Location = new System.Drawing.Point(109, 20);
            this.pnlRegisterCard.Name = "pnlRegisterCard";
            this.pnlRegisterCard.ShadowDecoration.BorderRadius = 14;
            this.pnlRegisterCard.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(80)))), ((int)(((byte)(50)))));
            this.pnlRegisterCard.ShadowDecoration.Depth = 12;
            this.pnlRegisterCard.ShadowDecoration.Enabled = true;
            this.pnlRegisterCard.Size = new System.Drawing.Size(457, 640);
            this.pnlRegisterCard.TabIndex = 0;
            // 
            // btnBackToLogin
            // 
            this.btnBackToLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnBackToLogin.BorderRadius = 10;
            this.btnBackToLogin.BorderThickness = 2;
            this.btnBackToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToLogin.FillColor = System.Drawing.Color.White;
            this.btnBackToLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnBackToLogin.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.btnBackToLogin.Location = new System.Drawing.Point(34, 578);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(389, 45);
            this.btnBackToLogin.TabIndex = 15;
            this.btnBackToLogin.Text = "BACK TO LOGIN";
            this.btnBackToLogin.Click += new System.EventHandler(this.btnBackToLogin_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BorderRadius = 10;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnRegister.Location = new System.Drawing.Point(34, 523);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(389, 47);
            this.btnRegister.TabIndex = 14;
            this.btnRegister.Text = "REGISTER";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtConfirmPassword.BorderRadius = 10;
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtConfirmPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.txtConfirmPassword.Location = new System.Drawing.Point(34, 467);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtConfirmPassword.PlaceholderText = "Confirm Password";
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.Size = new System.Drawing.Size(389, 41);
            this.txtConfirmPassword.TabIndex = 13;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.White;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(34, 441);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(149, 23);
            this.lblConfirmPassword.TabIndex = 12;
            this.lblConfirmPassword.Text = "Confirm Password";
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
            this.txtPassword.Location = new System.Drawing.Point(34, 392);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtPassword.PlaceholderText = "Enter Password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(389, 41);
            this.txtPassword.TabIndex = 11;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.White;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblPassword.Location = new System.Drawing.Point(34, 366);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(82, 23);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Password";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtPhone.BorderRadius = 10;
            this.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhone.DefaultText = "";
            this.txtPhone.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtPhone.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.txtPhone.Location = new System.Drawing.Point(34, 317);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtPhone.PlaceholderText = "Enter Phone";
            this.txtPhone.SelectedText = "";
            this.txtPhone.Size = new System.Drawing.Size(389, 41);
            this.txtPhone.TabIndex = 9;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.White;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblPhone.Location = new System.Drawing.Point(34, 291);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(127, 23);
            this.lblPhone.TabIndex = 8;
            this.lblPhone.Text = "Phone Number";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtEmail.BorderRadius = 10;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.txtEmail.Location = new System.Drawing.Point(34, 242);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtEmail.PlaceholderText = "Enter Email";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(389, 41);
            this.txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.White;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblEmail.Location = new System.Drawing.Point(34, 216);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 23);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email";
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
            this.txtUsername.Location = new System.Drawing.Point(34, 167);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtUsername.PlaceholderText = "Enter Username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(389, 41);
            this.txtUsername.TabIndex = 5;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.BackColor = System.Drawing.Color.White;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblUsername.Location = new System.Drawing.Point(34, 141);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(87, 23);
            this.lblUsername.TabIndex = 4;
            this.lblUsername.Text = "Username";
            // 
            // txtFullName
            // 
            this.txtFullName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtFullName.BorderRadius = 10;
            this.txtFullName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFullName.DefaultText = "";
            this.txtFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.txtFullName.Location = new System.Drawing.Point(34, 92);
            this.txtFullName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(145)))));
            this.txtFullName.PlaceholderText = "Enter Full Name";
            this.txtFullName.SelectedText = "";
            this.txtFullName.Size = new System.Drawing.Size(389, 41);
            this.txtFullName.TabIndex = 3;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.BackColor = System.Drawing.Color.White;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblFullName.Location = new System.Drawing.Point(34, 66);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(88, 23);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Full Name";
            // 
            // pnlDivider
            // 
            this.pnlDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlDivider.Location = new System.Drawing.Point(34, 36);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(389, 2);
            this.pnlDivider.TabIndex = 1;
            // 
            // lblCreateAccount
            // 
            this.lblCreateAccount.BackColor = System.Drawing.Color.White;
            this.lblCreateAccount.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblCreateAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblCreateAccount.Location = new System.Drawing.Point(34, 2);
            this.lblCreateAccount.Name = "lblCreateAccount";
            this.lblCreateAccount.Size = new System.Drawing.Size(389, 32);
            this.lblCreateAccount.TabIndex = 0;
            this.lblCreateAccount.Text = "Create Account";
            this.lblCreateAccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLeftBrand
            // 
            this.pnlLeftBrand.Controls.Add(this.pnlBrandInner);
            this.pnlLeftBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftBrand.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlLeftBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftBrand.Name = "pnlLeftBrand";
            this.pnlLeftBrand.Size = new System.Drawing.Size(377, 684);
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
            this.pnlBrandInner.Location = new System.Drawing.Point(25, 103);
            this.pnlBrandInner.Name = "pnlBrandInner";
            this.pnlBrandInner.Size = new System.Drawing.Size(320, 320);
            this.pnlBrandInner.TabIndex = 0;
            // 
            // picPharmacyLogo
            // 
            this.picPharmacyLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.picPharmacyLogo.Location = new System.Drawing.Point(97, 133);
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
            // CustomerRegistrationForm
            // 
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1051, 740);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerRegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Customer Registration";
            this.Load += new System.EventHandler(this.CustomerRegistrationForm_Load);
            this.pnlFooter.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlRightArea.ResumeLayout(false);
            this.pnlRegisterCard.ResumeLayout(false);
            this.pnlRegisterCard.PerformLayout();
            this.pnlLeftBrand.ResumeLayout(false);
            this.pnlBrandInner.ResumeLayout(false);
            this.pnlBrandInner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPharmacyLogo)).EndInit();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlFooter;
        private System.Windows.Forms.Label lblTagline1;
        private System.Windows.Forms.Label lblTagline2;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
        private Guna.UI2.WinForms.Guna2Panel pnlLeftBrand;
        private Guna.UI2.WinForms.Guna2Panel pnlBrandInner;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSmartMed;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlPharmacy;
        private Guna.UI2.WinForms.Guna2Panel pnlBrandLine;
        private System.Windows.Forms.PictureBox picPharmacyLogo;
        private Guna.UI2.WinForms.Guna2Panel pnlRightArea;
        private Guna.UI2.WinForms.Guna2Panel pnlRegisterCard;
        private System.Windows.Forms.Label lblCreateAccount;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider;
        private System.Windows.Forms.Label lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private Guna.UI2.WinForms.Guna2Button btnRegister;
        private Guna.UI2.WinForms.Guna2Button btnBackToLogin;
    }
}
