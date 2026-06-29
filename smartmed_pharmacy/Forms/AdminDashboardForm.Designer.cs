namespace smartmed_pharmacy.Forms
{
    partial class AdminDashboardForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboardForm));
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
            this.dgvRecentOrders = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblRecentOrdersTitle = new System.Windows.Forms.Label();
            this.pnlDivider4 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlOrderStatus = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlStatusDelivered = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlStatusReady = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlStatusPending = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblOrderStatusTitle = new System.Windows.Forms.Label();
            this.pnlDivider3 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlSalesPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlBarLegend = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlBarPercent4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlBar4 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlBarLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlBarPercent3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlBar3 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlBarLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlBarPercent2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlBar2 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlBarLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlBarPercent1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlBar1 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlBarLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblMedicineSalesTitle = new System.Windows.Forms.Label();
            this.chartCategorySales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblSalesAnalysis = new System.Windows.Forms.Label();
            this.pnlDivider2 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlCustomersCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlCustomersValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlCustomersTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlActiveOrdersCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlActiveOrdersValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlActiveOrdersTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlMedicineStockCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlMedicineStockValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlMedicineStockTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlTotalSalesCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlTotalSalesValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlTotalSalesTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblQuickStats = new System.Windows.Forms.Label();
            this.pnlDivider1 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).BeginInit();
            this.pnlOrderStatus.SuspendLayout();
            this.pnlSalesPanel.SuspendLayout();
            this.pnlBarLegend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartCategorySales)).BeginInit();
            this.pnlCustomersCard.SuspendLayout();
            this.pnlActiveOrdersCard.SuspendLayout();
            this.pnlMedicineStockCard.SuspendLayout();
            this.pnlTotalSalesCard.SuspendLayout();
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
            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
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
            this.pnlMain.Controls.Add(this.dgvRecentOrders);
            this.pnlMain.Controls.Add(this.lblRecentOrdersTitle);
            this.pnlMain.Controls.Add(this.pnlDivider4);
            this.pnlMain.Controls.Add(this.pnlOrderStatus);
            this.pnlMain.Controls.Add(this.lblOrderStatusTitle);
            this.pnlMain.Controls.Add(this.pnlDivider3);
            this.pnlMain.Controls.Add(this.pnlSalesPanel);
            this.pnlMain.Controls.Add(this.lblSalesAnalysis);
            this.pnlMain.Controls.Add(this.pnlDivider2);
            this.pnlMain.Controls.Add(this.pnlCustomersCard);
            this.pnlMain.Controls.Add(this.pnlActiveOrdersCard);
            this.pnlMain.Controls.Add(this.pnlMedicineStockCard);
            this.pnlMain.Controls.Add(this.pnlTotalSalesCard);
            this.pnlMain.Controls.Add(this.lblQuickStats);
            this.pnlMain.Controls.Add(this.pnlDivider1);
            this.pnlMain.Controls.Add(this.htmlWelcome);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // dgvRecentOrders
            // 
            this.dgvRecentOrders.AllowUserToAddRows = false;
            this.dgvRecentOrders.AllowUserToDeleteRows = false;
            this.dgvRecentOrders.AllowUserToResizeRows = false;
            this.dgvRecentOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentOrders.ColumnHeadersHeight = 34;
            this.dgvRecentOrders.Location = new System.Drawing.Point(24, 920);
            this.dgvRecentOrders.Name = "dgvRecentOrders";
            this.dgvRecentOrders.ReadOnly = true;
            this.dgvRecentOrders.RowHeadersVisible = false;
            this.dgvRecentOrders.RowHeadersWidth = 51;
            this.dgvRecentOrders.RowTemplate.Height = 30;
            this.dgvRecentOrders.Size = new System.Drawing.Size(832, 120);
            this.dgvRecentOrders.TabIndex = 16;
            this.dgvRecentOrders.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.dgvRecentOrders.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvRecentOrders.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvRecentOrders.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvRecentOrders.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvRecentOrders.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.dgvRecentOrders.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.dgvRecentOrders.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRecentOrders.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.dgvRecentOrders.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRecentOrders.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecentOrders.ThemeStyle.HeaderStyle.Height = 34;
            this.dgvRecentOrders.ThemeStyle.ReadOnly = true;
            this.dgvRecentOrders.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRecentOrders.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRecentOrders.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvRecentOrders.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.dgvRecentOrders.ThemeStyle.RowsStyle.Height = 30;
            this.dgvRecentOrders.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.dgvRecentOrders.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            // 
            // lblRecentOrdersTitle
            // 
            this.lblRecentOrdersTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblRecentOrdersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecentOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblRecentOrdersTitle.Location = new System.Drawing.Point(24, 884);
            this.lblRecentOrdersTitle.Name = "lblRecentOrdersTitle";
            this.lblRecentOrdersTitle.Size = new System.Drawing.Size(832, 28);
            this.lblRecentOrdersTitle.TabIndex = 15;
            this.lblRecentOrdersTitle.Text = "RECENT ORDERS";
            this.lblRecentOrdersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider4
            // 
            this.pnlDivider4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider4.Location = new System.Drawing.Point(24, 868);
            this.pnlDivider4.Name = "pnlDivider4";
            this.pnlDivider4.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider4.TabIndex = 14;
            // 
            // pnlOrderStatus
            // 
            this.pnlOrderStatus.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.pnlOrderStatus.BorderRadius = 10;
            this.pnlOrderStatus.BorderThickness = 1;
            this.pnlOrderStatus.Controls.Add(this.htmlStatusDelivered);
            this.pnlOrderStatus.Controls.Add(this.htmlStatusReady);
            this.pnlOrderStatus.Controls.Add(this.htmlStatusPending);
            this.pnlOrderStatus.FillColor = System.Drawing.Color.White;
            this.pnlOrderStatus.Location = new System.Drawing.Point(24, 748);
            this.pnlOrderStatus.Name = "pnlOrderStatus";
            this.pnlOrderStatus.Size = new System.Drawing.Size(832, 108);
            this.pnlOrderStatus.TabIndex = 13;
            // 
            // htmlStatusDelivered
            // 
            this.htmlStatusDelivered.BackColor = System.Drawing.Color.Transparent;
            this.htmlStatusDelivered.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.htmlStatusDelivered.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlStatusDelivered.Location = new System.Drawing.Point(24, 72);
            this.htmlStatusDelivered.Name = "htmlStatusDelivered";
            this.htmlStatusDelivered.Size = new System.Drawing.Size(784, 24);
            this.htmlStatusDelivered.TabIndex = 2;
            this.htmlStatusDelivered.Text = "Delivered        🟢 25";
            // 
            // htmlStatusReady
            // 
            this.htmlStatusReady.BackColor = System.Drawing.Color.Transparent;
            this.htmlStatusReady.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.htmlStatusReady.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlStatusReady.Location = new System.Drawing.Point(24, 44);
            this.htmlStatusReady.Name = "htmlStatusReady";
            this.htmlStatusReady.Size = new System.Drawing.Size(784, 24);
            this.htmlStatusReady.TabIndex = 1;
            this.htmlStatusReady.Text = "Ready Pickup     🔵 30";
            // 
            // htmlStatusPending
            // 
            this.htmlStatusPending.BackColor = System.Drawing.Color.Transparent;
            this.htmlStatusPending.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.htmlStatusPending.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlStatusPending.Location = new System.Drawing.Point(24, 16);
            this.htmlStatusPending.Name = "htmlStatusPending";
            this.htmlStatusPending.Size = new System.Drawing.Size(784, 24);
            this.htmlStatusPending.TabIndex = 0;
            this.htmlStatusPending.Text = "Pending          🟡 20";
            // 
            // lblOrderStatusTitle
            // 
            this.lblOrderStatusTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblOrderStatusTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderStatusTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblOrderStatusTitle.Location = new System.Drawing.Point(24, 712);
            this.lblOrderStatusTitle.Name = "lblOrderStatusTitle";
            this.lblOrderStatusTitle.Size = new System.Drawing.Size(832, 28);
            this.lblOrderStatusTitle.TabIndex = 12;
            this.lblOrderStatusTitle.Text = "ORDER STATUS";
            this.lblOrderStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider3
            // 
            this.pnlDivider3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider3.Location = new System.Drawing.Point(24, 696);
            this.pnlDivider3.Name = "pnlDivider3";
            this.pnlDivider3.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider3.TabIndex = 11;
            // 
            // pnlSalesPanel
            // 
            this.pnlSalesPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.pnlSalesPanel.BorderRadius = 10;
            this.pnlSalesPanel.BorderThickness = 1;
            this.pnlSalesPanel.Controls.Add(this.pnlBarLegend);
            this.pnlSalesPanel.Controls.Add(this.chartCategorySales);
            this.pnlSalesPanel.FillColor = System.Drawing.Color.White;
            this.pnlSalesPanel.Location = new System.Drawing.Point(24, 392);
            this.pnlSalesPanel.Name = "pnlSalesPanel";
            this.pnlSalesPanel.Size = new System.Drawing.Size(832, 292);
            this.pnlSalesPanel.TabIndex = 10;
            // 
            // pnlBarLegend
            // 
            this.pnlBarLegend.Controls.Add(this.htmlBarPercent4);
            this.pnlBarLegend.Controls.Add(this.pnlBar4);
            this.pnlBarLegend.Controls.Add(this.htmlBarLabel4);
            this.pnlBarLegend.Controls.Add(this.htmlBarPercent3);
            this.pnlBarLegend.Controls.Add(this.pnlBar3);
            this.pnlBarLegend.Controls.Add(this.htmlBarLabel3);
            this.pnlBarLegend.Controls.Add(this.htmlBarPercent2);
            this.pnlBarLegend.Controls.Add(this.pnlBar2);
            this.pnlBarLegend.Controls.Add(this.htmlBarLabel2);
            this.pnlBarLegend.Controls.Add(this.htmlBarPercent1);
            this.pnlBarLegend.Controls.Add(this.pnlBar1);
            this.pnlBarLegend.Controls.Add(this.htmlBarLabel1);
            this.pnlBarLegend.Controls.Add(this.lblMedicineSalesTitle);
            this.pnlBarLegend.FillColor = System.Drawing.Color.White;
            this.pnlBarLegend.Location = new System.Drawing.Point(360, 16);
            this.pnlBarLegend.Name = "pnlBarLegend";
            this.pnlBarLegend.Size = new System.Drawing.Size(456, 260);
            this.pnlBarLegend.TabIndex = 1;
            // 
            // htmlBarPercent4
            // 
            this.htmlBarPercent4.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarPercent4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarPercent4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarPercent4.Location = new System.Drawing.Point(360, 212);
            this.htmlBarPercent4.Name = "htmlBarPercent4";
            this.htmlBarPercent4.Size = new System.Drawing.Size(80, 20);
            this.htmlBarPercent4.TabIndex = 12;
            this.htmlBarPercent4.Text = "20%";
            // 
            // pnlBar4
            // 
            this.pnlBar4.BorderRadius = 4;
            this.pnlBar4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.pnlBar4.Location = new System.Drawing.Point(120, 212);
            this.pnlBar4.Name = "pnlBar4";
            this.pnlBar4.Size = new System.Drawing.Size(88, 16);
            this.pnlBar4.TabIndex = 11;
            // 
            // htmlBarLabel4
            // 
            this.htmlBarLabel4.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarLabel4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarLabel4.Location = new System.Drawing.Point(8, 208);
            this.htmlBarLabel4.Name = "htmlBarLabel4";
            this.htmlBarLabel4.Size = new System.Drawing.Size(100, 24);
            this.htmlBarLabel4.TabIndex = 10;
            this.htmlBarLabel4.Text = "Others";
            // 
            // htmlBarPercent3
            // 
            this.htmlBarPercent3.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarPercent3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarPercent3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarPercent3.Location = new System.Drawing.Point(360, 172);
            this.htmlBarPercent3.Name = "htmlBarPercent3";
            this.htmlBarPercent3.Size = new System.Drawing.Size(80, 20);
            this.htmlBarPercent3.TabIndex = 9;
            this.htmlBarPercent3.Text = "15%";
            // 
            // pnlBar3
            // 
            this.pnlBar3.BorderRadius = 4;
            this.pnlBar3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.pnlBar3.Location = new System.Drawing.Point(120, 172);
            this.pnlBar3.Name = "pnlBar3";
            this.pnlBar3.Size = new System.Drawing.Size(66, 16);
            this.pnlBar3.TabIndex = 8;
            // 
            // htmlBarLabel3
            // 
            this.htmlBarLabel3.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarLabel3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarLabel3.Location = new System.Drawing.Point(8, 168);
            this.htmlBarLabel3.Name = "htmlBarLabel3";
            this.htmlBarLabel3.Size = new System.Drawing.Size(100, 24);
            this.htmlBarLabel3.TabIndex = 7;
            this.htmlBarLabel3.Text = "Syrups";
            // 
            // htmlBarPercent2
            // 
            this.htmlBarPercent2.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarPercent2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarPercent2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarPercent2.Location = new System.Drawing.Point(360, 132);
            this.htmlBarPercent2.Name = "htmlBarPercent2";
            this.htmlBarPercent2.Size = new System.Drawing.Size(80, 20);
            this.htmlBarPercent2.TabIndex = 6;
            this.htmlBarPercent2.Text = "25%";
            // 
            // pnlBar2
            // 
            this.pnlBar2.BorderRadius = 4;
            this.pnlBar2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.pnlBar2.Location = new System.Drawing.Point(120, 132);
            this.pnlBar2.Name = "pnlBar2";
            this.pnlBar2.Size = new System.Drawing.Size(110, 16);
            this.pnlBar2.TabIndex = 5;
            // 
            // htmlBarLabel2
            // 
            this.htmlBarLabel2.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarLabel2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarLabel2.Location = new System.Drawing.Point(8, 128);
            this.htmlBarLabel2.Name = "htmlBarLabel2";
            this.htmlBarLabel2.Size = new System.Drawing.Size(100, 24);
            this.htmlBarLabel2.TabIndex = 4;
            this.htmlBarLabel2.Text = "Vitamins";
            // 
            // htmlBarPercent1
            // 
            this.htmlBarPercent1.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarPercent1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarPercent1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarPercent1.Location = new System.Drawing.Point(360, 92);
            this.htmlBarPercent1.Name = "htmlBarPercent1";
            this.htmlBarPercent1.Size = new System.Drawing.Size(80, 20);
            this.htmlBarPercent1.TabIndex = 3;
            this.htmlBarPercent1.Text = "40%";
            // 
            // pnlBar1
            // 
            this.pnlBar1.BorderRadius = 4;
            this.pnlBar1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.pnlBar1.Location = new System.Drawing.Point(120, 92);
            this.pnlBar1.Name = "pnlBar1";
            this.pnlBar1.Size = new System.Drawing.Size(176, 16);
            this.pnlBar1.TabIndex = 2;
            // 
            // htmlBarLabel1
            // 
            this.htmlBarLabel1.BackColor = System.Drawing.Color.Transparent;
            this.htmlBarLabel1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlBarLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlBarLabel1.Location = new System.Drawing.Point(8, 88);
            this.htmlBarLabel1.Name = "htmlBarLabel1";
            this.htmlBarLabel1.Size = new System.Drawing.Size(100, 24);
            this.htmlBarLabel1.TabIndex = 1;
            this.htmlBarLabel1.Text = "Panadol";
            // 
            // lblMedicineSalesTitle
            // 
            this.lblMedicineSalesTitle.BackColor = System.Drawing.Color.White;
            this.lblMedicineSalesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblMedicineSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.lblMedicineSalesTitle.Location = new System.Drawing.Point(0, 12);
            this.lblMedicineSalesTitle.Name = "lblMedicineSalesTitle";
            this.lblMedicineSalesTitle.Size = new System.Drawing.Size(456, 24);
            this.lblMedicineSalesTitle.TabIndex = 0;
            this.lblMedicineSalesTitle.Text = "Medicine Sales";
            this.lblMedicineSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartCategorySales
            // 
            chartArea1.Name = "ChartArea1";
            this.chartCategorySales.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartCategorySales.Legends.Add(legend1);
            this.chartCategorySales.Location = new System.Drawing.Point(16, 16);
            this.chartCategorySales.Name = "chartCategorySales";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Sales";
            this.chartCategorySales.Series.Add(series1);
            this.chartCategorySales.Size = new System.Drawing.Size(328, 260);
            this.chartCategorySales.TabIndex = 0;
            this.chartCategorySales.Text = "chartCategorySales";
            // 
            // lblSalesAnalysis
            // 
            this.lblSalesAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblSalesAnalysis.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSalesAnalysis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblSalesAnalysis.Location = new System.Drawing.Point(24, 356);
            this.lblSalesAnalysis.Name = "lblSalesAnalysis";
            this.lblSalesAnalysis.Size = new System.Drawing.Size(832, 28);
            this.lblSalesAnalysis.TabIndex = 9;
            this.lblSalesAnalysis.Text = "SALES ANALYSIS";
            this.lblSalesAnalysis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider2
            // 
            this.pnlDivider2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider2.Location = new System.Drawing.Point(24, 340);
            this.pnlDivider2.Name = "pnlDivider2";
            this.pnlDivider2.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider2.TabIndex = 8;
            // 
            // pnlCustomersCard
            // 
            this.pnlCustomersCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.pnlCustomersCard.BorderRadius = 12;
            this.pnlCustomersCard.BorderThickness = 1;
            this.pnlCustomersCard.Controls.Add(this.htmlCustomersValue);
            this.pnlCustomersCard.Controls.Add(this.htmlCustomersTitle);
            this.pnlCustomersCard.FillColor = System.Drawing.Color.White;
            this.pnlCustomersCard.Location = new System.Drawing.Point(444, 252);
            this.pnlCustomersCard.Name = "pnlCustomersCard";
            this.pnlCustomersCard.Size = new System.Drawing.Size(196, 76);
            this.pnlCustomersCard.TabIndex = 7;
            // 
            // htmlCustomersValue
            // 
            this.htmlCustomersValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlCustomersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.htmlCustomersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.htmlCustomersValue.Location = new System.Drawing.Point(8, 40);
            this.htmlCustomersValue.Name = "htmlCustomersValue";
            this.htmlCustomersValue.Size = new System.Drawing.Size(180, 28);
            this.htmlCustomersValue.TabIndex = 1;
            this.htmlCustomersValue.Text = "1200";
            this.htmlCustomersValue.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // htmlCustomersTitle
            // 
            this.htmlCustomersTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(112)))), ((int)(((byte)(115)))));
            this.htmlCustomersTitle.Location = new System.Drawing.Point(8, 8);
            this.htmlCustomersTitle.Name = "htmlCustomersTitle";
            this.htmlCustomersTitle.Size = new System.Drawing.Size(180, 24);
            this.htmlCustomersTitle.TabIndex = 0;
            this.htmlCustomersTitle.Text = "Customers";
            this.htmlCustomersTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlActiveOrdersCard
            // 
            this.pnlActiveOrdersCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.pnlActiveOrdersCard.BorderRadius = 12;
            this.pnlActiveOrdersCard.BorderThickness = 1;
            this.pnlActiveOrdersCard.Controls.Add(this.htmlActiveOrdersValue);
            this.pnlActiveOrdersCard.Controls.Add(this.htmlActiveOrdersTitle);
            this.pnlActiveOrdersCard.FillColor = System.Drawing.Color.White;
            this.pnlActiveOrdersCard.Location = new System.Drawing.Point(236, 252);
            this.pnlActiveOrdersCard.Name = "pnlActiveOrdersCard";
            this.pnlActiveOrdersCard.Size = new System.Drawing.Size(196, 76);
            this.pnlActiveOrdersCard.TabIndex = 6;
            // 
            // htmlActiveOrdersValue
            // 
            this.htmlActiveOrdersValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlActiveOrdersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.htmlActiveOrdersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.htmlActiveOrdersValue.Location = new System.Drawing.Point(8, 40);
            this.htmlActiveOrdersValue.Name = "htmlActiveOrdersValue";
            this.htmlActiveOrdersValue.Size = new System.Drawing.Size(180, 28);
            this.htmlActiveOrdersValue.TabIndex = 1;
            this.htmlActiveOrdersValue.Text = "75";
            this.htmlActiveOrdersValue.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // htmlActiveOrdersTitle
            // 
            this.htmlActiveOrdersTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlActiveOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlActiveOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(112)))), ((int)(((byte)(115)))));
            this.htmlActiveOrdersTitle.Location = new System.Drawing.Point(8, 8);
            this.htmlActiveOrdersTitle.Name = "htmlActiveOrdersTitle";
            this.htmlActiveOrdersTitle.Size = new System.Drawing.Size(180, 24);
            this.htmlActiveOrdersTitle.TabIndex = 0;
            this.htmlActiveOrdersTitle.Text = "Active Orders";
            this.htmlActiveOrdersTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMedicineStockCard
            // 
            this.pnlMedicineStockCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.pnlMedicineStockCard.BorderRadius = 12;
            this.pnlMedicineStockCard.BorderThickness = 1;
            this.pnlMedicineStockCard.Controls.Add(this.htmlMedicineStockValue);
            this.pnlMedicineStockCard.Controls.Add(this.htmlMedicineStockTitle);
            this.pnlMedicineStockCard.FillColor = System.Drawing.Color.White;
            this.pnlMedicineStockCard.Location = new System.Drawing.Point(444, 164);
            this.pnlMedicineStockCard.Name = "pnlMedicineStockCard";
            this.pnlMedicineStockCard.Size = new System.Drawing.Size(196, 76);
            this.pnlMedicineStockCard.TabIndex = 5;
            // 
            // htmlMedicineStockValue
            // 
            this.htmlMedicineStockValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlMedicineStockValue.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.htmlMedicineStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.htmlMedicineStockValue.Location = new System.Drawing.Point(8, 40);
            this.htmlMedicineStockValue.Name = "htmlMedicineStockValue";
            this.htmlMedicineStockValue.Size = new System.Drawing.Size(180, 28);
            this.htmlMedicineStockValue.TabIndex = 1;
            this.htmlMedicineStockValue.Text = "550";
            this.htmlMedicineStockValue.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // htmlMedicineStockTitle
            // 
            this.htmlMedicineStockTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlMedicineStockTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlMedicineStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(112)))), ((int)(((byte)(115)))));
            this.htmlMedicineStockTitle.Location = new System.Drawing.Point(8, 8);
            this.htmlMedicineStockTitle.Name = "htmlMedicineStockTitle";
            this.htmlMedicineStockTitle.Size = new System.Drawing.Size(180, 24);
            this.htmlMedicineStockTitle.TabIndex = 0;
            this.htmlMedicineStockTitle.Text = "Medicines Stock";
            this.htmlMedicineStockTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalSalesCard
            // 
            this.pnlTotalSalesCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.pnlTotalSalesCard.BorderRadius = 12;
            this.pnlTotalSalesCard.BorderThickness = 1;
            this.pnlTotalSalesCard.Controls.Add(this.htmlTotalSalesValue);
            this.pnlTotalSalesCard.Controls.Add(this.htmlTotalSalesTitle);
            this.pnlTotalSalesCard.FillColor = System.Drawing.Color.White;
            this.pnlTotalSalesCard.Location = new System.Drawing.Point(236, 164);
            this.pnlTotalSalesCard.Name = "pnlTotalSalesCard";
            this.pnlTotalSalesCard.Size = new System.Drawing.Size(196, 76);
            this.pnlTotalSalesCard.TabIndex = 4;
            // 
            // htmlTotalSalesValue
            // 
            this.htmlTotalSalesValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlTotalSalesValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlTotalSalesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.htmlTotalSalesValue.Location = new System.Drawing.Point(8, 40);
            this.htmlTotalSalesValue.Name = "htmlTotalSalesValue";
            this.htmlTotalSalesValue.Size = new System.Drawing.Size(180, 28);
            this.htmlTotalSalesValue.TabIndex = 1;
            this.htmlTotalSalesValue.Text = "Rs.1,250,000";
            this.htmlTotalSalesValue.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // htmlTotalSalesTitle
            // 
            this.htmlTotalSalesTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlTotalSalesTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlTotalSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(112)))), ((int)(((byte)(115)))));
            this.htmlTotalSalesTitle.Location = new System.Drawing.Point(8, 8);
            this.htmlTotalSalesTitle.Name = "htmlTotalSalesTitle";
            this.htmlTotalSalesTitle.Size = new System.Drawing.Size(180, 24);
            this.htmlTotalSalesTitle.TabIndex = 0;
            this.htmlTotalSalesTitle.Text = "Total Sales";
            this.htmlTotalSalesTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblQuickStats
            // 
            this.lblQuickStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblQuickStats.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblQuickStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblQuickStats.Location = new System.Drawing.Point(24, 128);
            this.lblQuickStats.Name = "lblQuickStats";
            this.lblQuickStats.Size = new System.Drawing.Size(832, 28);
            this.lblQuickStats.TabIndex = 3;
            this.lblQuickStats.Text = "QUICK STATISTICS";
            this.lblQuickStats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider1
            // 
            this.pnlDivider1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider1.Location = new System.Drawing.Point(24, 112);
            this.pnlDivider1.Name = "pnlDivider1";
            this.pnlDivider1.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider1.TabIndex = 2;
            // 
            // htmlWelcome
            // 
            this.htmlWelcome.BackColor = System.Drawing.Color.Transparent;
            this.htmlWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.htmlWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.htmlWelcome.Location = new System.Drawing.Point(24, 80);
            this.htmlWelcome.Name = "htmlWelcome";
            this.htmlWelcome.Size = new System.Drawing.Size(832, 28);
            this.htmlWelcome.TabIndex = 1;
            this.htmlWelcome.Text = "Welcome Back Admin 👋";
            this.htmlWelcome.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.lblFormTitle.Text = "ADMIN DASHBOARD";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AdminDashboardForm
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
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.Shown += new System.EventHandler(this.AdminDashboardForm_Shown);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).EndInit();
            this.pnlOrderStatus.ResumeLayout(false);
            this.pnlOrderStatus.PerformLayout();
            this.pnlSalesPanel.ResumeLayout(false);
            this.pnlBarLegend.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartCategorySales)).EndInit();
            this.pnlCustomersCard.ResumeLayout(false);
            this.pnlCustomersCard.PerformLayout();
            this.pnlActiveOrdersCard.ResumeLayout(false);
            this.pnlActiveOrdersCard.PerformLayout();
            this.pnlMedicineStockCard.ResumeLayout(false);
            this.pnlMedicineStockCard.PerformLayout();
            this.pnlTotalSalesCard.ResumeLayout(false);
            this.pnlTotalSalesCard.PerformLayout();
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
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlWelcome;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider1;
        private System.Windows.Forms.Label lblQuickStats;
        private Guna.UI2.WinForms.Guna2Panel pnlTotalSalesCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlTotalSalesTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlTotalSalesValue;
        private Guna.UI2.WinForms.Guna2Panel pnlMedicineStockCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlMedicineStockTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlMedicineStockValue;
        private Guna.UI2.WinForms.Guna2Panel pnlActiveOrdersCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlActiveOrdersTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlActiveOrdersValue;
        private Guna.UI2.WinForms.Guna2Panel pnlCustomersCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCustomersTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCustomersValue;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider2;
        private System.Windows.Forms.Label lblSalesAnalysis;
        private Guna.UI2.WinForms.Guna2Panel pnlSalesPanel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCategorySales;
        private Guna.UI2.WinForms.Guna2Panel pnlBarLegend;
        private System.Windows.Forms.Label lblMedicineSalesTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarLabel1;
        private Guna.UI2.WinForms.Guna2Panel pnlBar1;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarPercent1;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarLabel2;
        private Guna.UI2.WinForms.Guna2Panel pnlBar2;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarPercent2;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarLabel3;
        private Guna.UI2.WinForms.Guna2Panel pnlBar3;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarPercent3;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarLabel4;
        private Guna.UI2.WinForms.Guna2Panel pnlBar4;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlBarPercent4;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider3;
        private System.Windows.Forms.Label lblOrderStatusTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlOrderStatus;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlStatusPending;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlStatusReady;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlStatusDelivered;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider4;
        private System.Windows.Forms.Label lblRecentOrdersTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRecentOrders;
    }
}
