namespace smartmed_pharmacy.Forms
{
    partial class AdminOrderManagementForm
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
            this.pnlDetailsCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnUpdateStatus = new Guna.UI2.WinForms.Guna2Button();
            this.cmbOrderStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblOrderStatusTitle = new System.Windows.Forms.Label();
            this.htmlPaymentStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPaymentTitle = new System.Windows.Forms.Label();
            this.htmlTotalAmount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.htmlMedicines = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblMedicinesTitle = new System.Windows.Forms.Label();
            this.htmlCustomerName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblCustomerTitle = new System.Windows.Forms.Label();
            this.htmlOrderId = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblOrderIdTitle = new System.Windows.Forms.Label();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.pnlDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlActionButtons = new Guna.UI2.WinForms.Guna2Panel();
            this.btnViewOrder = new Guna.UI2.WinForms.Guna2Button();
            this.dgvOrders = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblOrderListTitle = new System.Windows.Forms.Label();
            this.pnlSearch = new Guna.UI2.WinForms.Guna2Panel();
            this.cmbStatusFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblFilterTitle = new System.Windows.Forms.Label();
            this.txtSearchOrder = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlDetailsCard.SuspendLayout();
            this.pnlActionButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.pnlSearch.SuspendLayout();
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
            this.htmlHeaderAdmin.Size = new System.Drawing.Size(113, 27);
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
            this.btnNavSettings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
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
            this.btnNavOrders.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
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
            this.pnlMain.Controls.Add(this.pnlDetailsCard);
            this.pnlMain.Controls.Add(this.lblDetailsTitle);
            this.pnlMain.Controls.Add(this.pnlDivider);
            this.pnlMain.Controls.Add(this.pnlActionButtons);
            this.pnlMain.Controls.Add(this.dgvOrders);
            this.pnlMain.Controls.Add(this.lblOrderListTitle);
            this.pnlMain.Controls.Add(this.pnlSearch);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlDetailsCard
            // 
            this.pnlDetailsCard.Controls.Add(this.btnUpdateStatus);
            this.pnlDetailsCard.Controls.Add(this.cmbOrderStatus);
            this.pnlDetailsCard.Controls.Add(this.lblOrderStatusTitle);
            this.pnlDetailsCard.Controls.Add(this.htmlPaymentStatus);
            this.pnlDetailsCard.Controls.Add(this.lblPaymentTitle);
            this.pnlDetailsCard.Controls.Add(this.htmlTotalAmount);
            this.pnlDetailsCard.Controls.Add(this.lblTotalTitle);
            this.pnlDetailsCard.Controls.Add(this.htmlMedicines);
            this.pnlDetailsCard.Controls.Add(this.lblMedicinesTitle);
            this.pnlDetailsCard.Controls.Add(this.htmlCustomerName);
            this.pnlDetailsCard.Controls.Add(this.lblCustomerTitle);
            this.pnlDetailsCard.Controls.Add(this.htmlOrderId);
            this.pnlDetailsCard.Controls.Add(this.lblOrderIdTitle);
            this.pnlDetailsCard.FillColor = System.Drawing.Color.White;
            this.pnlDetailsCard.Location = new System.Drawing.Point(24, 448);
            this.pnlDetailsCard.Name = "pnlDetailsCard";
            this.pnlDetailsCard.Size = new System.Drawing.Size(832, 248);
            this.pnlDetailsCard.TabIndex = 7;
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateStatus.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.btnUpdateStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(580, 196);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(220, 40);
            this.btnUpdateStatus.TabIndex = 12;
            this.btnUpdateStatus.Text = "UPDATE STATUS";
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // cmbOrderStatus
            // 
            this.cmbOrderStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbOrderStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbOrderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.cmbOrderStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOrderStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.cmbOrderStatus.ItemHeight = 30;
            this.cmbOrderStatus.Location = new System.Drawing.Point(420, 196);
            this.cmbOrderStatus.Name = "cmbOrderStatus";
            this.cmbOrderStatus.Size = new System.Drawing.Size(140, 36);
            this.cmbOrderStatus.TabIndex = 11;
            // 
            // lblOrderStatusTitle
            // 
            this.lblOrderStatusTitle.AutoSize = true;
            this.lblOrderStatusTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOrderStatusTitle.Location = new System.Drawing.Point(420, 172);
            this.lblOrderStatusTitle.Name = "lblOrderStatusTitle";
            this.lblOrderStatusTitle.Size = new System.Drawing.Size(99, 21);
            this.lblOrderStatusTitle.TabIndex = 10;
            this.lblOrderStatusTitle.Text = "Order Status";
            // 
            // htmlPaymentStatus
            // 
            this.htmlPaymentStatus.BackColor = System.Drawing.Color.Transparent;
            this.htmlPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlPaymentStatus.Location = new System.Drawing.Point(420, 132);
            this.htmlPaymentStatus.Name = "htmlPaymentStatus";
            this.htmlPaymentStatus.Size = new System.Drawing.Size(380, 28);
            this.htmlPaymentStatus.TabIndex = 9;
            this.htmlPaymentStatus.Text = "";
            // 
            // lblPaymentTitle
            // 
            this.lblPaymentTitle.AutoSize = true;
            this.lblPaymentTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentTitle.Location = new System.Drawing.Point(420, 108);
            this.lblPaymentTitle.Name = "lblPaymentTitle";
            this.lblPaymentTitle.Size = new System.Drawing.Size(127, 21);
            this.lblPaymentTitle.TabIndex = 8;
            this.lblPaymentTitle.Text = "Payment Status";
            // 
            // htmlTotalAmount
            // 
            this.htmlTotalAmount.BackColor = System.Drawing.Color.Transparent;
            this.htmlTotalAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlTotalAmount.Location = new System.Drawing.Point(420, 68);
            this.htmlTotalAmount.Name = "htmlTotalAmount";
            this.htmlTotalAmount.Size = new System.Drawing.Size(200, 28);
            this.htmlTotalAmount.TabIndex = 7;
            this.htmlTotalAmount.Text = "";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.Location = new System.Drawing.Point(420, 44);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(109, 21);
            this.lblTotalTitle.TabIndex = 6;
            this.lblTotalTitle.Text = "Total Amount";
            // 
            // htmlMedicines
            // 
            this.htmlMedicines.BackColor = System.Drawing.Color.Transparent;
            this.htmlMedicines.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlMedicines.Location = new System.Drawing.Point(16, 108);
            this.htmlMedicines.Name = "htmlMedicines";
            this.htmlMedicines.Size = new System.Drawing.Size(380, 120);
            this.htmlMedicines.TabIndex = 5;
            this.htmlMedicines.Text = "";
            // 
            // lblMedicinesTitle
            // 
            this.lblMedicinesTitle.AutoSize = true;
            this.lblMedicinesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMedicinesTitle.Location = new System.Drawing.Point(16, 84);
            this.lblMedicinesTitle.Name = "lblMedicinesTitle";
            this.lblMedicinesTitle.Size = new System.Drawing.Size(83, 21);
            this.lblMedicinesTitle.TabIndex = 4;
            this.lblMedicinesTitle.Text = "Medicines";
            // 
            // htmlCustomerName
            // 
            this.htmlCustomerName.BackColor = System.Drawing.Color.Transparent;
            this.htmlCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlCustomerName.Location = new System.Drawing.Point(16, 68);
            this.htmlCustomerName.Name = "htmlCustomerName";
            this.htmlCustomerName.Size = new System.Drawing.Size(380, 28);
            this.htmlCustomerName.TabIndex = 3;
            this.htmlCustomerName.Text = "";
            // 
            // lblCustomerTitle
            // 
            this.lblCustomerTitle.AutoSize = true;
            this.lblCustomerTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerTitle.Location = new System.Drawing.Point(16, 44);
            this.lblCustomerTitle.Name = "lblCustomerTitle";
            this.lblCustomerTitle.Size = new System.Drawing.Size(128, 21);
            this.lblCustomerTitle.TabIndex = 2;
            this.lblCustomerTitle.Text = "Customer Name";
            // 
            // htmlOrderId
            // 
            this.htmlOrderId.BackColor = System.Drawing.Color.Transparent;
            this.htmlOrderId.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.htmlOrderId.Location = new System.Drawing.Point(16, 28);
            this.htmlOrderId.Name = "htmlOrderId";
            this.htmlOrderId.Size = new System.Drawing.Size(200, 28);
            this.htmlOrderId.TabIndex = 1;
            this.htmlOrderId.Text = "";
            // 
            // lblOrderIdTitle
            // 
            this.lblOrderIdTitle.AutoSize = true;
            this.lblOrderIdTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOrderIdTitle.Location = new System.Drawing.Point(16, 8);
            this.lblOrderIdTitle.Name = "lblOrderIdTitle";
            this.lblOrderIdTitle.Size = new System.Drawing.Size(70, 21);
            this.lblOrderIdTitle.TabIndex = 0;
            this.lblOrderIdTitle.Text = "Order ID";
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblDetailsTitle.Location = new System.Drawing.Point(24, 420);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(147, 25);
            this.lblDetailsTitle.TabIndex = 6;
            this.lblDetailsTitle.Text = "ORDER DETAILS";
            // 
            // pnlDivider
            // 
            this.pnlDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider.Location = new System.Drawing.Point(24, 408);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider.TabIndex = 5;
            // 
            // pnlActionButtons
            // 
            this.pnlActionButtons.Controls.Add(this.btnViewOrder);
            this.pnlActionButtons.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.pnlActionButtons.Location = new System.Drawing.Point(24, 356);
            this.pnlActionButtons.Name = "pnlActionButtons";
            this.pnlActionButtons.Size = new System.Drawing.Size(832, 44);
            this.pnlActionButtons.TabIndex = 4;
            // 
            // btnViewOrder
            // 
            this.btnViewOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewOrder.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.btnViewOrder.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewOrder.ForeColor = System.Drawing.Color.White;
            this.btnViewOrder.Location = new System.Drawing.Point(316, 2);
            this.btnViewOrder.Name = "btnViewOrder";
            this.btnViewOrder.Size = new System.Drawing.Size(200, 40);
            this.btnViewOrder.TabIndex = 0;
            this.btnViewOrder.Text = "VIEW ORDER";
            this.btnViewOrder.Click += new System.EventHandler(this.btnViewOrder_Click);
            // 
            // dgvOrders
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.ColumnHeadersHeight = 34;
            this.dgvOrders.Location = new System.Drawing.Point(24, 200);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.RowTemplate.Height = 28;
            this.dgvOrders.Size = new System.Drawing.Size(832, 148);
            this.dgvOrders.TabIndex = 3;
            this.dgvOrders.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.dgvOrders.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvOrders.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.dgvOrders.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.dgvOrders.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);
            // 
            // lblOrderListTitle
            // 
            this.lblOrderListTitle.AutoSize = true;
            this.lblOrderListTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblOrderListTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblOrderListTitle.Location = new System.Drawing.Point(24, 172);
            this.lblOrderListTitle.Name = "lblOrderListTitle";
            this.lblOrderListTitle.Size = new System.Drawing.Size(115, 25);
            this.lblOrderListTitle.TabIndex = 2;
            this.lblOrderListTitle.Text = "ORDER LIST";
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.cmbStatusFilter);
            this.pnlSearch.Controls.Add(this.lblFilterTitle);
            this.pnlSearch.Controls.Add(this.txtSearchOrder);
            this.pnlSearch.Controls.Add(this.lblSearchTitle);
            this.pnlSearch.FillColor = System.Drawing.Color.White;
            this.pnlSearch.Location = new System.Drawing.Point(24, 72);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(832, 88);
            this.pnlSearch.TabIndex = 1;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.BackColor = System.Drawing.Color.Transparent;
            this.cmbStatusFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.cmbStatusFilter.ItemHeight = 30;
            this.cmbStatusFilter.Location = new System.Drawing.Point(676, 40);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(140, 36);
            this.cmbStatusFilter.TabIndex = 3;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged);
            // 
            // lblFilterTitle
            // 
            this.lblFilterTitle.AutoSize = true;
            this.lblFilterTitle.BackColor = System.Drawing.Color.White;
            this.lblFilterTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblFilterTitle.Location = new System.Drawing.Point(676, 12);
            this.lblFilterTitle.Name = "lblFilterTitle";
            this.lblFilterTitle.Size = new System.Drawing.Size(108, 23);
            this.lblFilterTitle.TabIndex = 2;
            this.lblFilterTitle.Text = "Status Filter";
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchOrder.DefaultText = "";
            this.txtSearchOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchOrder.Location = new System.Drawing.Point(16, 40);
            this.txtSearchOrder.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.PlaceholderText = "Order ID / Customer Name";
            this.txtSearchOrder.SelectedText = "";
            this.txtSearchOrder.Size = new System.Drawing.Size(640, 36);
            this.txtSearchOrder.TabIndex = 1;
            this.txtSearchOrder.TextChanged += new System.EventHandler(this.txtSearchOrder_TextChanged);
            // 
            // lblSearchTitle
            // 
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.BackColor = System.Drawing.Color.White;
            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblSearchTitle.Location = new System.Drawing.Point(16, 12);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Size = new System.Drawing.Size(152, 23);
            this.lblSearchTitle.TabIndex = 0;
            this.lblSearchTitle.Text = "🔍 Search Order";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 24);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(832, 36);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "📦 ORDER MANAGEMENT";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AdminOrderManagementForm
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
            this.Name = "AdminOrderManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Order Management";
            this.Load += new System.EventHandler(this.AdminOrderManagementForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlDetailsCard.ResumeLayout(false);
            this.pnlDetailsCard.PerformLayout();
            this.pnlActionButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderAdmin;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSideNav;
        private System.Windows.Forms.PictureBox picSideLogo;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideBrand;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideSub;
        private Guna.UI2.WinForms.Guna2Panel pnlSideDivider;
        private Guna.UI2.WinForms.Guna2Button btnNavDashboard;
        private Guna.UI2.WinForms.Guna2Button btnNavMedicines;
        private Guna.UI2.WinForms.Guna2Button btnNavCustomers;
        private Guna.UI2.WinForms.Guna2Button btnNavOrders;
        private Guna.UI2.WinForms.Guna2Button btnNavReports;
        private Guna.UI2.WinForms.Guna2Button btnNavSettings;
        private Guna.UI2.WinForms.Guna2Button btnNavLogout;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private System.Windows.Forms.Label lblFormTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchOrder;
        private System.Windows.Forms.Label lblFilterTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label lblOrderListTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvOrders;
        private Guna.UI2.WinForms.Guna2Panel pnlActionButtons;
        private Guna.UI2.WinForms.Guna2Button btnViewOrder;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider;
        private System.Windows.Forms.Label lblDetailsTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlDetailsCard;
        private System.Windows.Forms.Label lblOrderIdTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlOrderId;
        private System.Windows.Forms.Label lblCustomerTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCustomerName;
        private System.Windows.Forms.Label lblMedicinesTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlMedicines;
        private System.Windows.Forms.Label lblTotalTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlTotalAmount;
        private System.Windows.Forms.Label lblPaymentTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlPaymentStatus;
        private System.Windows.Forms.Label lblOrderStatusTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cmbOrderStatus;
        private Guna.UI2.WinForms.Guna2Button btnUpdateStatus;
    }
}
