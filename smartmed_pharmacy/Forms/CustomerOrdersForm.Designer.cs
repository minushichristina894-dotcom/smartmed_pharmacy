namespace smartmed_pharmacy.Forms
{
    partial class CustomerOrdersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerOrdersForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.pnlStatusTracking = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStepDelivered = new System.Windows.Forms.Label();
            this.lblArrow3 = new System.Windows.Forms.Label();
            this.lblStepReady = new System.Windows.Forms.Label();
            this.lblArrow2 = new System.Windows.Forms.Label();
            this.lblStepProcessing = new System.Windows.Forms.Label();
            this.lblArrow1 = new System.Windows.Forms.Label();
            this.lblStepPlaced = new System.Windows.Forms.Label();
            this.lblStatusTrackingTitle = new System.Windows.Forms.Label();
            this.pnlOrderCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnViewDetails = new Guna.UI2.WinForms.Guna2Button();
            this.htmlStatusBadge = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblOrderTotalValue = new System.Windows.Forms.Label();
            this.lblOrderTotalTitle = new System.Windows.Forms.Label();
            this.lblMedicinesList = new System.Windows.Forms.Label();
            this.lblMedicinesTitle = new System.Windows.Forms.Label();
            this.lblOrderDateValue = new System.Windows.Forms.Label();
            this.lblOrderDateTitle = new System.Windows.Forms.Label();
            this.lblOrderIdValue = new System.Windows.Forms.Label();
            this.lblOrderIdTitle = new System.Windows.Forms.Label();
            this.dgvOrders = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblCurrentOrders = new System.Windows.Forms.Label();
            this.pnlSearch = new Guna.UI2.WinForms.Guna2Panel();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchOrder = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSearchOrder = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlStatusTracking.SuspendLayout();
            this.pnlOrderCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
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
            this.btnNavOrders.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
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
            this.picSideLogo.Location = new System.Drawing.Point(145, 9);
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
            this.pnlMain.Controls.Add(this.pnlStatusTracking);
            this.pnlMain.Controls.Add(this.lblStatusTrackingTitle);
            this.pnlMain.Controls.Add(this.pnlOrderCard);
            this.pnlMain.Controls.Add(this.dgvOrders);
            this.pnlMain.Controls.Add(this.lblCurrentOrders);
            this.pnlMain.Controls.Add(this.pnlSearch);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlStatusTracking
            // 
            this.pnlStatusTracking.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlStatusTracking.BorderRadius = 10;
            this.pnlStatusTracking.BorderThickness = 1;
            this.pnlStatusTracking.Controls.Add(this.lblStepDelivered);
            this.pnlStatusTracking.Controls.Add(this.lblArrow3);
            this.pnlStatusTracking.Controls.Add(this.lblStepReady);
            this.pnlStatusTracking.Controls.Add(this.lblArrow2);
            this.pnlStatusTracking.Controls.Add(this.lblStepProcessing);
            this.pnlStatusTracking.Controls.Add(this.lblArrow1);
            this.pnlStatusTracking.Controls.Add(this.lblStepPlaced);
            this.pnlStatusTracking.FillColor = System.Drawing.Color.White;
            this.pnlStatusTracking.Location = new System.Drawing.Point(24, 560);
            this.pnlStatusTracking.Name = "pnlStatusTracking";
            this.pnlStatusTracking.Size = new System.Drawing.Size(832, 220);
            this.pnlStatusTracking.TabIndex = 5;
            // 
            // lblStepDelivered
            // 
            this.lblStepDelivered.BackColor = System.Drawing.Color.White;
            this.lblStepDelivered.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStepDelivered.Location = new System.Drawing.Point(20, 180);
            this.lblStepDelivered.Name = "lblStepDelivered";
            this.lblStepDelivered.Size = new System.Drawing.Size(792, 24);
            this.lblStepDelivered.TabIndex = 7;
            this.lblStepDelivered.Text = "⭕ Delivered";
            this.lblStepDelivered.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblArrow3
            // 
            this.lblArrow3.BackColor = System.Drawing.Color.White;
            this.lblArrow3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblArrow3.Location = new System.Drawing.Point(20, 152);
            this.lblArrow3.Name = "lblArrow3";
            this.lblArrow3.Size = new System.Drawing.Size(792, 24);
            this.lblArrow3.TabIndex = 6;
            this.lblArrow3.Text = "↓";
            this.lblArrow3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStepReady
            // 
            this.lblStepReady.BackColor = System.Drawing.Color.White;
            this.lblStepReady.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStepReady.Location = new System.Drawing.Point(20, 124);
            this.lblStepReady.Name = "lblStepReady";
            this.lblStepReady.Size = new System.Drawing.Size(792, 24);
            this.lblStepReady.TabIndex = 5;
            this.lblStepReady.Text = "⏳ Ready for Pickup";
            this.lblStepReady.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblArrow2
            // 
            this.lblArrow2.BackColor = System.Drawing.Color.White;
            this.lblArrow2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblArrow2.Location = new System.Drawing.Point(20, 96);
            this.lblArrow2.Name = "lblArrow2";
            this.lblArrow2.Size = new System.Drawing.Size(792, 24);
            this.lblArrow2.TabIndex = 4;
            this.lblArrow2.Text = "↓";
            this.lblArrow2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStepProcessing
            // 
            this.lblStepProcessing.BackColor = System.Drawing.Color.White;
            this.lblStepProcessing.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStepProcessing.Location = new System.Drawing.Point(20, 68);
            this.lblStepProcessing.Name = "lblStepProcessing";
            this.lblStepProcessing.Size = new System.Drawing.Size(792, 24);
            this.lblStepProcessing.TabIndex = 3;
            this.lblStepProcessing.Text = "✔ Processing";
            this.lblStepProcessing.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblArrow1
            // 
            this.lblArrow1.BackColor = System.Drawing.Color.White;
            this.lblArrow1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblArrow1.Location = new System.Drawing.Point(20, 40);
            this.lblArrow1.Name = "lblArrow1";
            this.lblArrow1.Size = new System.Drawing.Size(792, 24);
            this.lblArrow1.TabIndex = 2;
            this.lblArrow1.Text = "↓";
            this.lblArrow1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStepPlaced
            // 
            this.lblStepPlaced.BackColor = System.Drawing.Color.White;
            this.lblStepPlaced.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStepPlaced.Location = new System.Drawing.Point(20, 12);
            this.lblStepPlaced.Name = "lblStepPlaced";
            this.lblStepPlaced.Size = new System.Drawing.Size(792, 24);
            this.lblStepPlaced.TabIndex = 1;
            this.lblStepPlaced.Text = "✔ Order Placed";
            this.lblStepPlaced.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusTrackingTitle
            // 
            this.lblStatusTrackingTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblStatusTrackingTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatusTrackingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblStatusTrackingTitle.Location = new System.Drawing.Point(24, 528);
            this.lblStatusTrackingTitle.Name = "lblStatusTrackingTitle";
            this.lblStatusTrackingTitle.Size = new System.Drawing.Size(832, 28);
            this.lblStatusTrackingTitle.TabIndex = 4;
            this.lblStatusTrackingTitle.Text = "ORDER STATUS TRACKING";
            this.lblStatusTrackingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlOrderCard
            // 
            this.pnlOrderCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlOrderCard.BorderRadius = 10;
            this.pnlOrderCard.BorderThickness = 1;
            this.pnlOrderCard.Controls.Add(this.btnViewDetails);
            this.pnlOrderCard.Controls.Add(this.htmlStatusBadge);
            this.pnlOrderCard.Controls.Add(this.lblOrderTotalValue);
            this.pnlOrderCard.Controls.Add(this.lblOrderTotalTitle);
            this.pnlOrderCard.Controls.Add(this.lblMedicinesList);
            this.pnlOrderCard.Controls.Add(this.lblMedicinesTitle);
            this.pnlOrderCard.Controls.Add(this.lblOrderDateValue);
            this.pnlOrderCard.Controls.Add(this.lblOrderDateTitle);
            this.pnlOrderCard.Controls.Add(this.lblOrderIdValue);
            this.pnlOrderCard.Controls.Add(this.lblOrderIdTitle);
            this.pnlOrderCard.FillColor = System.Drawing.Color.White;
            this.pnlOrderCard.Location = new System.Drawing.Point(24, 300);
            this.pnlOrderCard.Name = "pnlOrderCard";
            this.pnlOrderCard.Size = new System.Drawing.Size(832, 220);
            this.pnlOrderCard.TabIndex = 3;
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDetails.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(316, 172);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(200, 36);
            this.btnViewDetails.TabIndex = 9;
            this.btnViewDetails.Text = "VIEW DETAILS";
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // htmlStatusBadge
            // 
            this.htmlStatusBadge.BackColor = System.Drawing.Color.Transparent;
            this.htmlStatusBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.htmlStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.htmlStatusBadge.Location = new System.Drawing.Point(520, 132);
            this.htmlStatusBadge.Name = "htmlStatusBadge";
            this.htmlStatusBadge.Size = new System.Drawing.Size(149, 25);
            this.htmlStatusBadge.TabIndex = 8;
            this.htmlStatusBadge.Text = "Status: 🟡 Pending";
            // 
            // lblOrderTotalValue
            // 
            this.lblOrderTotalValue.AutoSize = true;
            this.lblOrderTotalValue.BackColor = System.Drawing.Color.White;
            this.lblOrderTotalValue.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblOrderTotalValue.Location = new System.Drawing.Point(520, 104);
            this.lblOrderTotalValue.Name = "lblOrderTotalValue";
            this.lblOrderTotalValue.Size = new System.Drawing.Size(126, 25);
            this.lblOrderTotalValue.TabIndex = 7;
            this.lblOrderTotalValue.Text = "Total : Rs.480";
            // 
            // lblOrderTotalTitle
            // 
            this.lblOrderTotalTitle.AutoSize = true;
            this.lblOrderTotalTitle.BackColor = System.Drawing.Color.White;
            this.lblOrderTotalTitle.Location = new System.Drawing.Point(520, 80);
            this.lblOrderTotalTitle.Name = "lblOrderTotalTitle";
            this.lblOrderTotalTitle.Size = new System.Drawing.Size(0, 16);
            this.lblOrderTotalTitle.TabIndex = 6;
            // 
            // lblMedicinesList
            // 
            this.lblMedicinesList.BackColor = System.Drawing.Color.White;
            this.lblMedicinesList.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMedicinesList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblMedicinesList.Location = new System.Drawing.Point(20, 104);
            this.lblMedicinesList.Name = "lblMedicinesList";
            this.lblMedicinesList.Size = new System.Drawing.Size(460, 56);
            this.lblMedicinesList.TabIndex = 5;
            this.lblMedicinesList.Text = "• Panadol\r\n• Vitamin C";
            // 
            // lblMedicinesTitle
            // 
            this.lblMedicinesTitle.AutoSize = true;
            this.lblMedicinesTitle.BackColor = System.Drawing.Color.White;
            this.lblMedicinesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblMedicinesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblMedicinesTitle.Location = new System.Drawing.Point(20, 80);
            this.lblMedicinesTitle.Name = "lblMedicinesTitle";
            this.lblMedicinesTitle.Size = new System.Drawing.Size(91, 23);
            this.lblMedicinesTitle.TabIndex = 4;
            this.lblMedicinesTitle.Text = "Medicines:";
            // 
            // lblOrderDateValue
            // 
            this.lblOrderDateValue.AutoSize = true;
            this.lblOrderDateValue.BackColor = System.Drawing.Color.White;
            this.lblOrderDateValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOrderDateValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblOrderDateValue.Location = new System.Drawing.Point(20, 52);
            this.lblOrderDateValue.Name = "lblOrderDateValue";
            this.lblOrderDateValue.Size = new System.Drawing.Size(146, 23);
            this.lblOrderDateValue.TabIndex = 3;
            this.lblOrderDateValue.Text = "Date : 10/06/2026";
            // 
            // lblOrderDateTitle
            // 
            this.lblOrderDateTitle.AutoSize = true;
            this.lblOrderDateTitle.BackColor = System.Drawing.Color.White;
            this.lblOrderDateTitle.Location = new System.Drawing.Point(20, 52);
            this.lblOrderDateTitle.Name = "lblOrderDateTitle";
            this.lblOrderDateTitle.Size = new System.Drawing.Size(0, 16);
            this.lblOrderDateTitle.TabIndex = 2;
            // 
            // lblOrderIdValue
            // 
            this.lblOrderIdValue.AutoSize = true;
            this.lblOrderIdValue.BackColor = System.Drawing.Color.White;
            this.lblOrderIdValue.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderIdValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblOrderIdValue.Location = new System.Drawing.Point(20, 16);
            this.lblOrderIdValue.Name = "lblOrderIdValue";
            this.lblOrderIdValue.Size = new System.Drawing.Size(150, 25);
            this.lblOrderIdValue.TabIndex = 1;
            this.lblOrderIdValue.Text = "Order ID : #1001";
            // 
            // lblOrderIdTitle
            // 
            this.lblOrderIdTitle.AutoSize = true;
            this.lblOrderIdTitle.BackColor = System.Drawing.Color.White;
            this.lblOrderIdTitle.Location = new System.Drawing.Point(20, 16);
            this.lblOrderIdTitle.Name = "lblOrderIdTitle";
            this.lblOrderIdTitle.Size = new System.Drawing.Size(0, 16);
            this.lblOrderIdTitle.TabIndex = 0;
            // 
            // dgvOrders
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.dgvOrders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrders.ColumnHeadersHeight = 34;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrders.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.dgvOrders.Location = new System.Drawing.Point(24, 196);
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.RowHeadersWidth = 51;
            this.dgvOrders.RowTemplate.Height = 30;
            this.dgvOrders.Size = new System.Drawing.Size(832, 96);
            this.dgvOrders.TabIndex = 2;
            this.dgvOrders.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.dgvOrders.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.dgvOrders.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.dgvOrders.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.dgvOrders.ThemeStyle.HeaderStyle.Height = 34;
            this.dgvOrders.ThemeStyle.ReadOnly = true;
            this.dgvOrders.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dgvOrders.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.dgvOrders.ThemeStyle.RowsStyle.Height = 30;
            this.dgvOrders.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.dgvOrders.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.dgvOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrders_CellContentClick);
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);
            // 
            // lblCurrentOrders
            // 
            this.lblCurrentOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblCurrentOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblCurrentOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblCurrentOrders.Location = new System.Drawing.Point(24, 164);
            this.lblCurrentOrders.Name = "lblCurrentOrders";
            this.lblCurrentOrders.Size = new System.Drawing.Size(832, 28);
            this.lblCurrentOrders.TabIndex = 1;
            this.lblCurrentOrders.Text = "CURRENT ORDERS";
            this.lblCurrentOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.pnlSearch.Location = new System.Drawing.Point(24, 56);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(832, 96);
            this.pnlSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(760, 44);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(52, 32);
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
            this.txtSearchOrder.Location = new System.Drawing.Point(20, 44);
            this.txtSearchOrder.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.PlaceholderText = "Order ID...";
            this.txtSearchOrder.SelectedText = "";
            this.txtSearchOrder.Size = new System.Drawing.Size(728, 32);
            this.txtSearchOrder.TabIndex = 1;
            // 
            // lblSearchOrder
            // 
            this.lblSearchOrder.AutoSize = true;
            this.lblSearchOrder.BackColor = System.Drawing.Color.White;
            this.lblSearchOrder.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearchOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblSearchOrder.Location = new System.Drawing.Point(20, 12);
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
            this.lblFormTitle.Location = new System.Drawing.Point(24, 12);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(832, 36);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "📦 MY ORDERS";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CustomerOrdersForm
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
            this.Name = "CustomerOrdersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - My Orders";
            this.Load += new System.EventHandler(this.CustomerOrdersForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlStatusTracking.ResumeLayout(false);
            this.pnlOrderCard.ResumeLayout(false);
            this.pnlOrderCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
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
        private System.Windows.Forms.Label lblFormTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchOrder;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchOrder;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private System.Windows.Forms.Label lblCurrentOrders;
        private Guna.UI2.WinForms.Guna2DataGridView dgvOrders;
        private Guna.UI2.WinForms.Guna2Panel pnlOrderCard;
        private System.Windows.Forms.Label lblOrderIdTitle;
        private System.Windows.Forms.Label lblOrderIdValue;
        private System.Windows.Forms.Label lblOrderDateTitle;
        private System.Windows.Forms.Label lblOrderDateValue;
        private System.Windows.Forms.Label lblMedicinesTitle;
        private System.Windows.Forms.Label lblMedicinesList;
        private System.Windows.Forms.Label lblOrderTotalTitle;
        private System.Windows.Forms.Label lblOrderTotalValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlStatusBadge;
        private Guna.UI2.WinForms.Guna2Button btnViewDetails;
        private System.Windows.Forms.Label lblStatusTrackingTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlStatusTracking;
        private System.Windows.Forms.Label lblStepPlaced;
        private System.Windows.Forms.Label lblArrow1;
        private System.Windows.Forms.Label lblStepProcessing;
        private System.Windows.Forms.Label lblArrow2;
        private System.Windows.Forms.Label lblStepReady;
        private System.Windows.Forms.Label lblArrow3;
        private System.Windows.Forms.Label lblStepDelivered;
    }
}
