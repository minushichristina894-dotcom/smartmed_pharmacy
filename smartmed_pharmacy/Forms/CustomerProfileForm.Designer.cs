namespace smartmed_pharmacy.Forms
{
    partial class CustomerProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerProfileForm));
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlHeaderCustomer = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlHeaderTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlSideNav = new Guna.UI2.WinForms.Guna2Panel();
            this.btnNavLogout = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavHistory = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavOffers = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavProfile = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavPrescription = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavOrders = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavCart = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavMedicines = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSideDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlSideSub = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlSideBrand = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.picSideLogo = new System.Windows.Forms.PictureBox();
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlAccountInfo = new Guna.UI2.WinForms.Guna2Panel();
            this.lblMemberSinceValue = new System.Windows.Forms.Label();
            this.lblMemberSinceTitle = new System.Windows.Forms.Label();
            this.lblCustomerIdValue = new System.Windows.Forms.Label();
            this.lblCustomerIdTitle = new System.Windows.Forms.Label();
            this.lblAccountInfoTitle = new System.Windows.Forms.Label();
            this.pnlProfileCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnUpdateProfile = new Guna.UI2.WinForms.Guna2Button();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlProfileImage = new Guna.UI2.WinForms.Guna2Panel();
            this.picProfile = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblProfilePlaceholder = new System.Windows.Forms.Label();
            this.lblProfileSectionTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlAccountInfo.SuspendLayout();
            this.pnlProfileCard.SuspendLayout();
            this.pnlProfileImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.htmlHeaderCustomer);
            this.pnlHeader.Controls.Add(this.htmlHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 52);
            this.pnlHeader.TabIndex = 0;
            // 
            // htmlHeaderCustomer
            // 
            this.htmlHeaderCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.htmlHeaderCustomer.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderCustomer.ForeColor = System.Drawing.Color.White;
            this.htmlHeaderCustomer.Location = new System.Drawing.Point(900, 14);
            this.htmlHeaderCustomer.Name = "htmlHeaderCustomer";
            this.htmlHeaderCustomer.Size = new System.Drawing.Size(113, 27);
            this.htmlHeaderCustomer.TabIndex = 1;
            this.htmlHeaderCustomer.Text = "Customer 👤";
            this.htmlHeaderCustomer.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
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
            this.pnlSideNav.Controls.Add(this.btnNavHistory);
            this.pnlSideNav.Controls.Add(this.btnNavOffers);
            this.pnlSideNav.Controls.Add(this.btnNavProfile);
            this.pnlSideNav.Controls.Add(this.btnNavPrescription);
            this.pnlSideNav.Controls.Add(this.btnNavOrders);
            this.pnlSideNav.Controls.Add(this.btnNavCart);
            this.pnlSideNav.Controls.Add(this.btnNavMedicines);
            this.pnlSideNav.Controls.Add(this.btnNavDashboard);
            this.pnlSideNav.Controls.Add(this.pnlSideDivider);
            this.pnlSideNav.Controls.Add(this.htmlSideSub);
            this.pnlSideNav.Controls.Add(this.htmlSideBrand);
            this.pnlSideNav.Controls.Add(this.picSideLogo);
            this.pnlSideNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideNav.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlSideNav.Location = new System.Drawing.Point(0, 52);
            this.pnlSideNav.Name = "pnlSideNav";
            this.pnlSideNav.Size = new System.Drawing.Size(220, 708);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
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
            // btnNavHistory
            // 
            this.btnNavHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHistory.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavHistory.ForeColor = System.Drawing.Color.White;
            this.btnNavHistory.Location = new System.Drawing.Point(12, 406);
            this.btnNavHistory.Name = "btnNavHistory";
            this.btnNavHistory.Size = new System.Drawing.Size(196, 42);
            this.btnNavHistory.TabIndex = 11;
            this.btnNavHistory.Text = "   📜 History";
            this.btnNavHistory.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavHistory.Click += new System.EventHandler(this.btnNavHistory_Click);
            // 
            // btnNavOffers
            // 
            this.btnNavOffers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOffers.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavOffers.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavOffers.ForeColor = System.Drawing.Color.White;
            this.btnNavOffers.Location = new System.Drawing.Point(12, 358);
            this.btnNavOffers.Name = "btnNavOffers";
            this.btnNavOffers.Size = new System.Drawing.Size(196, 42);
            this.btnNavOffers.TabIndex = 10;
            this.btnNavOffers.Text = "   ⭐ Offers";
            this.btnNavOffers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavOffers.Click += new System.EventHandler(this.btnNavOffers_Click);
            // 
            // btnNavProfile
            // 
            this.btnNavProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnNavProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavProfile.ForeColor = System.Drawing.Color.White;
            this.btnNavProfile.Location = new System.Drawing.Point(12, 310);
            this.btnNavProfile.Name = "btnNavProfile";
            this.btnNavProfile.Size = new System.Drawing.Size(196, 42);
            this.btnNavProfile.TabIndex = 9;
            this.btnNavProfile.Text = "   👤 Profile";
            this.btnNavProfile.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavProfile.Click += new System.EventHandler(this.btnNavProfile_Click);
            // 
            // btnNavPrescription
            // 
            this.btnNavPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPrescription.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavPrescription.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavPrescription.ForeColor = System.Drawing.Color.White;
            this.btnNavPrescription.Location = new System.Drawing.Point(12, 262);
            this.btnNavPrescription.Name = "btnNavPrescription";
            this.btnNavPrescription.Size = new System.Drawing.Size(196, 42);
            this.btnNavPrescription.TabIndex = 8;
            this.btnNavPrescription.Text = "   📄 Prescription";
            this.btnNavPrescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavPrescription.Click += new System.EventHandler(this.btnNavPrescription_Click);
            // 
            // btnNavOrders
            // 
            this.btnNavOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOrders.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavOrders.ForeColor = System.Drawing.Color.White;
            this.btnNavOrders.Location = new System.Drawing.Point(12, 214);
            this.btnNavOrders.Name = "btnNavOrders";
            this.btnNavOrders.Size = new System.Drawing.Size(196, 42);
            this.btnNavOrders.TabIndex = 7;
            this.btnNavOrders.Text = "   📦 Orders";
            this.btnNavOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavOrders.Click += new System.EventHandler(this.btnNavOrders_Click);
            // 
            // btnNavCart
            // 
            this.btnNavCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCart.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavCart.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavCart.ForeColor = System.Drawing.Color.White;
            this.btnNavCart.Location = new System.Drawing.Point(12, 166);
            this.btnNavCart.Name = "btnNavCart";
            this.btnNavCart.Size = new System.Drawing.Size(196, 42);
            this.btnNavCart.TabIndex = 6;
            this.btnNavCart.Text = "   🛒 Cart";
            this.btnNavCart.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavCart.Click += new System.EventHandler(this.btnNavCart_Click);
            // 
            // btnNavMedicines
            // 
            this.btnNavMedicines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMedicines.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavMedicines.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavMedicines.ForeColor = System.Drawing.Color.White;
            this.btnNavMedicines.Location = new System.Drawing.Point(12, 118);
            this.btnNavMedicines.Name = "btnNavMedicines";
            this.btnNavMedicines.Size = new System.Drawing.Size(196, 42);
            this.btnNavMedicines.TabIndex = 5;
            this.btnNavMedicines.Text = "   💊 Medicines";
            this.btnNavMedicines.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavMedicines.Click += new System.EventHandler(this.btnNavMedicines_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 70);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(196, 42);
            this.btnNavDashboard.TabIndex = 4;
            this.btnNavDashboard.Text = "   🏠 Dashboard";
            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSideDivider
            // 
            this.pnlSideDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(115)))), ((int)(((byte)(62)))));
            this.pnlSideDivider.Location = new System.Drawing.Point(16, 58);
            this.pnlSideDivider.Name = "pnlSideDivider";
            this.pnlSideDivider.Size = new System.Drawing.Size(188, 2);
            this.pnlSideDivider.TabIndex = 3;
            // 
            // htmlSideSub
            // 
            this.htmlSideSub.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideSub.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlSideSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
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
            this.pnlMain.Controls.Add(this.pnlAccountInfo);
            this.pnlMain.Controls.Add(this.pnlProfileCard);
            this.pnlMain.Controls.Add(this.lblProfileSectionTitle);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Controls.Add(this.btnBackToDashboard);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlAccountInfo
            // 
            this.pnlAccountInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlAccountInfo.BorderRadius = 10;
            this.pnlAccountInfo.BorderThickness = 1;
            this.pnlAccountInfo.Controls.Add(this.lblMemberSinceValue);
            this.pnlAccountInfo.Controls.Add(this.lblMemberSinceTitle);
            this.pnlAccountInfo.Controls.Add(this.lblCustomerIdValue);
            this.pnlAccountInfo.Controls.Add(this.lblCustomerIdTitle);
            this.pnlAccountInfo.Controls.Add(this.lblAccountInfoTitle);
            this.pnlAccountInfo.FillColor = System.Drawing.Color.White;
            this.pnlAccountInfo.Location = new System.Drawing.Point(24, 620);
            this.pnlAccountInfo.Name = "pnlAccountInfo";
            this.pnlAccountInfo.Size = new System.Drawing.Size(832, 120);
            this.pnlAccountInfo.TabIndex = 4;
            // 
            // lblMemberSinceValue
            // 
            this.lblMemberSinceValue.AutoSize = true;
            this.lblMemberSinceValue.BackColor = System.Drawing.Color.White;
            this.lblMemberSinceValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMemberSinceValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblMemberSinceValue.Location = new System.Drawing.Point(520, 72);
            this.lblMemberSinceValue.Name = "lblMemberSinceValue";
            this.lblMemberSinceValue.Size = new System.Drawing.Size(46, 23);
            this.lblMemberSinceValue.TabIndex = 4;
            this.lblMemberSinceValue.Text = "2026";
            // 
            // lblMemberSinceTitle
            // 
            this.lblMemberSinceTitle.AutoSize = true;
            this.lblMemberSinceTitle.BackColor = System.Drawing.Color.White;
            this.lblMemberSinceTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblMemberSinceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblMemberSinceTitle.Location = new System.Drawing.Point(360, 72);
            this.lblMemberSinceTitle.Name = "lblMemberSinceTitle";
            this.lblMemberSinceTitle.Size = new System.Drawing.Size(129, 23);
            this.lblMemberSinceTitle.TabIndex = 3;
            this.lblMemberSinceTitle.Text = "Member Since :";
            // 
            // lblCustomerIdValue
            // 
            this.lblCustomerIdValue.AutoSize = true;
            this.lblCustomerIdValue.BackColor = System.Drawing.Color.White;
            this.lblCustomerIdValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomerIdValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerIdValue.Location = new System.Drawing.Point(160, 72);
            this.lblCustomerIdValue.Name = "lblCustomerIdValue";
            this.lblCustomerIdValue.Size = new System.Drawing.Size(48, 23);
            this.lblCustomerIdValue.TabIndex = 2;
            this.lblCustomerIdValue.Text = "C001";
            // 
            // lblCustomerIdTitle
            // 
            this.lblCustomerIdTitle.AutoSize = true;
            this.lblCustomerIdTitle.BackColor = System.Drawing.Color.White;
            this.lblCustomerIdTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerIdTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerIdTitle.Location = new System.Drawing.Point(20, 72);
            this.lblCustomerIdTitle.Name = "lblCustomerIdTitle";
            this.lblCustomerIdTitle.Size = new System.Drawing.Size(115, 23);
            this.lblCustomerIdTitle.TabIndex = 1;
            this.lblCustomerIdTitle.Text = "Customer ID :";
            // 
            // lblAccountInfoTitle
            // 
            this.lblAccountInfoTitle.BackColor = System.Drawing.Color.White;
            this.lblAccountInfoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblAccountInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblAccountInfoTitle.Location = new System.Drawing.Point(0, 12);
            this.lblAccountInfoTitle.Name = "lblAccountInfoTitle";
            this.lblAccountInfoTitle.Size = new System.Drawing.Size(832, 28);
            this.lblAccountInfoTitle.TabIndex = 0;
            this.lblAccountInfoTitle.Text = "Account Information";
            this.lblAccountInfoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlProfileCard
            // 
            this.pnlProfileCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlProfileCard.BorderRadius = 10;
            this.pnlProfileCard.BorderThickness = 1;
            this.pnlProfileCard.Controls.Add(this.btnUpdateProfile);
            this.pnlProfileCard.Controls.Add(this.txtPassword);
            this.pnlProfileCard.Controls.Add(this.lblPassword);
            this.pnlProfileCard.Controls.Add(this.txtAddress);
            this.pnlProfileCard.Controls.Add(this.lblAddress);
            this.pnlProfileCard.Controls.Add(this.txtPhone);
            this.pnlProfileCard.Controls.Add(this.lblPhone);
            this.pnlProfileCard.Controls.Add(this.txtEmail);
            this.pnlProfileCard.Controls.Add(this.lblEmail);
            this.pnlProfileCard.Controls.Add(this.txtName);
            this.pnlProfileCard.Controls.Add(this.lblName);
            this.pnlProfileCard.Controls.Add(this.pnlProfileImage);
            this.pnlProfileCard.FillColor = System.Drawing.Color.White;
            this.pnlProfileCard.Location = new System.Drawing.Point(24, 152);
            this.pnlProfileCard.Name = "pnlProfileCard";
            this.pnlProfileCard.Size = new System.Drawing.Size(832, 456);
            this.pnlProfileCard.TabIndex = 3;
            // 
            // btnUpdateProfile
            // 
            this.btnUpdateProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnUpdateProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnUpdateProfile.ForeColor = System.Drawing.Color.White;
            this.btnUpdateProfile.Location = new System.Drawing.Point(316, 404);
            this.btnUpdateProfile.Name = "btnUpdateProfile";
            this.btnUpdateProfile.Size = new System.Drawing.Size(200, 42);
            this.btnUpdateProfile.TabIndex = 11;
            this.btnUpdateProfile.Text = "UPDATE PROFILE";
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtPassword.Location = new System.Drawing.Point(20, 360);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Enter password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(792, 32);
            this.txtPassword.TabIndex = 10;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.White;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblPassword.Location = new System.Drawing.Point(20, 332);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(82, 23);
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Password";
            // 
            // txtAddress
            // 
            this.txtAddress.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAddress.DefaultText = "";
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtAddress.Location = new System.Drawing.Point(20, 288);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.PlaceholderText = "Enter address";
            this.txtAddress.SelectedText = "";
            this.txtAddress.Size = new System.Drawing.Size(792, 32);
            this.txtAddress.TabIndex = 8;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.White;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblAddress.Location = new System.Drawing.Point(20, 260);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(70, 23);
            this.lblAddress.TabIndex = 7;
            this.lblAddress.Text = "Address";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhone.DefaultText = "";
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtPhone.Location = new System.Drawing.Point(20, 216);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderText = "Enter phone number";
            this.txtPhone.SelectedText = "";
            this.txtPhone.Size = new System.Drawing.Size(792, 32);
            this.txtPhone.TabIndex = 6;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.White;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblPhone.Location = new System.Drawing.Point(20, 188);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(59, 23);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Phone";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtEmail.Location = new System.Drawing.Point(20, 144);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "Enter email address";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(792, 32);
            this.txtEmail.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.White;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblEmail.Location = new System.Drawing.Point(20, 116);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 23);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email";
            // 
            // txtName
            // 
            this.txtName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.DefaultText = "";
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtName.Location = new System.Drawing.Point(20, 72);
            this.txtName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderText = "Enter full name";
            this.txtName.SelectedText = "";
            this.txtName.Size = new System.Drawing.Size(792, 32);
            this.txtName.TabIndex = 2;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.White;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblName.Location = new System.Drawing.Point(20, 44);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(56, 23);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Name";
            // 
            // pnlProfileImage
            // 
            this.pnlProfileImage.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlProfileImage.BorderRadius = 60;
            this.pnlProfileImage.BorderThickness = 1;
            this.pnlProfileImage.Controls.Add(this.picProfile);
            this.pnlProfileImage.Controls.Add(this.lblProfilePlaceholder);
            this.pnlProfileImage.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlProfileImage.Location = new System.Drawing.Point(356, 8);
            this.pnlProfileImage.Name = "pnlProfileImage";
            this.pnlProfileImage.Size = new System.Drawing.Size(120, 120);
            this.pnlProfileImage.TabIndex = 0;
            // 
            // picProfile
            // 
            this.picProfile.BackColor = System.Drawing.Color.Transparent;
            this.picProfile.BorderRadius = 60;
            this.picProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.picProfile.ImageRotate = 0F;
            this.picProfile.Location = new System.Drawing.Point(0, 0);
            this.picProfile.Name = "picProfile";
            this.picProfile.Size = new System.Drawing.Size(120, 120);
            this.picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfile.TabIndex = 1;
            this.picProfile.TabStop = false;
            this.picProfile.Click += new System.EventHandler(this.picProfile_Click);
            // 
            // lblProfilePlaceholder
            // 
            this.lblProfilePlaceholder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblProfilePlaceholder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblProfilePlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProfilePlaceholder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblProfilePlaceholder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(120)))), ((int)(((byte)(100)))));
            this.lblProfilePlaceholder.Location = new System.Drawing.Point(0, 0);
            this.lblProfilePlaceholder.Name = "lblProfilePlaceholder";
            this.lblProfilePlaceholder.Size = new System.Drawing.Size(120, 120);
            this.lblProfilePlaceholder.TabIndex = 0;
            this.lblProfilePlaceholder.Text = "👤\r\nIMAGE";
            this.lblProfilePlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblProfilePlaceholder.Click += new System.EventHandler(this.lblProfilePlaceholder_Click);
            // 
            // lblProfileSectionTitle
            // 
            this.lblProfileSectionTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblProfileSectionTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblProfileSectionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblProfileSectionTitle.Location = new System.Drawing.Point(24, 120);
            this.lblProfileSectionTitle.Name = "lblProfileSectionTitle";
            this.lblProfileSectionTitle.Size = new System.Drawing.Size(832, 28);
            this.lblProfileSectionTitle.TabIndex = 2;
            this.lblProfileSectionTitle.Text = "PROFILE INFORMATION";
            this.lblProfileSectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 48);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(832, 36);
            this.lblFormTitle.TabIndex = 1;
            this.lblFormTitle.Text = "👤 MY PROFILE";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBackToDashboard
            // 
            this.btnBackToDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToDashboard.FillColor = System.Drawing.Color.White;
            this.btnBackToDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnBackToDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnBackToDashboard.Location = new System.Drawing.Point(676, 6);
            this.btnBackToDashboard.Name = "btnBackToDashboard";
            this.btnBackToDashboard.Size = new System.Drawing.Size(180, 34);
            this.btnBackToDashboard.TabIndex = 0;
            this.btnBackToDashboard.Text = "← Back Dashboard";
            this.btnBackToDashboard.Click += new System.EventHandler(this.btnBackToDashboard_Click);
            // 
            // CustomerProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerProfileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - My Profile";
            this.Load += new System.EventHandler(this.CustomerProfileForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlAccountInfo.ResumeLayout(false);
            this.pnlAccountInfo.PerformLayout();
            this.pnlProfileCard.ResumeLayout(false);
            this.pnlProfileCard.PerformLayout();
            this.pnlProfileImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).EndInit();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderCustomer;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSideNav;
        private System.Windows.Forms.PictureBox picSideLogo;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideBrand;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideSub;
        private Guna.UI2.WinForms.Guna2Panel pnlSideDivider;
        private Guna.UI2.WinForms.Guna2Button btnNavDashboard;
        private Guna.UI2.WinForms.Guna2Button btnNavMedicines;
        private Guna.UI2.WinForms.Guna2Button btnNavCart;
        private Guna.UI2.WinForms.Guna2Button btnNavOrders;
        private Guna.UI2.WinForms.Guna2Button btnNavPrescription;
        private Guna.UI2.WinForms.Guna2Button btnNavProfile;
        private Guna.UI2.WinForms.Guna2Button btnNavOffers;
        private Guna.UI2.WinForms.Guna2Button btnNavHistory;
        private Guna.UI2.WinForms.Guna2Button btnNavLogout;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblProfileSectionTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlProfileCard;
        private Guna.UI2.WinForms.Guna2Panel pnlProfileImage;
        private System.Windows.Forms.Label lblProfilePlaceholder;
        private Guna.UI2.WinForms.Guna2PictureBox picProfile;
        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2Button btnUpdateProfile;
        private Guna.UI2.WinForms.Guna2Panel pnlAccountInfo;
        private System.Windows.Forms.Label lblAccountInfoTitle;
        private System.Windows.Forms.Label lblCustomerIdTitle;
        private System.Windows.Forms.Label lblCustomerIdValue;
        private System.Windows.Forms.Label lblMemberSinceTitle;
        private System.Windows.Forms.Label lblMemberSinceValue;
    }
}
