namespace smartmed_pharmacy.Forms
{
    partial class AdminReportsForm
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
            this.btnExportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.dgvReports = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblTableTitle = new System.Windows.Forms.Label();
            this.pnlDivider3 = new Guna.UI2.WinForms.Guna2Panel();
            this.salesChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlDivider2 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlExtraInfo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlCard4 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlCard4Value = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlCard4Title = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlCard3 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlCard3Value = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlCard3Title = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlCard2 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlCard2Value = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlCard2Title = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlCard1 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlCard1Value = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlCard1Title = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.pnlDivider1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlFilterCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnGenerateReport = new Guna.UI2.WinForms.Guna2Button();
            this.dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblToTitle = new System.Windows.Forms.Label();
            this.dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblFromTitle = new System.Windows.Forms.Label();
            this.lblDateRangeTitle = new System.Windows.Forms.Label();
            this.cmbReportType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblReportTypeTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesChart)).BeginInit();
            this.pnlCard4.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlFilterCard.SuspendLayout();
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
            this.btnNavReports.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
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
            this.pnlMain.Controls.Add(this.btnExportPdf);
            this.pnlMain.Controls.Add(this.dgvReports);
            this.pnlMain.Controls.Add(this.lblTableTitle);
            this.pnlMain.Controls.Add(this.pnlDivider3);
            this.pnlMain.Controls.Add(this.salesChart);
            this.pnlMain.Controls.Add(this.lblChartTitle);
            this.pnlMain.Controls.Add(this.pnlDivider2);
            this.pnlMain.Controls.Add(this.htmlExtraInfo);
            this.pnlMain.Controls.Add(this.pnlCard4);
            this.pnlMain.Controls.Add(this.pnlCard3);
            this.pnlMain.Controls.Add(this.pnlCard2);
            this.pnlMain.Controls.Add(this.pnlCard1);
            this.pnlMain.Controls.Add(this.lblSummaryTitle);
            this.pnlMain.Controls.Add(this.pnlDivider1);
            this.pnlMain.Controls.Add(this.pnlFilterCard);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(166)))), ((int)(((byte)(154)))));
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportPdf.Location = new System.Drawing.Point(636, 728);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(220, 40);
            this.btnExportPdf.TabIndex = 15;
            this.btnExportPdf.Text = "EXPORT PDF";
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            // 
            // dgvReports
            // 
            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.AllowUserToResizeRows = false;
            this.dgvReports.BackgroundColor = System.Drawing.Color.White;
            this.dgvReports.ColumnHeadersHeight = 34;
            this.dgvReports.Location = new System.Drawing.Point(24, 616);
            this.dgvReports.MultiSelect = false;
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.ReadOnly = true;
            this.dgvReports.RowHeadersVisible = false;
            this.dgvReports.RowTemplate.Height = 30;
            this.dgvReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReports.Size = new System.Drawing.Size(832, 104);
            this.dgvReports.TabIndex = 14;
            this.dgvReports.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.dgvReports.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvReports.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.dgvReports.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.dgvReports.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReports.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            // 
            // lblTableTitle
            // 
            this.lblTableTitle.AutoSize = true;
            this.lblTableTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblTableTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblTableTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblTableTitle.Location = new System.Drawing.Point(24, 588);
            this.lblTableTitle.Name = "lblTableTitle";
            this.lblTableTitle.Size = new System.Drawing.Size(141, 25);
            this.lblTableTitle.TabIndex = 13;
            this.lblTableTitle.Text = "REPORT TABLE";
            // 
            // pnlDivider3
            // 
            this.pnlDivider3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider3.Location = new System.Drawing.Point(24, 576);
            this.pnlDivider3.Name = "pnlDivider3";
            this.pnlDivider3.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider3.TabIndex = 12;
            // 
            // salesChart
            // 
            chartArea1.Name = "MainArea";
            this.salesChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.salesChart.Legends.Add(legend1);
            this.salesChart.Location = new System.Drawing.Point(24, 392);
            this.salesChart.Name = "salesChart";
            series1.ChartArea = "MainArea";
            series1.Legend = "Legend1";
            series1.Name = "ReportData";
            this.salesChart.Series.Add(series1);
            this.salesChart.Size = new System.Drawing.Size(832, 172);
            this.salesChart.TabIndex = 11;
            this.salesChart.Text = "salesChart";
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblChartTitle.Location = new System.Drawing.Point(24, 364);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(126, 25);
            this.lblChartTitle.TabIndex = 10;
            this.lblChartTitle.Text = "SALES CHART";
            // 
            // pnlDivider2
            // 
            this.pnlDivider2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider2.Location = new System.Drawing.Point(24, 352);
            this.pnlDivider2.Name = "pnlDivider2";
            this.pnlDivider2.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider2.TabIndex = 9;
            // 
            // htmlExtraInfo
            // 
            this.htmlExtraInfo.BackColor = System.Drawing.Color.Transparent;
            this.htmlExtraInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlExtraInfo.Location = new System.Drawing.Point(24, 324);
            this.htmlExtraInfo.Name = "htmlExtraInfo";
            this.htmlExtraInfo.Size = new System.Drawing.Size(832, 22);
            this.htmlExtraInfo.TabIndex = 8;
            this.htmlExtraInfo.Text = "";
            // 
            // pnlCard4
            // 
            this.pnlCard4.Controls.Add(this.htmlCard4Value);
            this.pnlCard4.Controls.Add(this.htmlCard4Title);
            this.pnlCard4.FillColor = System.Drawing.Color.White;
            this.pnlCard4.Location = new System.Drawing.Point(456, 260);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(200, 56);
            this.pnlCard4.TabIndex = 7;
            // 
            // htmlCard4Value
            // 
            this.htmlCard4Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard4Value.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlCard4Value.Location = new System.Drawing.Point(12, 26);
            this.htmlCard4Value.Name = "htmlCard4Value";
            this.htmlCard4Value.Size = new System.Drawing.Size(176, 24);
            this.htmlCard4Value.TabIndex = 1;
            this.htmlCard4Value.Text = "—";
            // 
            // htmlCard4Title
            // 
            this.htmlCard4Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard4Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlCard4Title.Location = new System.Drawing.Point(12, 8);
            this.htmlCard4Title.Name = "htmlCard4Title";
            this.htmlCard4Title.Size = new System.Drawing.Size(176, 20);
            this.htmlCard4Title.TabIndex = 0;
            this.htmlCard4Title.Text = "Customers";
            // 
            // pnlCard3
            // 
            this.pnlCard3.Controls.Add(this.htmlCard3Value);
            this.pnlCard3.Controls.Add(this.htmlCard3Title);
            this.pnlCard3.FillColor = System.Drawing.Color.White;
            this.pnlCard3.Location = new System.Drawing.Point(24, 260);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(200, 56);
            this.pnlCard3.TabIndex = 6;
            // 
            // htmlCard3Value
            // 
            this.htmlCard3Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard3Value.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlCard3Value.Location = new System.Drawing.Point(12, 26);
            this.htmlCard3Value.Name = "htmlCard3Value";
            this.htmlCard3Value.Size = new System.Drawing.Size(176, 24);
            this.htmlCard3Value.TabIndex = 1;
            this.htmlCard3Value.Text = "—";
            // 
            // htmlCard3Title
            // 
            this.htmlCard3Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard3Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlCard3Title.Location = new System.Drawing.Point(12, 8);
            this.htmlCard3Title.Name = "htmlCard3Title";
            this.htmlCard3Title.Size = new System.Drawing.Size(176, 20);
            this.htmlCard3Title.TabIndex = 0;
            this.htmlCard3Title.Text = "Medicines Sold";
            // 
            // pnlCard2
            // 
            this.pnlCard2.Controls.Add(this.htmlCard2Value);
            this.pnlCard2.Controls.Add(this.htmlCard2Title);
            this.pnlCard2.FillColor = System.Drawing.Color.White;
            this.pnlCard2.Location = new System.Drawing.Point(456, 196);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(200, 56);
            this.pnlCard2.TabIndex = 5;
            // 
            // htmlCard2Value
            // 
            this.htmlCard2Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard2Value.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlCard2Value.Location = new System.Drawing.Point(12, 26);
            this.htmlCard2Value.Name = "htmlCard2Value";
            this.htmlCard2Value.Size = new System.Drawing.Size(176, 24);
            this.htmlCard2Value.TabIndex = 1;
            this.htmlCard2Value.Text = "—";
            // 
            // htmlCard2Title
            // 
            this.htmlCard2Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard2Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlCard2Title.Location = new System.Drawing.Point(12, 8);
            this.htmlCard2Title.Name = "htmlCard2Title";
            this.htmlCard2Title.Size = new System.Drawing.Size(176, 20);
            this.htmlCard2Title.TabIndex = 0;
            this.htmlCard2Title.Text = "Orders";
            // 
            // pnlCard1
            // 
            this.pnlCard1.Controls.Add(this.htmlCard1Value);
            this.pnlCard1.Controls.Add(this.htmlCard1Title);
            this.pnlCard1.FillColor = System.Drawing.Color.White;
            this.pnlCard1.Location = new System.Drawing.Point(24, 196);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(200, 56);
            this.pnlCard1.TabIndex = 4;
            // 
            // htmlCard1Value
            // 
            this.htmlCard1Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard1Value.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlCard1Value.Location = new System.Drawing.Point(12, 26);
            this.htmlCard1Value.Name = "htmlCard1Value";
            this.htmlCard1Value.Size = new System.Drawing.Size(176, 24);
            this.htmlCard1Value.TabIndex = 1;
            this.htmlCard1Value.Text = "—";
            // 
            // htmlCard1Title
            // 
            this.htmlCard1Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard1Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlCard1Title.Location = new System.Drawing.Point(12, 8);
            this.htmlCard1Title.Name = "htmlCard1Title";
            this.htmlCard1Title.Size = new System.Drawing.Size(176, 20);
            this.htmlCard1Title.TabIndex = 0;
            this.htmlCard1Title.Text = "Total Sales";
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(24, 164);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(183, 25);
            this.lblSummaryTitle.TabIndex = 3;
            this.lblSummaryTitle.Text = "REPORT SUMMARY";
            // 
            // pnlDivider1
            // 
            this.pnlDivider1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));
            this.pnlDivider1.Location = new System.Drawing.Point(24, 152);
            this.pnlDivider1.Name = "pnlDivider1";
            this.pnlDivider1.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider1.TabIndex = 2;
            // 
            // pnlFilterCard
            // 
            this.pnlFilterCard.Controls.Add(this.btnGenerateReport);
            this.pnlFilterCard.Controls.Add(this.dtpTo);
            this.pnlFilterCard.Controls.Add(this.lblToTitle);
            this.pnlFilterCard.Controls.Add(this.dtpFrom);
            this.pnlFilterCard.Controls.Add(this.lblFromTitle);
            this.pnlFilterCard.Controls.Add(this.lblDateRangeTitle);
            this.pnlFilterCard.Controls.Add(this.cmbReportType);
            this.pnlFilterCard.Controls.Add(this.lblReportTypeTitle);
            this.pnlFilterCard.FillColor = System.Drawing.Color.White;
            this.pnlFilterCard.Location = new System.Drawing.Point(24, 44);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Size = new System.Drawing.Size(832, 100);
            this.pnlFilterCard.TabIndex = 1;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(636, 48);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(180, 40);
            this.btnGenerateReport.TabIndex = 7;
            this.btnGenerateReport.Text = "GENERATE REPORT";
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // dtpTo
            // 
            this.dtpTo.Checked = true;
            this.dtpTo.FillColor = System.Drawing.Color.White;
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(456, 52);
            this.dtpTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(160, 36);
            this.dtpTo.TabIndex = 6;
            this.dtpTo.Value = new System.DateTime(2026, 6, 17, 0, 0, 0, 0);
            // 
            // lblToTitle
            // 
            this.lblToTitle.AutoSize = true;
            this.lblToTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToTitle.Location = new System.Drawing.Point(420, 56);
            this.lblToTitle.Name = "lblToTitle";
            this.lblToTitle.Size = new System.Drawing.Size(28, 21);
            this.lblToTitle.TabIndex = 5;
            this.lblToTitle.Text = "To";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Checked = true;
            this.dtpFrom.FillColor = System.Drawing.Color.White;
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(240, 52);
            this.dtpFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(160, 36);
            this.dtpFrom.TabIndex = 4;
            this.dtpFrom.Value = new System.DateTime(2026, 5, 17, 0, 0, 0, 0);
            // 
            // lblFromTitle
            // 
            this.lblFromTitle.AutoSize = true;
            this.lblFromTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFromTitle.Location = new System.Drawing.Point(188, 56);
            this.lblFromTitle.Name = "lblFromTitle";
            this.lblFromTitle.Size = new System.Drawing.Size(46, 21);
            this.lblFromTitle.TabIndex = 3;
            this.lblFromTitle.Text = "From";
            // 
            // lblDateRangeTitle
            // 
            this.lblDateRangeTitle.AutoSize = true;
            this.lblDateRangeTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDateRangeTitle.Location = new System.Drawing.Point(16, 56);
            this.lblDateRangeTitle.Name = "lblDateRangeTitle";
            this.lblDateRangeTitle.Size = new System.Drawing.Size(99, 21);
            this.lblDateRangeTitle.TabIndex = 2;
            this.lblDateRangeTitle.Text = "Date Range";
            // 
            // cmbReportType
            // 
            this.cmbReportType.BackColor = System.Drawing.Color.Transparent;
            this.cmbReportType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReportType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));
            this.cmbReportType.ItemHeight = 30;
            this.cmbReportType.Location = new System.Drawing.Point(120, 12);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(280, 36);
            this.cmbReportType.TabIndex = 1;
            // 
            // lblReportTypeTitle
            // 
            this.lblReportTypeTitle.AutoSize = true;
            this.lblReportTypeTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReportTypeTitle.Location = new System.Drawing.Point(16, 16);
            this.lblReportTypeTitle.Name = "lblReportTypeTitle";
            this.lblReportTypeTitle.Size = new System.Drawing.Size(98, 21);
            this.lblReportTypeTitle.TabIndex = 0;
            this.lblReportTypeTitle.Text = "Report Type";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 12);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(131, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "📊 REPORTS";
            // 
            // AdminReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Admin Reports";
            this.Load += new System.EventHandler(this.AdminReportsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesChart)).EndInit();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlFilterCard.ResumeLayout(false);
            this.pnlFilterCard.PerformLayout();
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
        private Guna.UI2.WinForms.Guna2Panel pnlFilterCard;
        private System.Windows.Forms.Label lblReportTypeTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cmbReportType;
        private System.Windows.Forms.Label lblDateRangeTitle;
        private System.Windows.Forms.Label lblFromTitle;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblToTitle;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTo;
        private Guna.UI2.WinForms.Guna2Button btnGenerateReport;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider1;
        private System.Windows.Forms.Label lblSummaryTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlCard1;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard1Title;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard1Value;
        private Guna.UI2.WinForms.Guna2Panel pnlCard2;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard2Value;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard2Title;
        private Guna.UI2.WinForms.Guna2Panel pnlCard3;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard3Value;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard3Title;
        private Guna.UI2.WinForms.Guna2Panel pnlCard4;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard4Value;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard4Title;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlExtraInfo;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider2;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart salesChart;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider3;
        private System.Windows.Forms.Label lblTableTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReports;
        private Guna.UI2.WinForms.Guna2Button btnExportPdf;
    }
}
