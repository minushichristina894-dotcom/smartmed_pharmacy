namespace smartmed_pharmacy.Forms
{
    partial class SuperAdminSettingsForm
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
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlHeaderSuperAdmin = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlHeaderTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlSideNav = new Guna.UI2.WinForms.Guna2Panel();
            this.btnNavLogout = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavSettings = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavReports = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavAdmins = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSideDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlSideSub = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlSideBrand = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.picSideLogo = new System.Windows.Forms.PictureBox();
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlSystemCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnBackupData = new Guna.UI2.WinForms.Guna2Button();
            this.lblBackupTitle = new System.Windows.Forms.Label();
            this.htmlToggleStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.toggleLowStock = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.htmlPharmacyName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPharmacyNameTitle = new System.Windows.Forms.Label();
            this.lblSystemTitle = new System.Windows.Forms.Label();
            this.pnlDivider2 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlPasswordCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnChangePassword = new Guna.UI2.WinForms.Guna2Button();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.pnlDivider1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlProfileCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnUpdateProfile = new Guna.UI2.WinForms.Guna2Button();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlSystemCard.SuspendLayout();
            this.pnlPasswordCard.SuspendLayout();
            this.pnlProfileCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.htmlHeaderSuperAdmin);
            this.pnlHeader.Controls.Add(this.htmlHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 42);
            this.pnlHeader.TabIndex = 0;
            // 
            // htmlHeaderSuperAdmin
            // 
            this.htmlHeaderSuperAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.htmlHeaderSuperAdmin.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderSuperAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderSuperAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(55)))));
            this.htmlHeaderSuperAdmin.Location = new System.Drawing.Point(860, 11);
            this.htmlHeaderSuperAdmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlHeaderSuperAdmin.Name = "htmlHeaderSuperAdmin";
            this.htmlHeaderSuperAdmin.Size = new System.Drawing.Size(141, 27);
            this.htmlHeaderSuperAdmin.TabIndex = 1;
            this.htmlHeaderSuperAdmin.Text = "👑 Super Admin";
            // 
            // htmlHeaderTitle
            // 
            this.htmlHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.htmlHeaderTitle.Location = new System.Drawing.Point(20, 9);
            this.htmlHeaderTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlHeaderTitle.Name = "htmlHeaderTitle";
            this.htmlHeaderTitle.Size = new System.Drawing.Size(249, 32);
            this.htmlHeaderTitle.TabIndex = 0;
            this.htmlHeaderTitle.Text = "SMARTMED PHARMACY";
            // 
            // pnlSideNav
            // 
            this.pnlSideNav.Controls.Add(this.btnNavLogout);
            this.pnlSideNav.Controls.Add(this.btnNavSettings);
            this.pnlSideNav.Controls.Add(this.btnNavReports);
            this.pnlSideNav.Controls.Add(this.btnNavAdmins);
            this.pnlSideNav.Controls.Add(this.btnNavDashboard);
            this.pnlSideNav.Controls.Add(this.pnlSideDivider);
            this.pnlSideNav.Controls.Add(this.htmlSideSub);
            this.pnlSideNav.Controls.Add(this.htmlSideBrand);
            this.pnlSideNav.Controls.Add(this.picSideLogo);
            this.pnlSideNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideNav.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.pnlSideNav.Location = new System.Drawing.Point(0, 42);
            this.pnlSideNav.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSideNav.Name = "pnlSideNav";
            this.pnlSideNav.Size = new System.Drawing.Size(220, 633);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavLogout.ForeColor = System.Drawing.Color.White;
            this.btnNavLogout.Location = new System.Drawing.Point(12, 590);
            this.btnNavLogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNavLogout.Name = "btnNavLogout";
            this.btnNavLogout.Size = new System.Drawing.Size(196, 34);
            this.btnNavLogout.TabIndex = 10;
            this.btnNavLogout.Text = "   🚪 Logout";
            this.btnNavLogout.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavLogout.Click += new System.EventHandler(this.btnNavLogout_Click);
            // 
            // btnNavSettings
            // 
            this.btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSettings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavSettings.ForeColor = System.Drawing.Color.White;
            this.btnNavSettings.Location = new System.Drawing.Point(12, 248);
            this.btnNavSettings.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Size = new System.Drawing.Size(196, 34);
            this.btnNavSettings.TabIndex = 9;
            this.btnNavSettings.Text = "   ⚙ Settings";
            this.btnNavSettings.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavSettings.Click += new System.EventHandler(this.btnNavSettings_Click);
            // 
            // btnNavReports
            // 
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(12, 210);
            this.btnNavReports.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Size = new System.Drawing.Size(196, 34);
            this.btnNavReports.TabIndex = 8;
            this.btnNavReports.Text = "   📊 Reports";
            this.btnNavReports.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);
            // 
            // btnNavAdmins
            // 
            this.btnNavAdmins.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAdmins.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnNavAdmins.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavAdmins.ForeColor = System.Drawing.Color.White;
            this.btnNavAdmins.Location = new System.Drawing.Point(12, 171);
            this.btnNavAdmins.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNavAdmins.Name = "btnNavAdmins";
            this.btnNavAdmins.Size = new System.Drawing.Size(196, 34);
            this.btnNavAdmins.TabIndex = 7;
            this.btnNavAdmins.Text = "   👨‍💼 Admins";
            this.btnNavAdmins.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavAdmins.Click += new System.EventHandler(this.btnNavAdmins_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 133);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(196, 34);
            this.btnNavDashboard.TabIndex = 6;
            this.btnNavDashboard.Text = "   🏠 Dashboard";
            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSideDivider
            // 
            this.pnlSideDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(55)))));
            this.pnlSideDivider.Location = new System.Drawing.Point(16, 46);
            this.pnlSideDivider.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSideDivider.Name = "pnlSideDivider";
            this.pnlSideDivider.Size = new System.Drawing.Size(188, 2);
            this.pnlSideDivider.TabIndex = 3;
            // 
            // htmlSideSub
            // 
            this.htmlSideSub.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.htmlSideSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(210)))), ((int)(((byte)(228)))));
            this.htmlSideSub.Location = new System.Drawing.Point(16, 29);
            this.htmlSideSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlSideSub.Name = "htmlSideSub";
            this.htmlSideSub.Size = new System.Drawing.Size(77, 21);
            this.htmlSideSub.TabIndex = 2;
            this.htmlSideSub.Text = "PHARMACY";
            // 
            // htmlSideBrand
            // 
            this.htmlSideBrand.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.htmlSideBrand.ForeColor = System.Drawing.Color.White;
            this.htmlSideBrand.Location = new System.Drawing.Point(12, 4);
            this.htmlSideBrand.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlSideBrand.Name = "htmlSideBrand";
            this.htmlSideBrand.Size = new System.Drawing.Size(115, 23);
            this.htmlSideBrand.TabIndex = 1;
            this.htmlSideBrand.Text = "💊 SMARTMED";
            // 
            // picSideLogo
            // 
            this.picSideLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.picSideLogo.Location = new System.Drawing.Point(16, 13);
            this.picSideLogo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picSideLogo.Name = "picSideLogo";
            this.picSideLogo.Size = new System.Drawing.Size(48, 38);
            this.picSideLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSideLogo.TabIndex = 0;
            this.picSideLogo.TabStop = false;
            this.picSideLogo.Visible = false;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.pnlSystemCard);
            this.pnlMain.Controls.Add(this.pnlDivider2);
            this.pnlMain.Controls.Add(this.pnlPasswordCard);
            this.pnlMain.Controls.Add(this.pnlDivider1);
            this.pnlMain.Controls.Add(this.pnlProfileCard);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 42);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 633);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlSystemCard
            // 
            this.pnlSystemCard.Controls.Add(this.btnBackupData);
            this.pnlSystemCard.Controls.Add(this.lblBackupTitle);
            this.pnlSystemCard.Controls.Add(this.htmlToggleStatus);
            this.pnlSystemCard.Controls.Add(this.toggleLowStock);
            this.pnlSystemCard.Controls.Add(this.lblLowStock);
            this.pnlSystemCard.Controls.Add(this.htmlPharmacyName);
            this.pnlSystemCard.Controls.Add(this.lblPharmacyNameTitle);
            this.pnlSystemCard.Controls.Add(this.lblSystemTitle);
            this.pnlSystemCard.FillColor = System.Drawing.Color.White;
            this.pnlSystemCard.Location = new System.Drawing.Point(24, 432);
            this.pnlSystemCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSystemCard.Name = "pnlSystemCard";
            this.pnlSystemCard.Size = new System.Drawing.Size(832, 150);
            this.pnlSystemCard.TabIndex = 5;
            // 
            // btnBackupData
            // 
            this.btnBackupData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackupData.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(55)))));
            this.btnBackupData.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackupData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnBackupData.Location = new System.Drawing.Point(620, 102);
            this.btnBackupData.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBackupData.Name = "btnBackupData";
            this.btnBackupData.Size = new System.Drawing.Size(188, 34);
            this.btnBackupData.TabIndex = 7;
            this.btnBackupData.Text = "BACKUP DATA";
            this.btnBackupData.Click += new System.EventHandler(this.btnBackupData_Click);
            // 
            // lblBackupTitle
            // 
            this.lblBackupTitle.AutoSize = true;
            this.lblBackupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBackupTitle.Location = new System.Drawing.Point(16, 112);
            this.lblBackupTitle.Name = "lblBackupTitle";
            this.lblBackupTitle.Size = new System.Drawing.Size(134, 21);
            this.lblBackupTitle.TabIndex = 6;
            this.lblBackupTitle.Text = "Database Backup";
            // 
            // htmlToggleStatus
            // 
            this.htmlToggleStatus.BackColor = System.Drawing.Color.Transparent;
            this.htmlToggleStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.htmlToggleStatus.Location = new System.Drawing.Point(268, 86);
            this.htmlToggleStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlToggleStatus.Name = "htmlToggleStatus";
            this.htmlToggleStatus.Size = new System.Drawing.Size(29, 25);
            this.htmlToggleStatus.TabIndex = 5;
            this.htmlToggleStatus.Text = "ON";
            // 
            // toggleLowStock
            // 
            this.toggleLowStock.Checked = true;
            this.toggleLowStock.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.toggleLowStock.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.toggleLowStock.Location = new System.Drawing.Point(220, 86);
            this.toggleLowStock.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.toggleLowStock.Name = "toggleLowStock";
            this.toggleLowStock.Size = new System.Drawing.Size(42, 18);
            this.toggleLowStock.TabIndex = 4;
            this.toggleLowStock.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(210)))), ((int)(((byte)(228)))));
            this.toggleLowStock.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(210)))), ((int)(((byte)(228)))));
            this.toggleLowStock.CheckedChanged += new System.EventHandler(this.toggleLowStock_CheckedChanged);
            // 
            // lblLowStock
            // 
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLowStock.Location = new System.Drawing.Point(16, 86);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(165, 21);
            this.lblLowStock.TabIndex = 3;
            this.lblLowStock.Text = "Low Stock Notification";
            // 
            // htmlPharmacyName
            // 
            this.htmlPharmacyName.BackColor = System.Drawing.Color.Transparent;
            this.htmlPharmacyName.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlPharmacyName.Location = new System.Drawing.Point(16, 58);
            this.htmlPharmacyName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlPharmacyName.Name = "htmlPharmacyName";
            this.htmlPharmacyName.Size = new System.Drawing.Size(174, 27);
            this.htmlPharmacyName.TabIndex = 2;
            this.htmlPharmacyName.Text = "SmartMed Pharmacy";
            // 
            // lblPharmacyNameTitle
            // 
            this.lblPharmacyNameTitle.AutoSize = true;
            this.lblPharmacyNameTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPharmacyNameTitle.Location = new System.Drawing.Point(16, 38);
            this.lblPharmacyNameTitle.Name = "lblPharmacyNameTitle";
            this.lblPharmacyNameTitle.Size = new System.Drawing.Size(125, 21);
            this.lblPharmacyNameTitle.TabIndex = 1;
            this.lblPharmacyNameTitle.Text = "Pharmacy Name";
            // 
            // lblSystemTitle
            // 
            this.lblSystemTitle.AutoSize = true;
            this.lblSystemTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSystemTitle.Location = new System.Drawing.Point(16, 13);
            this.lblSystemTitle.Name = "lblSystemTitle";
            this.lblSystemTitle.Size = new System.Drawing.Size(170, 25);
            this.lblSystemTitle.TabIndex = 0;
            this.lblSystemTitle.Text = "SYSTEM SETTINGS";
            // 
            // pnlDivider2
            // 
            this.pnlDivider2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(175)))), ((int)(((byte)(205)))));
            this.pnlDivider2.Location = new System.Drawing.Point(24, 422);
            this.pnlDivider2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlDivider2.Name = "pnlDivider2";
            this.pnlDivider2.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider2.TabIndex = 4;
            // 
            // pnlPasswordCard
            // 
            this.pnlPasswordCard.Controls.Add(this.btnChangePassword);
            this.pnlPasswordCard.Controls.Add(this.txtConfirmPassword);
            this.pnlPasswordCard.Controls.Add(this.lblConfirmPassword);
            this.pnlPasswordCard.Controls.Add(this.txtNewPassword);
            this.pnlPasswordCard.Controls.Add(this.lblNewPassword);
            this.pnlPasswordCard.Controls.Add(this.txtCurrentPassword);
            this.pnlPasswordCard.Controls.Add(this.lblCurrentPassword);
            this.pnlPasswordCard.Controls.Add(this.lblPasswordTitle);
            this.pnlPasswordCard.FillColor = System.Drawing.Color.White;
            this.pnlPasswordCard.Location = new System.Drawing.Point(24, 198);
            this.pnlPasswordCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlPasswordCard.Name = "pnlPasswordCard";
            this.pnlPasswordCard.Size = new System.Drawing.Size(832, 214);
            this.pnlPasswordCard.TabIndex = 3;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(620, 166);
            this.btnChangePassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(188, 34);
            this.btnChangePassword.TabIndex = 7;
            this.btnChangePassword.Text = "CHANGE PASSWORD";
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(16, 166);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.PlaceholderText = "";
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.Size = new System.Drawing.Size(792, 29);
            this.txtConfirmPassword.TabIndex = 6;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblConfirmPassword.Location = new System.Drawing.Point(16, 147);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(137, 21);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNewPassword.DefaultText = "";
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNewPassword.Location = new System.Drawing.Point(16, 112);
            this.txtNewPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '●';
            this.txtNewPassword.PlaceholderText = "";
            this.txtNewPassword.SelectedText = "";
            this.txtNewPassword.Size = new System.Drawing.Size(792, 29);
            this.txtNewPassword.TabIndex = 4;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewPassword.Location = new System.Drawing.Point(16, 93);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(112, 21);
            this.lblNewPassword.TabIndex = 3;
            this.lblNewPassword.Text = "New Password";
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCurrentPassword.DefaultText = "";
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCurrentPassword.Location = new System.Drawing.Point(16, 58);
            this.txtCurrentPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.PasswordChar = '●';
            this.txtCurrentPassword.PlaceholderText = "";
            this.txtCurrentPassword.SelectedText = "";
            this.txtCurrentPassword.Size = new System.Drawing.Size(792, 29);
            this.txtCurrentPassword.TabIndex = 2;
            // 
            // lblCurrentPassword
            // 
            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCurrentPassword.Location = new System.Drawing.Point(16, 38);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(133, 21);
            this.lblCurrentPassword.TabIndex = 1;
            this.lblCurrentPassword.Text = "Current Password";
            // 
            // lblPasswordTitle
            // 
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblPasswordTitle.Location = new System.Drawing.Point(16, 13);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.Size = new System.Drawing.Size(195, 25);
            this.lblPasswordTitle.TabIndex = 0;
            this.lblPasswordTitle.Text = "CHANGE PASSWORD";
            // 
            // pnlDivider1
            // 
            this.pnlDivider1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(175)))), ((int)(((byte)(205)))));
            this.pnlDivider1.Location = new System.Drawing.Point(24, 189);
            this.pnlDivider1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlDivider1.Name = "pnlDivider1";
            this.pnlDivider1.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider1.TabIndex = 2;
            // 
            // pnlProfileCard
            // 
            this.pnlProfileCard.Controls.Add(this.btnUpdateProfile);
            this.pnlProfileCard.Controls.Add(this.txtEmail);
            this.pnlProfileCard.Controls.Add(this.lblEmail);
            this.pnlProfileCard.Controls.Add(this.txtFullName);
            this.pnlProfileCard.Controls.Add(this.lblFullName);
            this.pnlProfileCard.Controls.Add(this.lblProfileTitle);
            this.pnlProfileCard.FillColor = System.Drawing.Color.White;
            this.pnlProfileCard.Location = new System.Drawing.Point(24, 45);
            this.pnlProfileCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlProfileCard.Name = "pnlProfileCard";
            this.pnlProfileCard.Size = new System.Drawing.Size(832, 134);
            this.pnlProfileCard.TabIndex = 1;
            // 
            // btnUpdateProfile
            // 
            this.btnUpdateProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.btnUpdateProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdateProfile.ForeColor = System.Drawing.Color.White;
            this.btnUpdateProfile.Location = new System.Drawing.Point(620, 86);
            this.btnUpdateProfile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdateProfile.Name = "btnUpdateProfile";
            this.btnUpdateProfile.Size = new System.Drawing.Size(188, 34);
            this.btnUpdateProfile.TabIndex = 5;
            this.btnUpdateProfile.Text = "UPDATE PROFILE";
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(420, 86);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(388, 29);
            this.txtEmail.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmail.Location = new System.Drawing.Point(420, 67);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(48, 21);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email";
            // 
            // txtFullName
            // 
            this.txtFullName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFullName.DefaultText = "";
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Location = new System.Drawing.Point(16, 86);
            this.txtFullName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "";
            this.txtFullName.SelectedText = "";
            this.txtFullName.Size = new System.Drawing.Size(388, 29);
            this.txtFullName.TabIndex = 2;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFullName.Location = new System.Drawing.Point(16, 67);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(52, 21);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Name";
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblProfileTitle.Location = new System.Drawing.Point(16, 13);
            this.lblProfileTitle.Name = "lblProfileTitle";
            this.lblProfileTitle.Size = new System.Drawing.Size(221, 25);
            this.lblProfileTitle.TabIndex = 0;
            this.lblProfileTitle.Text = "PROFILE INFORMATION";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.Location = new System.Drawing.Point(24, 13);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(161, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "⚙ SETTINGS";
            // 
            // SuperAdminSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 675);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "SuperAdminSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Super Admin Settings";
            this.Load += new System.EventHandler(this.SuperAdminSettingsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlSystemCard.ResumeLayout(false);
            this.pnlSystemCard.PerformLayout();
            this.pnlPasswordCard.ResumeLayout(false);
            this.pnlPasswordCard.PerformLayout();
            this.pnlProfileCard.ResumeLayout(false);
            this.pnlProfileCard.PerformLayout();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderSuperAdmin;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSideNav;
        private Guna.UI2.WinForms.Guna2Button btnNavLogout;
        private Guna.UI2.WinForms.Guna2Button btnNavSettings;
        private Guna.UI2.WinForms.Guna2Button btnNavReports;
        private Guna.UI2.WinForms.Guna2Button btnNavAdmins;
        private Guna.UI2.WinForms.Guna2Button btnNavDashboard;
        private Guna.UI2.WinForms.Guna2Panel pnlSideDivider;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideSub;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideBrand;
        private System.Windows.Forms.PictureBox picSideLogo;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private System.Windows.Forms.Label lblFormTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlProfileCard;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2Button btnUpdateProfile;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider1;
        private Guna.UI2.WinForms.Guna2Panel pnlPasswordCard;
        private System.Windows.Forms.Label lblPasswordTitle;
        private System.Windows.Forms.Label lblCurrentPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private Guna.UI2.WinForms.Guna2Button btnChangePassword;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider2;
        private Guna.UI2.WinForms.Guna2Panel pnlSystemCard;
        private System.Windows.Forms.Label lblSystemTitle;
        private System.Windows.Forms.Label lblPharmacyNameTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlPharmacyName;
        private System.Windows.Forms.Label lblLowStock;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toggleLowStock;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlToggleStatus;
        private System.Windows.Forms.Label lblBackupTitle;
        private Guna.UI2.WinForms.Guna2Button btnBackupData;
    }
}
