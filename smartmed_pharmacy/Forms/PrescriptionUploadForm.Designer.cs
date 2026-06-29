namespace smartmed_pharmacy.Forms
{
    partial class PrescriptionUploadForm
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
            this.pnlPreviousUploads = new Guna.UI2.WinForms.Guna2Panel();
            this.lstPreviousUploads = new System.Windows.Forms.ListBox();
            this.lblPreviousUploadsTitle = new System.Windows.Forms.Label();
            this.pnlUploadCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnSubmitPrescription = new Guna.UI2.WinForms.Guna2Button();
            this.txtRequiredMedicine = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblRequiredMedicine = new System.Windows.Forms.Label();
            this.txtPrescriptionNote = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPrescriptionNote = new System.Windows.Forms.Label();
            this.txtDoctorName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.btnChooseImage = new Guna.UI2.WinForms.Guna2Button();
            this.pnlImagePreview = new Guna.UI2.WinForms.Guna2Panel();
            this.picPrescription = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblNoImage = new System.Windows.Forms.Label();
            this.lblUploadSectionTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlPreviousUploads.SuspendLayout();
            this.pnlUploadCard.SuspendLayout();
            this.pnlImagePreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPrescription)).BeginInit();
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
            this.pnlHeader.Size = new System.Drawing.Size(1104, 52);
            this.pnlHeader.TabIndex = 0;
            // 
            // htmlHeaderCustomer
            // 
            this.htmlHeaderCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.htmlHeaderCustomer.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderCustomer.ForeColor = System.Drawing.Color.White;
            this.htmlHeaderCustomer.Location = new System.Drawing.Point(904, 14);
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
            this.pnlSideNav.Size = new System.Drawing.Size(220, 764);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavLogout.ForeColor = System.Drawing.Color.White;
            this.btnNavLogout.Location = new System.Drawing.Point(12, 710);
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
            this.btnNavPrescription.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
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
            this.picSideLogo.Location = new System.Drawing.Point(140, 9);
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
            this.pnlMain.Controls.Add(this.pnlPreviousUploads);
            this.pnlMain.Controls.Add(this.pnlUploadCard);
            this.pnlMain.Controls.Add(this.lblUploadSectionTitle);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Controls.Add(this.btnBackToDashboard);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(884, 764);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlPreviousUploads
            // 
            this.pnlPreviousUploads.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlPreviousUploads.BorderRadius = 10;
            this.pnlPreviousUploads.BorderThickness = 1;
            this.pnlPreviousUploads.Controls.Add(this.lstPreviousUploads);
            this.pnlPreviousUploads.Controls.Add(this.lblPreviousUploadsTitle);
            this.pnlPreviousUploads.FillColor = System.Drawing.Color.White;
            this.pnlPreviousUploads.Location = new System.Drawing.Point(24, 620);
            this.pnlPreviousUploads.Name = "pnlPreviousUploads";
            this.pnlPreviousUploads.Size = new System.Drawing.Size(832, 120);
            this.pnlPreviousUploads.TabIndex = 4;
            // 
            // lstPreviousUploads
            // 
            this.lstPreviousUploads.FormattingEnabled = true;
            this.lstPreviousUploads.ItemHeight = 16;
            this.lstPreviousUploads.Location = new System.Drawing.Point(20, 44);
            this.lstPreviousUploads.Name = "lstPreviousUploads";
            this.lstPreviousUploads.Size = new System.Drawing.Size(792, 68);
            this.lstPreviousUploads.TabIndex = 1;
            // 
            // lblPreviousUploadsTitle
            // 
            this.lblPreviousUploadsTitle.BackColor = System.Drawing.Color.White;
            this.lblPreviousUploadsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblPreviousUploadsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblPreviousUploadsTitle.Location = new System.Drawing.Point(0, 8);
            this.lblPreviousUploadsTitle.Name = "lblPreviousUploadsTitle";
            this.lblPreviousUploadsTitle.Size = new System.Drawing.Size(832, 28);
            this.lblPreviousUploadsTitle.TabIndex = 0;
            this.lblPreviousUploadsTitle.Text = "Previous Uploads";
            this.lblPreviousUploadsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlUploadCard
            // 
            this.pnlUploadCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlUploadCard.BorderRadius = 10;
            this.pnlUploadCard.BorderThickness = 1;
            this.pnlUploadCard.Controls.Add(this.btnSubmitPrescription);
            this.pnlUploadCard.Controls.Add(this.txtRequiredMedicine);
            this.pnlUploadCard.Controls.Add(this.lblRequiredMedicine);
            this.pnlUploadCard.Controls.Add(this.txtPrescriptionNote);
            this.pnlUploadCard.Controls.Add(this.lblPrescriptionNote);
            this.pnlUploadCard.Controls.Add(this.txtDoctorName);
            this.pnlUploadCard.Controls.Add(this.lblDoctorName);
            this.pnlUploadCard.Controls.Add(this.btnChooseImage);
            this.pnlUploadCard.Controls.Add(this.pnlImagePreview);
            this.pnlUploadCard.FillColor = System.Drawing.Color.White;
            this.pnlUploadCard.Location = new System.Drawing.Point(24, 152);
            this.pnlUploadCard.Name = "pnlUploadCard";
            this.pnlUploadCard.Size = new System.Drawing.Size(832, 456);
            this.pnlUploadCard.TabIndex = 3;
            // 
            // btnSubmitPrescription
            // 
            this.btnSubmitPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitPrescription.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnSubmitPrescription.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSubmitPrescription.ForeColor = System.Drawing.Color.White;
            this.btnSubmitPrescription.Location = new System.Drawing.Point(296, 404);
            this.btnSubmitPrescription.Name = "btnSubmitPrescription";
            this.btnSubmitPrescription.Size = new System.Drawing.Size(240, 42);
            this.btnSubmitPrescription.TabIndex = 8;
            this.btnSubmitPrescription.Text = "SUBMIT PRESCRIPTION";
            this.btnSubmitPrescription.Click += new System.EventHandler(this.btnSubmitPrescription_Click);
            // 
            // txtRequiredMedicine
            // 
            this.txtRequiredMedicine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtRequiredMedicine.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRequiredMedicine.DefaultText = "";
            this.txtRequiredMedicine.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRequiredMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtRequiredMedicine.Location = new System.Drawing.Point(20, 360);
            this.txtRequiredMedicine.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtRequiredMedicine.Name = "txtRequiredMedicine";
            this.txtRequiredMedicine.PlaceholderText = "Enter medicine name";
            this.txtRequiredMedicine.SelectedText = "";
            this.txtRequiredMedicine.Size = new System.Drawing.Size(792, 32);
            this.txtRequiredMedicine.TabIndex = 7;
            // 
            // lblRequiredMedicine
            // 
            this.lblRequiredMedicine.AutoSize = true;
            this.lblRequiredMedicine.BackColor = System.Drawing.Color.White;
            this.lblRequiredMedicine.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblRequiredMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblRequiredMedicine.Location = new System.Drawing.Point(20, 332);
            this.lblRequiredMedicine.Name = "lblRequiredMedicine";
            this.lblRequiredMedicine.Size = new System.Drawing.Size(154, 23);
            this.lblRequiredMedicine.TabIndex = 6;
            this.lblRequiredMedicine.Text = "Medicine Required";
            // 
            // txtPrescriptionNote
            // 
            this.txtPrescriptionNote.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtPrescriptionNote.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrescriptionNote.DefaultText = "";
            this.txtPrescriptionNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrescriptionNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtPrescriptionNote.Location = new System.Drawing.Point(20, 288);
            this.txtPrescriptionNote.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtPrescriptionNote.Name = "txtPrescriptionNote";
            this.txtPrescriptionNote.PlaceholderText = "Enter prescription note";
            this.txtPrescriptionNote.SelectedText = "";
            this.txtPrescriptionNote.Size = new System.Drawing.Size(792, 32);
            this.txtPrescriptionNote.TabIndex = 5;
            // 
            // lblPrescriptionNote
            // 
            this.lblPrescriptionNote.AutoSize = true;
            this.lblPrescriptionNote.BackColor = System.Drawing.Color.White;
            this.lblPrescriptionNote.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrescriptionNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblPrescriptionNote.Location = new System.Drawing.Point(20, 260);
            this.lblPrescriptionNote.Name = "lblPrescriptionNote";
            this.lblPrescriptionNote.Size = new System.Drawing.Size(143, 23);
            this.lblPrescriptionNote.TabIndex = 4;
            this.lblPrescriptionNote.Text = "Prescription Note";
            // 
            // txtDoctorName
            // 
            this.txtDoctorName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtDoctorName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDoctorName.DefaultText = "";
            this.txtDoctorName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDoctorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtDoctorName.Location = new System.Drawing.Point(20, 216);
            this.txtDoctorName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtDoctorName.Name = "txtDoctorName";
            this.txtDoctorName.PlaceholderText = "Enter doctor name";
            this.txtDoctorName.SelectedText = "";
            this.txtDoctorName.Size = new System.Drawing.Size(792, 32);
            this.txtDoctorName.TabIndex = 3;
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.BackColor = System.Drawing.Color.White;
            this.lblDoctorName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoctorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblDoctorName.Location = new System.Drawing.Point(20, 188);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(113, 23);
            this.lblDoctorName.TabIndex = 2;
            this.lblDoctorName.Text = "Doctor Name";
            // 
            // btnChooseImage
            // 
            this.btnChooseImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChooseImage.FillColor = System.Drawing.Color.White;
            this.btnChooseImage.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnChooseImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnChooseImage.Location = new System.Drawing.Point(316, 140);
            this.btnChooseImage.Name = "btnChooseImage";
            this.btnChooseImage.Size = new System.Drawing.Size(200, 36);
            this.btnChooseImage.TabIndex = 1;
            this.btnChooseImage.Text = "CHOOSE IMAGE";
            this.btnChooseImage.Click += new System.EventHandler(this.btnChooseImage_Click);
            // 
            // pnlImagePreview
            // 
            this.pnlImagePreview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlImagePreview.BorderRadius = 10;
            this.pnlImagePreview.BorderThickness = 1;
            this.pnlImagePreview.Controls.Add(this.picPrescription);
            this.pnlImagePreview.Controls.Add(this.lblNoImage);
            this.pnlImagePreview.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlImagePreview.Location = new System.Drawing.Point(216, 16);
            this.pnlImagePreview.Name = "pnlImagePreview";
            this.pnlImagePreview.Size = new System.Drawing.Size(400, 116);
            this.pnlImagePreview.TabIndex = 0;
            // 
            // picPrescription
            // 
            this.picPrescription.BackColor = System.Drawing.Color.Transparent;
            this.picPrescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPrescription.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.picPrescription.ImageRotate = 0F;
            this.picPrescription.Location = new System.Drawing.Point(0, 0);
            this.picPrescription.Name = "picPrescription";
            this.picPrescription.Size = new System.Drawing.Size(400, 116);
            this.picPrescription.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPrescription.TabIndex = 1;
            this.picPrescription.TabStop = false;
            // 
            // lblNoImage
            // 
            this.lblNoImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblNoImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNoImage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNoImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(120)))), ((int)(((byte)(100)))));
            this.lblNoImage.Location = new System.Drawing.Point(0, 0);
            this.lblNoImage.Name = "lblNoImage";
            this.lblNoImage.Size = new System.Drawing.Size(400, 116);
            this.lblNoImage.TabIndex = 0;
            this.lblNoImage.Text = "📷 IMAGE PREVIEW\r\n\r\nNo Image Selected";
            this.lblNoImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUploadSectionTitle
            // 
            this.lblUploadSectionTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblUploadSectionTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblUploadSectionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblUploadSectionTitle.Location = new System.Drawing.Point(24, 120);
            this.lblUploadSectionTitle.Name = "lblUploadSectionTitle";
            this.lblUploadSectionTitle.Size = new System.Drawing.Size(832, 28);
            this.lblUploadSectionTitle.TabIndex = 2;
            this.lblUploadSectionTitle.Text = "Upload Doctor Prescription";
            this.lblUploadSectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 36);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(832, 76);
            this.lblFormTitle.TabIndex = 1;
            this.lblFormTitle.Text = "📄 PRESCRIPTION\r\nUPLOAD";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBackToDashboard
            // 
            this.btnBackToDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToDashboard.FillColor = System.Drawing.Color.White;
            this.btnBackToDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnBackToDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnBackToDashboard.Location = new System.Drawing.Point(656, 6);
            this.btnBackToDashboard.Name = "btnBackToDashboard";
            this.btnBackToDashboard.Size = new System.Drawing.Size(180, 34);
            this.btnBackToDashboard.TabIndex = 0;
            this.btnBackToDashboard.Text = "← Back Dashboard";
            this.btnBackToDashboard.Click += new System.EventHandler(this.btnBackToDashboard_Click);
            // 
            // PrescriptionUploadForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1104, 816);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PrescriptionUploadForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Prescription Upload";
            this.Load += new System.EventHandler(this.PrescriptionUploadForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlPreviousUploads.ResumeLayout(false);
            this.pnlUploadCard.ResumeLayout(false);
            this.pnlUploadCard.PerformLayout();
            this.pnlImagePreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPrescription)).EndInit();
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
        private System.Windows.Forms.Label lblUploadSectionTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlUploadCard;
        private Guna.UI2.WinForms.Guna2Panel pnlImagePreview;
        private System.Windows.Forms.Label lblNoImage;
        private Guna.UI2.WinForms.Guna2PictureBox picPrescription;
        private Guna.UI2.WinForms.Guna2Button btnChooseImage;
        private System.Windows.Forms.Label lblDoctorName;
        private Guna.UI2.WinForms.Guna2TextBox txtDoctorName;
        private System.Windows.Forms.Label lblPrescriptionNote;
        private Guna.UI2.WinForms.Guna2TextBox txtPrescriptionNote;
        private System.Windows.Forms.Label lblRequiredMedicine;
        private Guna.UI2.WinForms.Guna2TextBox txtRequiredMedicine;
        private Guna.UI2.WinForms.Guna2Button btnSubmitPrescription;
        private Guna.UI2.WinForms.Guna2Panel pnlPreviousUploads;
        private System.Windows.Forms.Label lblPreviousUploadsTitle;
        private System.Windows.Forms.ListBox lstPreviousUploads;
    }
}
