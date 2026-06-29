namespace smartmed_pharmacy.Forms
{
    partial class AdminSettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminSettingsForm));
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlHeaderAdmin = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlHeaderTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlSideNav = new Guna.UI2.WinForms.Guna2Panel();
            this.btnNavLogout = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavSettings = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavReports = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavOrders = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavCustomers = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavMedicines = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSideDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlSideSub = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlSideBrand = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.picSideLogo = new System.Windows.Forms.PictureBox();
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.lblPasswordSection = new System.Windows.Forms.Label();
            this.pnlPharmacyCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlPharmacyContact = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlPharmacyName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPharmacyTitle = new System.Windows.Forms.Label();
            this.pnlDivider3 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlNotificationCard = new Guna.UI2.WinForms.Guna2Panel();
            this.toggleExpiryAlert = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblExpiryAlert = new System.Windows.Forms.Label();
            this.toggleOrderNotification = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblOrderNotification = new System.Windows.Forms.Label();
            this.toggleLowStock = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.lblNotificationTitle = new System.Windows.Forms.Label();
            this.pnlDivider2 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlPasswordCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnChangePassword = new Guna.UI2.WinForms.Guna2Button();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.pnlDivider1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlProfileCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnUpdateProfile = new Guna.UI2.WinForms.Guna2Button();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtAdminName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblAdminName = new System.Windows.Forms.Label();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlPharmacyCard.SuspendLayout();
            this.pnlNotificationCard.SuspendLayout();
            this.pnlPasswordCard.SuspendLayout();
            this.pnlProfileCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.htmlHeaderAdmin);
            this.pnlHeader.Controls.Add(this.htmlHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 52);
            this.pnlHeader.TabIndex = 0;
            // 
            // htmlHeaderAdmin
            // 
            this.htmlHeaderAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.htmlHeaderAdmin.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderAdmin.ForeColor = System.Drawing.Color.White;
            this.htmlHeaderAdmin.Location = new System.Drawing.Point(900, 14);
            this.htmlHeaderAdmin.Name = "htmlHeaderAdmin";
            this.htmlHeaderAdmin.Size = new System.Drawing.Size(111, 27);
            this.htmlHeaderAdmin.TabIndex = 1;
            this.htmlHeaderAdmin.Text = "Admin 👨‍💼";
            this.htmlHeaderAdmin.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // htmlHeaderTitle
            // 
            this.htmlHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.htmlHeaderTitle.Location = new System.Drawing.Point(20, 11);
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
            this.pnlSideNav.Controls.Add(this.btnNavOrders);
            this.pnlSideNav.Controls.Add(this.btnNavCustomers);
            this.pnlSideNav.Controls.Add(this.btnNavMedicines);
            this.pnlSideNav.Controls.Add(this.btnNavDashboard);
            this.pnlSideNav.Controls.Add(this.pnlSideDivider);
            this.pnlSideNav.Controls.Add(this.htmlSideSub);
            this.pnlSideNav.Controls.Add(this.htmlSideBrand);
            this.pnlSideNav.Controls.Add(this.picSideLogo);
            this.pnlSideNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideNav.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.pnlSideNav.Location = new System.Drawing.Point(0, 52);
            this.pnlSideNav.Name = "pnlSideNav";
            this.pnlSideNav.Size = new System.Drawing.Size(220, 708);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavLogout.ForeColor = System.Drawing.Color.White;
            this.btnNavLogout.Location = new System.Drawing.Point(12, 654);
            this.btnNavLogout.Name = "btnNavLogout";
            this.btnNavLogout.Size = new System.Drawing.Size(196, 42);
            this.btnNavLogout.TabIndex = 12;
            this.btnNavLogout.Text = "   🚪 Logout";
            this.btnNavLogout.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavLogout.Click += new System.EventHandler(this.btnNavLogout_Click);
            // 
            // btnNavSettings
            // 
            this.btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSettings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavSettings.ForeColor = System.Drawing.Color.White;
            this.btnNavSettings.Location = new System.Drawing.Point(12, 358);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Size = new System.Drawing.Size(196, 42);
            this.btnNavSettings.TabIndex = 11;
            this.btnNavSettings.Text = "   ⚙ Settings";
            this.btnNavSettings.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavSettings.Click += new System.EventHandler(this.btnNavSettings_Click);
            // 
            // btnNavReports
            // 
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(12, 310);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Size = new System.Drawing.Size(196, 42);
            this.btnNavReports.TabIndex = 10;
            this.btnNavReports.Text = "   📊 Reports";
            this.btnNavReports.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);
            // 
            // btnNavOrders
            // 
            this.btnNavOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOrders.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnNavOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavOrders.ForeColor = System.Drawing.Color.White;
            this.btnNavOrders.Location = new System.Drawing.Point(12, 262);
            this.btnNavOrders.Name = "btnNavOrders";
            this.btnNavOrders.Size = new System.Drawing.Size(196, 42);
            this.btnNavOrders.TabIndex = 9;
            this.btnNavOrders.Text = "   📦 Orders";
            this.btnNavOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavOrders.Click += new System.EventHandler(this.btnNavOrders_Click);
            // 
            // btnNavCustomers
            // 
            this.btnNavCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCustomers.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnNavCustomers.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavCustomers.ForeColor = System.Drawing.Color.White;
            this.btnNavCustomers.Location = new System.Drawing.Point(12, 214);
            this.btnNavCustomers.Name = "btnNavCustomers";
            this.btnNavCustomers.Size = new System.Drawing.Size(196, 42);
            this.btnNavCustomers.TabIndex = 8;
            this.btnNavCustomers.Text = "   👥 Customers";
            this.btnNavCustomers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavCustomers.Click += new System.EventHandler(this.btnNavCustomers_Click);
            // 
            // btnNavMedicines
            // 
            this.btnNavMedicines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMedicines.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnNavMedicines.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavMedicines.ForeColor = System.Drawing.Color.White;
            this.btnNavMedicines.Location = new System.Drawing.Point(12, 166);
            this.btnNavMedicines.Name = "btnNavMedicines";
            this.btnNavMedicines.Size = new System.Drawing.Size(196, 42);
            this.btnNavMedicines.TabIndex = 7;
            this.btnNavMedicines.Text = "   💊 Medicines";
            this.btnNavMedicines.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavMedicines.Click += new System.EventHandler(this.btnNavMedicines_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 118);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(196, 42);
            this.btnNavDashboard.TabIndex = 6;
            this.btnNavDashboard.Text = "   🏠 Dashboard";
            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSideDivider
            // 
            this.pnlSideDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.pnlSideDivider.Location = new System.Drawing.Point(16, 58);
            this.pnlSideDivider.Name = "pnlSideDivider";
            this.pnlSideDivider.Size = new System.Drawing.Size(188, 2);
            this.pnlSideDivider.TabIndex = 3;
            // 
            // htmlSideSub
            // 
            this.htmlSideSub.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideSub.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlSideSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.htmlSideSub.Location = new System.Drawing.Point(16, 36);
            this.htmlSideSub.Name = "htmlSideSub";
            this.htmlSideSub.Size = new System.Drawing.Size(84, 22);
            this.htmlSideSub.TabIndex = 2;
            this.htmlSideSub.Text = "PHARMACY";
            // 
            // htmlSideBrand
            // 
            this.htmlSideBrand.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.htmlSideBrand.ForeColor = System.Drawing.Color.White;
            this.htmlSideBrand.Location = new System.Drawing.Point(16, 16);
            this.htmlSideBrand.Name = "htmlSideBrand";
            this.htmlSideBrand.Size = new System.Drawing.Size(123, 25);
            this.htmlSideBrand.TabIndex = 1;
            this.htmlSideBrand.Text = "💊 SMARTMED";
            // 
            // picSideLogo
            // 
            this.picSideLogo.Location = new System.Drawing.Point(150, 6);
            this.picSideLogo.Name = "picSideLogo";
            this.picSideLogo.Size = new System.Drawing.Size(64, 48);
            this.picSideLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSideLogo.TabIndex = 0;
            this.picSideLogo.TabStop = false;
            this.picSideLogo.Visible = false;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.lblPasswordSection);
            this.pnlMain.Controls.Add(this.pnlPharmacyCard);
            this.pnlMain.Controls.Add(this.pnlDivider3);
            this.pnlMain.Controls.Add(this.pnlNotificationCard);
            this.pnlMain.Controls.Add(this.pnlDivider2);
            this.pnlMain.Controls.Add(this.pnlPasswordCard);
            this.pnlMain.Controls.Add(this.pnlDivider1);
            this.pnlMain.Controls.Add(this.pnlProfileCard);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // lblPasswordSection
            // 
            this.lblPasswordSection.AutoSize = true;
            this.lblPasswordSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblPasswordSection.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblPasswordSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblPasswordSection.Location = new System.Drawing.Point(24, 252);
            this.lblPasswordSection.Name = "lblPasswordSection";
            this.lblPasswordSection.Size = new System.Drawing.Size(195, 25);
            this.lblPasswordSection.TabIndex = 8;
            this.lblPasswordSection.Text = "CHANGE PASSWORD";
            // 
            // pnlPharmacyCard
            // 
            this.pnlPharmacyCard.Controls.Add(this.htmlPharmacyContact);
            this.pnlPharmacyCard.Controls.Add(this.htmlPharmacyName);
            this.pnlPharmacyCard.Controls.Add(this.lblPharmacyTitle);
            this.pnlPharmacyCard.FillColor = System.Drawing.Color.White;
            this.pnlPharmacyCard.Location = new System.Drawing.Point(24, 696);
            this.pnlPharmacyCard.Name = "pnlPharmacyCard";
            this.pnlPharmacyCard.Size = new System.Drawing.Size(832, 100);
            this.pnlPharmacyCard.TabIndex = 7;
            // 
            // htmlPharmacyContact
            // 
            this.htmlPharmacyContact.BackColor = System.Drawing.Color.Transparent;
            this.htmlPharmacyContact.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlPharmacyContact.Location = new System.Drawing.Point(16, 68);
            this.htmlPharmacyContact.Name = "htmlPharmacyContact";
            this.htmlPharmacyContact.Size = new System.Drawing.Size(155, 25);
            this.htmlPharmacyContact.TabIndex = 2;
            this.htmlPharmacyContact.Text = "Contact: 077xxxxxxx";
            // 
            // htmlPharmacyName
            // 
            this.htmlPharmacyName.BackColor = System.Drawing.Color.Transparent;
            this.htmlPharmacyName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlPharmacyName.Location = new System.Drawing.Point(16, 40);
            this.htmlPharmacyName.Name = "htmlPharmacyName";
            this.htmlPharmacyName.Size = new System.Drawing.Size(217, 25);
            this.htmlPharmacyName.TabIndex = 1;
            this.htmlPharmacyName.Text = "Name: SmartMed Pharmacy";
            // 
            // lblPharmacyTitle
            // 
            this.lblPharmacyTitle.AutoSize = true;
            this.lblPharmacyTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblPharmacyTitle.Location = new System.Drawing.Point(16, 12);
            this.lblPharmacyTitle.Name = "lblPharmacyTitle";
            this.lblPharmacyTitle.Size = new System.Drawing.Size(205, 25);
            this.lblPharmacyTitle.TabIndex = 0;
            this.lblPharmacyTitle.Text = "Pharmacy Information";
            // 
            // pnlDivider3
            // 
            this.pnlDivider3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider3.Location = new System.Drawing.Point(24, 684);
            this.pnlDivider3.Name = "pnlDivider3";
            this.pnlDivider3.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider3.TabIndex = 6;
            // 
            // pnlNotificationCard
            // 
            this.pnlNotificationCard.Controls.Add(this.toggleExpiryAlert);
            this.pnlNotificationCard.Controls.Add(this.lblExpiryAlert);
            this.pnlNotificationCard.Controls.Add(this.toggleOrderNotification);
            this.pnlNotificationCard.Controls.Add(this.lblOrderNotification);
            this.pnlNotificationCard.Controls.Add(this.toggleLowStock);
            this.pnlNotificationCard.Controls.Add(this.lblLowStock);
            this.pnlNotificationCard.Controls.Add(this.lblNotificationTitle);
            this.pnlNotificationCard.FillColor = System.Drawing.Color.White;
            this.pnlNotificationCard.Location = new System.Drawing.Point(24, 516);
            this.pnlNotificationCard.Name = "pnlNotificationCard";
            this.pnlNotificationCard.Size = new System.Drawing.Size(832, 156);
            this.pnlNotificationCard.TabIndex = 5;
            // 
            // toggleExpiryAlert
            // 
            this.toggleExpiryAlert.Checked = true;
            this.toggleExpiryAlert.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.toggleExpiryAlert.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.toggleExpiryAlert.Location = new System.Drawing.Point(720, 112);
            this.toggleExpiryAlert.Name = "toggleExpiryAlert";
            this.toggleExpiryAlert.Size = new System.Drawing.Size(88, 28);
            this.toggleExpiryAlert.TabIndex = 6;
            this.toggleExpiryAlert.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.toggleExpiryAlert.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.toggleExpiryAlert.CheckedChanged += new System.EventHandler(this.toggleExpiryAlert_CheckedChanged);
            // 
            // lblExpiryAlert
            // 
            this.lblExpiryAlert.AutoSize = true;
            this.lblExpiryAlert.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExpiryAlert.Location = new System.Drawing.Point(16, 116);
            this.lblExpiryAlert.Name = "lblExpiryAlert";
            this.lblExpiryAlert.Size = new System.Drawing.Size(96, 23);
            this.lblExpiryAlert.TabIndex = 5;
            this.lblExpiryAlert.Text = "Expiry Alert";
            // 
            // toggleOrderNotification
            // 
            this.toggleOrderNotification.Checked = true;
            this.toggleOrderNotification.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.toggleOrderNotification.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.toggleOrderNotification.Location = new System.Drawing.Point(720, 76);
            this.toggleOrderNotification.Name = "toggleOrderNotification";
            this.toggleOrderNotification.Size = new System.Drawing.Size(88, 28);
            this.toggleOrderNotification.TabIndex = 4;
            this.toggleOrderNotification.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.toggleOrderNotification.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.toggleOrderNotification.CheckedChanged += new System.EventHandler(this.toggleOrderNotification_CheckedChanged);
            // 
            // lblOrderNotification
            // 
            this.lblOrderNotification.AutoSize = true;
            this.lblOrderNotification.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOrderNotification.Location = new System.Drawing.Point(16, 80);
            this.lblOrderNotification.Name = "lblOrderNotification";
            this.lblOrderNotification.Size = new System.Drawing.Size(148, 23);
            this.lblOrderNotification.TabIndex = 3;
            this.lblOrderNotification.Text = "Order Notification";
            // 
            // toggleLowStock
            // 
            this.toggleLowStock.Checked = true;
            this.toggleLowStock.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.toggleLowStock.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.toggleLowStock.Location = new System.Drawing.Point(720, 40);
            this.toggleLowStock.Name = "toggleLowStock";
            this.toggleLowStock.Size = new System.Drawing.Size(88, 28);
            this.toggleLowStock.TabIndex = 2;
            this.toggleLowStock.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.toggleLowStock.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.toggleLowStock.CheckedChanged += new System.EventHandler(this.toggleLowStock_CheckedChanged);
            // 
            // lblLowStock
            // 
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLowStock.Location = new System.Drawing.Point(16, 44);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(126, 23);
            this.lblLowStock.TabIndex = 1;
            this.lblLowStock.Text = "Low Stock Alert";
            // 
            // lblNotificationTitle
            // 
            this.lblNotificationTitle.AutoSize = true;
            this.lblNotificationTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblNotificationTitle.Location = new System.Drawing.Point(16, 12);
            this.lblNotificationTitle.Name = "lblNotificationTitle";
            this.lblNotificationTitle.Size = new System.Drawing.Size(230, 25);
            this.lblNotificationTitle.TabIndex = 0;
            this.lblNotificationTitle.Text = "NOTIFICATION SETTINGS";
            // 
            // pnlDivider2
            // 
            this.pnlDivider2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider2.Location = new System.Drawing.Point(24, 504);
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
            this.pnlPasswordCard.FillColor = System.Drawing.Color.White;
            this.pnlPasswordCard.Location = new System.Drawing.Point(24, 280);
            this.pnlPasswordCard.Name = "pnlPasswordCard";
            this.pnlPasswordCard.Size = new System.Drawing.Size(832, 212);
            this.pnlPasswordCard.TabIndex = 3;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(588, 160);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(220, 40);
            this.btnChangePassword.TabIndex = 7;
            this.btnChangePassword.Text = "CHANGE PASSWORD";
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(420, 108);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PlaceholderText = "";
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.Size = new System.Drawing.Size(388, 40);
            this.txtConfirmPassword.TabIndex = 6;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.Location = new System.Drawing.Point(420, 84);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(142, 21);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNewPassword.DefaultText = "";
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNewPassword.Location = new System.Drawing.Point(16, 108);
            this.txtNewPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PlaceholderText = "";
            this.txtNewPassword.SelectedText = "";
            this.txtNewPassword.Size = new System.Drawing.Size(388, 40);
            this.txtNewPassword.TabIndex = 4;
            this.txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNewPassword.Location = new System.Drawing.Point(16, 84);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(116, 21);
            this.lblNewPassword.TabIndex = 3;
            this.lblNewPassword.Text = "New Password";
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCurrentPassword.DefaultText = "";
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCurrentPassword.Location = new System.Drawing.Point(16, 40);
            this.txtCurrentPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.PlaceholderText = "";
            this.txtCurrentPassword.SelectedText = "";
            this.txtCurrentPassword.Size = new System.Drawing.Size(792, 40);
            this.txtCurrentPassword.TabIndex = 2;
            this.txtCurrentPassword.UseSystemPasswordChar = true;
            // 
            // lblCurrentPassword
            // 
            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPassword.Location = new System.Drawing.Point(16, 16);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(138, 21);
            this.lblCurrentPassword.TabIndex = 1;
            this.lblCurrentPassword.Text = "Current Password";
            // 
            // pnlDivider1
            // 
            this.pnlDivider1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider1.Location = new System.Drawing.Point(24, 240);
            this.pnlDivider1.Name = "pnlDivider1";
            this.pnlDivider1.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider1.TabIndex = 2;
            // 
            // pnlProfileCard
            // 
            this.pnlProfileCard.Controls.Add(this.btnUpdateProfile);
            this.pnlProfileCard.Controls.Add(this.txtPhone);
            this.pnlProfileCard.Controls.Add(this.lblPhone);
            this.pnlProfileCard.Controls.Add(this.txtEmail);
            this.pnlProfileCard.Controls.Add(this.lblEmail);
            this.pnlProfileCard.Controls.Add(this.txtAdminName);
            this.pnlProfileCard.Controls.Add(this.lblAdminName);
            this.pnlProfileCard.Controls.Add(this.lblProfileTitle);
            this.pnlProfileCard.FillColor = System.Drawing.Color.White;
            this.pnlProfileCard.Location = new System.Drawing.Point(24, 52);
            this.pnlProfileCard.Name = "pnlProfileCard";
            this.pnlProfileCard.Size = new System.Drawing.Size(832, 176);
            this.pnlProfileCard.TabIndex = 1;
            // 
            // btnUpdateProfile
            // 
            this.btnUpdateProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.btnUpdateProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdateProfile.ForeColor = System.Drawing.Color.White;
            this.btnUpdateProfile.Location = new System.Drawing.Point(588, 124);
            this.btnUpdateProfile.Name = "btnUpdateProfile";
            this.btnUpdateProfile.Size = new System.Drawing.Size(220, 40);
            this.btnUpdateProfile.TabIndex = 7;
            this.btnUpdateProfile.Text = "UPDATE PROFILE";
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);
            // 
            // txtPhone
            // 
            this.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhone.DefaultText = "";
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(16, 124);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderText = "";
            this.txtPhone.SelectedText = "";
            this.txtPhone.Size = new System.Drawing.Size(388, 40);
            this.txtPhone.TabIndex = 6;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(16, 100);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(120, 21);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Phone Number";
            // 
            // txtEmail
            // 
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(420, 56);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(388, 40);
            this.txtEmail.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(420, 32);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(48, 21);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email";
            // 
            // txtAdminName
            // 
            this.txtAdminName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAdminName.DefaultText = "";
            this.txtAdminName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAdminName.Location = new System.Drawing.Point(16, 56);
            this.txtAdminName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAdminName.Name = "txtAdminName";
            this.txtAdminName.PlaceholderText = "";
            this.txtAdminName.SelectedText = "";
            this.txtAdminName.Size = new System.Drawing.Size(388, 40);
            this.txtAdminName.TabIndex = 2;
            // 
            // lblAdminName
            // 
            this.lblAdminName.AutoSize = true;
            this.lblAdminName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAdminName.Location = new System.Drawing.Point(16, 32);
            this.lblAdminName.Name = "lblAdminName";
            this.lblAdminName.Size = new System.Drawing.Size(105, 21);
            this.lblAdminName.TabIndex = 1;
            this.lblAdminName.Text = "Admin Name";
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblProfileTitle.Location = new System.Drawing.Point(16, 8);
            this.lblProfileTitle.Name = "lblProfileTitle";
            this.lblProfileTitle.Size = new System.Drawing.Size(173, 25);
            this.lblProfileTitle.TabIndex = 0;
            this.lblProfileTitle.Text = "PROFILE SETTINGS";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 12);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(161, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "⚙ SETTINGS";
            // 
            // AdminSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Admin Settings";
            this.Load += new System.EventHandler(this.AdminSettingsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlPharmacyCard.ResumeLayout(false);
            this.pnlPharmacyCard.PerformLayout();
            this.pnlNotificationCard.ResumeLayout(false);
            this.pnlNotificationCard.PerformLayout();
            this.pnlPasswordCard.ResumeLayout(false);
            this.pnlPasswordCard.PerformLayout();
            this.pnlProfileCard.ResumeLayout(false);
            this.pnlProfileCard.PerformLayout();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderAdmin;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSideNav;
        private Guna.UI2.WinForms.Guna2Button btnNavLogout;
        private Guna.UI2.WinForms.Guna2Button btnNavSettings;
        private Guna.UI2.WinForms.Guna2Button btnNavReports;
        private Guna.UI2.WinForms.Guna2Button btnNavOrders;
        private Guna.UI2.WinForms.Guna2Button btnNavCustomers;
        private Guna.UI2.WinForms.Guna2Button btnNavMedicines;
        private Guna.UI2.WinForms.Guna2Button btnNavDashboard;
        private Guna.UI2.WinForms.Guna2Panel pnlSideDivider;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideSub;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideBrand;
        private System.Windows.Forms.PictureBox picSideLogo;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblPasswordSection;
        private Guna.UI2.WinForms.Guna2Panel pnlProfileCard;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblAdminName;
        private Guna.UI2.WinForms.Guna2TextBox txtAdminName;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private Guna.UI2.WinForms.Guna2Button btnUpdateProfile;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider1;
        private Guna.UI2.WinForms.Guna2Panel pnlPasswordCard;
        private System.Windows.Forms.Label lblCurrentPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private Guna.UI2.WinForms.Guna2Button btnChangePassword;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider2;
        private Guna.UI2.WinForms.Guna2Panel pnlNotificationCard;
        private System.Windows.Forms.Label lblNotificationTitle;
        private System.Windows.Forms.Label lblLowStock;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toggleLowStock;
        private System.Windows.Forms.Label lblOrderNotification;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toggleOrderNotification;
        private System.Windows.Forms.Label lblExpiryAlert;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toggleExpiryAlert;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider3;
        private Guna.UI2.WinForms.Guna2Panel pnlPharmacyCard;
        private System.Windows.Forms.Label lblPharmacyTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlPharmacyName;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlPharmacyContact;
    }
}
