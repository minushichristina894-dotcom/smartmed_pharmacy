namespace smartmed_pharmacy.Forms
{
    partial class CustomerOrderHistoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerOrderHistoryForm));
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
            this.pnlExport = new Guna.UI2.WinForms.Guna2Panel();
            this.btnExportPDF = new Guna.UI2.WinForms.Guna2Button();
            this.htmlExportIcon = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlExportTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.flpOrderCards = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPreviousOrdersTitle = new System.Windows.Forms.Label();
            this.pnlSearch = new Guna.UI2.WinForms.Guna2Panel();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchOrder = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSearchOrder = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlExport.SuspendLayout();
            this.pnlSearch.SuspendLayout();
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
            this.btnNavHistory.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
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
            this.btnNavProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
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
            this.htmlSideBrand.Size = new System.Drawing.Size(96, 25);
            this.htmlSideBrand.TabIndex = 1;
            this.htmlSideBrand.Text = "SMARTMED";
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
            this.pnlMain.Controls.Add(this.pnlExport);
            this.pnlMain.Controls.Add(this.pnlDivider);
            this.pnlMain.Controls.Add(this.flpOrderCards);
            this.pnlMain.Controls.Add(this.lblPreviousOrdersTitle);
            this.pnlMain.Controls.Add(this.pnlSearch);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Controls.Add(this.btnBackToDashboard);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlExport
            // 
            this.pnlExport.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlExport.BorderRadius = 10;
            this.pnlExport.BorderThickness = 1;
            this.pnlExport.Controls.Add(this.btnExportPDF);
            this.pnlExport.Controls.Add(this.htmlExportIcon);
            this.pnlExport.Controls.Add(this.htmlExportTitle);
            this.pnlExport.FillColor = System.Drawing.Color.White;
            this.pnlExport.Location = new System.Drawing.Point(24, 560);
            this.pnlExport.Name = "pnlExport";
            this.pnlExport.Size = new System.Drawing.Size(832, 140);
            this.pnlExport.TabIndex = 6;
            // 
            // btnExportPDF
            // 
            this.btnExportPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPDF.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnExportPDF.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnExportPDF.ForeColor = System.Drawing.Color.White;
            this.btnExportPDF.Location = new System.Drawing.Point(316, 88);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.Size = new System.Drawing.Size(200, 40);
            this.btnExportPDF.TabIndex = 2;
            this.btnExportPDF.Text = "EXPORT PDF";
            this.btnExportPDF.Click += new System.EventHandler(this.btnExportPDF_Click);
            // 
            // htmlExportIcon
            // 
            this.htmlExportIcon.BackColor = System.Drawing.Color.Transparent;
            this.htmlExportIcon.Font = new System.Drawing.Font("Segoe UI", 24F);
            this.htmlExportIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.htmlExportIcon.Location = new System.Drawing.Point(0, 44);
            this.htmlExportIcon.Name = "htmlExportIcon";
            this.htmlExportIcon.Size = new System.Drawing.Size(55, 56);
            this.htmlExportIcon.TabIndex = 1;
            this.htmlExportIcon.Text = "📄";
            this.htmlExportIcon.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // htmlExportTitle
            // 
            this.htmlExportTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlExportTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlExportTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.htmlExportTitle.Location = new System.Drawing.Point(0, 12);
            this.htmlExportTitle.Name = "htmlExportTitle";
            this.htmlExportTitle.Size = new System.Drawing.Size(210, 27);
            this.htmlExportTitle.TabIndex = 0;
            this.htmlExportTitle.Text = "EXPORT ORDER HISTORY";
            this.htmlExportTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider
            // 
            this.pnlDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlDivider.Location = new System.Drawing.Point(24, 544);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider.TabIndex = 5;
            // 
            // flpOrderCards
            // 
            this.flpOrderCards.AutoScroll = true;
            this.flpOrderCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.flpOrderCards.Location = new System.Drawing.Point(24, 248);
            this.flpOrderCards.Name = "flpOrderCards";
            this.flpOrderCards.Size = new System.Drawing.Size(832, 284);
            this.flpOrderCards.TabIndex = 4;
            // 
            // lblPreviousOrdersTitle
            // 
            this.lblPreviousOrdersTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblPreviousOrdersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblPreviousOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblPreviousOrdersTitle.Location = new System.Drawing.Point(24, 216);
            this.lblPreviousOrdersTitle.Name = "lblPreviousOrdersTitle";
            this.lblPreviousOrdersTitle.Size = new System.Drawing.Size(832, 28);
            this.lblPreviousOrdersTitle.TabIndex = 3;
            this.lblPreviousOrdersTitle.Text = "PREVIOUS ORDERS";
            this.lblPreviousOrdersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSearch
            // 
            this.pnlSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlSearch.BorderRadius = 10;
            this.pnlSearch.BorderThickness = 1;
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearchOrder);
            this.pnlSearch.Controls.Add(this.lblSearchOrder);
            this.pnlSearch.FillColor = System.Drawing.Color.White;
            this.pnlSearch.Location = new System.Drawing.Point(24, 120);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(832, 84);
            this.pnlSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(748, 36);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(64, 32);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "🔍";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtSearchOrder.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchOrder.DefaultText = "";
            this.txtSearchOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtSearchOrder.Location = new System.Drawing.Point(20, 36);
            this.txtSearchOrder.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.PlaceholderText = "Search Order ID...";
            this.txtSearchOrder.SelectedText = "";
            this.txtSearchOrder.Size = new System.Drawing.Size(720, 32);
            this.txtSearchOrder.TabIndex = 1;
            // 
            // lblSearchOrder
            // 
            this.lblSearchOrder.AutoSize = true;
            this.lblSearchOrder.BackColor = System.Drawing.Color.White;
            this.lblSearchOrder.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearchOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblSearchOrder.Location = new System.Drawing.Point(20, 8);
            this.lblSearchOrder.Name = "lblSearchOrder";
            this.lblSearchOrder.Size = new System.Drawing.Size(110, 23);
            this.lblSearchOrder.TabIndex = 0;
            this.lblSearchOrder.Text = "Search Order";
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
            this.lblFormTitle.Text = "📜 ORDER HISTORY";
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
            // CustomerOrderHistoryForm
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
            this.Name = "CustomerOrderHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Order History";
            this.Load += new System.EventHandler(this.CustomerOrderHistoryForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlExport.ResumeLayout(false);
            this.pnlExport.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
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
        private Guna.UI2.WinForms.Guna2Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchOrder;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchOrder;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private System.Windows.Forms.Label lblPreviousOrdersTitle;
        private System.Windows.Forms.FlowLayoutPanel flpOrderCards;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider;
        private Guna.UI2.WinForms.Guna2Panel pnlExport;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlExportTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlExportIcon;
        private Guna.UI2.WinForms.Guna2Button btnExportPDF;
    }
}
