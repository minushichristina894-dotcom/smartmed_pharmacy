namespace smartmed_pharmacy.Forms
{
    partial class SuperAdminReportsForm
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
            this.btnGenerateReport = new Guna.UI2.WinForms.Guna2Button();
            this.pnlChartCard = new Guna.UI2.WinForms.Guna2Panel();
            this.btnExportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.systemChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChartSubtitle = new System.Windows.Forms.Label();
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
            this.pnlOptionsBox = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlReportOptions = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlCard1 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlCard1Value = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlCard1Title = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.pnlDivider1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlFilterCard = new Guna.UI2.WinForms.Guna2Panel();
            this.dtTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblToTitle = new System.Windows.Forms.Label();
            this.dtFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblFromTitle = new System.Windows.Forms.Label();
            this.lblDateRangeTitle = new System.Windows.Forms.Label();
            this.cmbReportType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblReportTypeTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlChartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.systemChart)).BeginInit();
            this.pnlCard4.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlOptionsBox.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlFilterCard.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(1122, 42);
            this.pnlHeader.TabIndex = 0;
            // 
            // htmlHeaderSuperAdmin
            // 
            this.htmlHeaderSuperAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.htmlHeaderSuperAdmin.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderSuperAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderSuperAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(55)))));
            this.htmlHeaderSuperAdmin.Location = new System.Drawing.Point(882, 11);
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
            this.pnlSideNav.Size = new System.Drawing.Size(220, 569);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavLogout.ForeColor = System.Drawing.Color.White;
            this.btnNavLogout.Location = new System.Drawing.Point(12, 526);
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
            this.btnNavSettings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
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
            this.btnNavReports.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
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
            this.htmlSideBrand.Location = new System.Drawing.Point(16, 13);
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
            this.pnlMain.Controls.Add(this.btnGenerateReport);
            this.pnlMain.Controls.Add(this.pnlChartCard);
            this.pnlMain.Controls.Add(this.pnlDivider2);
            this.pnlMain.Controls.Add(this.htmlExtraInfo);
            this.pnlMain.Controls.Add(this.pnlCard4);
            this.pnlMain.Controls.Add(this.pnlCard3);
            this.pnlMain.Controls.Add(this.pnlCard2);
            this.pnlMain.Controls.Add(this.pnlOptionsBox);
            this.pnlMain.Controls.Add(this.pnlCard1);
            this.pnlMain.Controls.Add(this.lblSummaryTitle);
            this.pnlMain.Controls.Add(this.pnlDivider1);
            this.pnlMain.Controls.Add(this.pnlFilterCard);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 42);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(902, 569);
            this.pnlMain.TabIndex = 2;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(670, 157);
            this.btnGenerateReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(200, 34);
            this.btnGenerateReport.TabIndex = 9;
            this.btnGenerateReport.Text = "GENERATE REPORT";
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // pnlChartCard
            // 
            this.pnlChartCard.Controls.Add(this.btnExportPdf);
            this.pnlChartCard.Controls.Add(this.systemChart);
            this.pnlChartCard.Controls.Add(this.lblChartSubtitle);
            this.pnlChartCard.Controls.Add(this.lblChartTitle);
            this.pnlChartCard.FillColor = System.Drawing.Color.White;
            this.pnlChartCard.Location = new System.Drawing.Point(24, 314);
            this.pnlChartCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlChartCard.Name = "pnlChartCard";
            this.pnlChartCard.Size = new System.Drawing.Size(832, 230);
            this.pnlChartCard.TabIndex = 13;
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(55)))));
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnExportPdf.Location = new System.Drawing.Point(660, 195);
            this.btnExportPdf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(156, 32);
            this.btnExportPdf.TabIndex = 3;
            this.btnExportPdf.Text = "EXPORT PDF";
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            // 
            // systemChart
            // 
            chartArea1.Name = "MainArea";
            this.systemChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.systemChart.Legends.Add(legend1);
            this.systemChart.Location = new System.Drawing.Point(16, 52);
            this.systemChart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.systemChart.Name = "systemChart";
            series1.ChartArea = "MainArea";
            series1.Legend = "Legend1";
            series1.Name = "SystemData";
            this.systemChart.Series.Add(series1);
            this.systemChart.Size = new System.Drawing.Size(800, 141);
            this.systemChart.TabIndex = 2;
            this.systemChart.Text = "systemChart";
            // 
            // lblChartSubtitle
            // 
            this.lblChartSubtitle.AutoSize = true;
            this.lblChartSubtitle.BackColor = System.Drawing.Color.White;
            this.lblChartSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChartSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblChartSubtitle.Location = new System.Drawing.Point(16, 30);
            this.lblChartSubtitle.Name = "lblChartSubtitle";
            this.lblChartSubtitle.Size = new System.Drawing.Size(128, 20);
            this.lblChartSubtitle.TabIndex = 1;
            this.lblChartSubtitle.Text = "Monthly Overview";
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.BackColor = System.Drawing.Color.White;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.Location = new System.Drawing.Point(15, 5);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(157, 25);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "📈 SALES CHART";
            // 
            // pnlDivider2
            // 
            this.pnlDivider2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(175)))), ((int)(((byte)(205)))));
            this.pnlDivider2.Location = new System.Drawing.Point(24, 301);
            this.pnlDivider2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlDivider2.Name = "pnlDivider2";
            this.pnlDivider2.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider2.TabIndex = 9;
            // 
            // htmlExtraInfo
            // 
            this.htmlExtraInfo.BackColor = System.Drawing.Color.Transparent;
            this.htmlExtraInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlExtraInfo.Location = new System.Drawing.Point(24, 278);
            this.htmlExtraInfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlExtraInfo.Name = "htmlExtraInfo";
            this.htmlExtraInfo.Size = new System.Drawing.Size(3, 2);
            this.htmlExtraInfo.TabIndex = 8;
            this.htmlExtraInfo.Text = null;
            // 
            // pnlCard4
            // 
            this.pnlCard4.Controls.Add(this.htmlCard4Value);
            this.pnlCard4.Controls.Add(this.htmlCard4Title);
            this.pnlCard4.FillColor = System.Drawing.Color.White;
            this.pnlCard4.Location = new System.Drawing.Point(648, 198);
            this.pnlCard4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(196, 70);
            this.pnlCard4.TabIndex = 7;
            // 
            // htmlCard4Value
            // 
            this.htmlCard4Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard4Value.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.htmlCard4Value.Location = new System.Drawing.Point(14, 30);
            this.htmlCard4Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard4Value.Name = "htmlCard4Value";
            this.htmlCard4Value.Size = new System.Drawing.Size(28, 37);
            this.htmlCard4Value.TabIndex = 1;
            this.htmlCard4Value.Text = "—";
            // 
            // htmlCard4Title
            // 
            this.htmlCard4Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard4Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlCard4Title.Location = new System.Drawing.Point(14, 10);
            this.htmlCard4Title.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard4Title.Name = "htmlCard4Title";
            this.htmlCard4Title.Size = new System.Drawing.Size(98, 22);
            this.htmlCard4Title.TabIndex = 0;
            this.htmlCard4Title.Text = "👨‍💼 Admins";
            // 
            // pnlCard3
            // 
            this.pnlCard3.Controls.Add(this.htmlCard3Value);
            this.pnlCard3.Controls.Add(this.htmlCard3Title);
            this.pnlCard3.FillColor = System.Drawing.Color.White;
            this.pnlCard3.Location = new System.Drawing.Point(440, 198);
            this.pnlCard3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(196, 70);
            this.pnlCard3.TabIndex = 6;
            // 
            // htmlCard3Value
            // 
            this.htmlCard3Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard3Value.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.htmlCard3Value.Location = new System.Drawing.Point(14, 30);
            this.htmlCard3Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard3Value.Name = "htmlCard3Value";
            this.htmlCard3Value.Size = new System.Drawing.Size(28, 37);
            this.htmlCard3Value.TabIndex = 1;
            this.htmlCard3Value.Text = "—";
            // 
            // htmlCard3Title
            // 
            this.htmlCard3Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard3Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlCard3Title.Location = new System.Drawing.Point(14, 10);
            this.htmlCard3Title.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard3Title.Name = "htmlCard3Title";
            this.htmlCard3Title.Size = new System.Drawing.Size(98, 22);
            this.htmlCard3Title.TabIndex = 0;
            this.htmlCard3Title.Text = "👥 Customers";
            // 
            // pnlCard2
            // 
            this.pnlCard2.Controls.Add(this.htmlCard2Value);
            this.pnlCard2.Controls.Add(this.htmlCard2Title);
            this.pnlCard2.FillColor = System.Drawing.Color.White;
            this.pnlCard2.Location = new System.Drawing.Point(232, 198);
            this.pnlCard2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(196, 70);
            this.pnlCard2.TabIndex = 5;
            // 
            // htmlCard2Value
            // 
            this.htmlCard2Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard2Value.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.htmlCard2Value.Location = new System.Drawing.Point(14, 30);
            this.htmlCard2Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard2Value.Name = "htmlCard2Value";
            this.htmlCard2Value.Size = new System.Drawing.Size(28, 37);
            this.htmlCard2Value.TabIndex = 1;
            this.htmlCard2Value.Text = "—";
            // 
            // htmlCard2Title
            // 
            this.htmlCard2Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard2Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlCard2Title.Location = new System.Drawing.Point(14, 10);
            this.htmlCard2Title.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard2Title.Name = "htmlCard2Title";
            this.htmlCard2Title.Size = new System.Drawing.Size(73, 22);
            this.htmlCard2Title.TabIndex = 0;
            this.htmlCard2Title.Text = "📦 Orders";
            // 
            // pnlOptionsBox
            // 
            this.pnlOptionsBox.Controls.Add(this.htmlReportOptions);
            this.pnlOptionsBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
            this.pnlOptionsBox.Location = new System.Drawing.Point(440, 29);
            this.pnlOptionsBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlOptionsBox.Name = "pnlOptionsBox";
            this.pnlOptionsBox.Size = new System.Drawing.Size(416, 128);
            this.pnlOptionsBox.TabIndex = 10;
            // 
            // htmlReportOptions
            // 
            this.htmlReportOptions.BackColor = System.Drawing.Color.Transparent;
            this.htmlReportOptions.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.htmlReportOptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(45)))), ((int)(((byte)(68)))));
            this.htmlReportOptions.Location = new System.Drawing.Point(12, 8);
            this.htmlReportOptions.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlReportOptions.Name = "htmlReportOptions";
            this.htmlReportOptions.Size = new System.Drawing.Size(138, 107);
            this.htmlReportOptions.TabIndex = 0;
            this.htmlReportOptions.Text = "<b>Options:</b><br/>• Sales Overview<br/>• Admin Activity<br/>• Order Summary<br/" +
    ">• Customer Growth";
            // 
            // pnlCard1
            // 
            this.pnlCard1.Controls.Add(this.htmlCard1Value);
            this.pnlCard1.Controls.Add(this.htmlCard1Title);
            this.pnlCard1.FillColor = System.Drawing.Color.White;
            this.pnlCard1.Location = new System.Drawing.Point(24, 198);
            this.pnlCard1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(196, 70);
            this.pnlCard1.TabIndex = 4;
            // 
            // htmlCard1Value
            // 
            this.htmlCard1Value.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard1Value.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.htmlCard1Value.Location = new System.Drawing.Point(14, 30);
            this.htmlCard1Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard1Value.Name = "htmlCard1Value";
            this.htmlCard1Value.Size = new System.Drawing.Size(28, 37);
            this.htmlCard1Value.TabIndex = 1;
            this.htmlCard1Value.Text = "—";
            // 
            // htmlCard1Title
            // 
            this.htmlCard1Title.BackColor = System.Drawing.Color.Transparent;
            this.htmlCard1Title.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlCard1Title.Location = new System.Drawing.Point(14, 10);
            this.htmlCard1Title.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.htmlCard1Title.Name = "htmlCard1Title";
            this.htmlCard1Title.Size = new System.Drawing.Size(61, 22);
            this.htmlCard1Title.TabIndex = 0;
            this.htmlCard1Title.Text = "💰 Sales";
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.Location = new System.Drawing.Point(24, 166);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(181, 25);
            this.lblSummaryTitle.TabIndex = 3;
            this.lblSummaryTitle.Text = "REPORT SUMMARY";
            // 
            // pnlDivider1
            // 
            this.pnlDivider1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(175)))), ((int)(((byte)(205)))));
            this.pnlDivider1.Location = new System.Drawing.Point(24, 157);
            this.pnlDivider1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlDivider1.Name = "pnlDivider1";
            this.pnlDivider1.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider1.TabIndex = 2;
            // 
            // pnlFilterCard
            // 
            this.pnlFilterCard.Controls.Add(this.dtTo);
            this.pnlFilterCard.Controls.Add(this.lblToTitle);
            this.pnlFilterCard.Controls.Add(this.dtFrom);
            this.pnlFilterCard.Controls.Add(this.lblFromTitle);
            this.pnlFilterCard.Controls.Add(this.lblDateRangeTitle);
            this.pnlFilterCard.Controls.Add(this.cmbReportType);
            this.pnlFilterCard.Controls.Add(this.lblReportTypeTitle);
            this.pnlFilterCard.FillColor = System.Drawing.Color.White;
            this.pnlFilterCard.Location = new System.Drawing.Point(24, 45);
            this.pnlFilterCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Size = new System.Drawing.Size(832, 109);
            this.pnlFilterCard.TabIndex = 1;
            // 
            // dtTo
            // 
            this.dtTo.Checked = true;
            this.dtTo.FillColor = System.Drawing.Color.White;
            this.dtTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Location = new System.Drawing.Point(262, 85);
            this.dtTo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(148, 29);
            this.dtTo.TabIndex = 8;
            this.dtTo.Value = new System.DateTime(2026, 6, 17, 0, 0, 0, 0);
            // 
            // lblToTitle
            // 
            this.lblToTitle.AutoSize = true;
            this.lblToTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblToTitle.Location = new System.Drawing.Point(228, 91);
            this.lblToTitle.Name = "lblToTitle";
            this.lblToTitle.Size = new System.Drawing.Size(25, 21);
            this.lblToTitle.TabIndex = 7;
            this.lblToTitle.Text = "To";
            // 
            // dtFrom
            // 
            this.dtFrom.Checked = true;
            this.dtFrom.FillColor = System.Drawing.Color.White;
            this.dtFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Location = new System.Drawing.Point(74, 86);
            this.dtFrom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(148, 29);
            this.dtFrom.TabIndex = 6;
            this.dtFrom.Value = new System.DateTime(2026, 1, 1, 0, 0, 0, 0);
            // 
            // lblFromTitle
            // 
            this.lblFromTitle.AutoSize = true;
            this.lblFromTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFromTitle.Location = new System.Drawing.Point(20, 91);
            this.lblFromTitle.Name = "lblFromTitle";
            this.lblFromTitle.Size = new System.Drawing.Size(47, 21);
            this.lblFromTitle.TabIndex = 5;
            this.lblFromTitle.Text = "From";
            // 
            // lblDateRangeTitle
            // 
            this.lblDateRangeTitle.AutoSize = true;
            this.lblDateRangeTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDateRangeTitle.Location = new System.Drawing.Point(20, 63);
            this.lblDateRangeTitle.Name = "lblDateRangeTitle";
            this.lblDateRangeTitle.Size = new System.Drawing.Size(94, 21);
            this.lblDateRangeTitle.TabIndex = 4;
            this.lblDateRangeTitle.Text = "Date Range";
            // 
            // cmbReportType
            // 
            this.cmbReportType.BackColor = System.Drawing.Color.Transparent;
            this.cmbReportType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.cmbReportType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReportType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(45)))), ((int)(((byte)(68)))));
            this.cmbReportType.ItemHeight = 30;
            this.cmbReportType.Location = new System.Drawing.Point(20, 35);
            this.cmbReportType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(352, 36);
            this.cmbReportType.TabIndex = 1;
            // 
            // lblReportTypeTitle
            // 
            this.lblReportTypeTitle.AutoSize = true;
            this.lblReportTypeTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReportTypeTitle.Location = new System.Drawing.Point(20, 16);
            this.lblReportTypeTitle.Name = "lblReportTypeTitle";
            this.lblReportTypeTitle.Size = new System.Drawing.Size(100, 21);
            this.lblReportTypeTitle.TabIndex = 0;
            this.lblReportTypeTitle.Text = "Report Type";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.Location = new System.Drawing.Point(24, 13);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(248, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "📊 SYSTEM REPORTS";
            // 
            // SuperAdminReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1122, 611);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "SuperAdminReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - System Reports";
            this.Load += new System.EventHandler(this.SuperAdminReportsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlChartCard.ResumeLayout(false);
            this.pnlChartCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.systemChart)).EndInit();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlOptionsBox.ResumeLayout(false);
            this.pnlOptionsBox.PerformLayout();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlFilterCard.ResumeLayout(false);
            this.pnlFilterCard.PerformLayout();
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
        private Guna.UI2.WinForms.Guna2Panel pnlFilterCard;
        private Guna.UI2.WinForms.Guna2Panel pnlOptionsBox;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlReportOptions;
        private System.Windows.Forms.Label lblReportTypeTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cmbReportType;
        private System.Windows.Forms.Label lblDateRangeTitle;
        private System.Windows.Forms.Label lblFromTitle;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtFrom;
        private System.Windows.Forms.Label lblToTitle;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtTo;
        private Guna.UI2.WinForms.Guna2Button btnGenerateReport;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider1;
        private System.Windows.Forms.Label lblSummaryTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlCard1;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard1Title;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard1Value;
        private Guna.UI2.WinForms.Guna2Panel pnlCard2;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard2Title;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard2Value;
        private Guna.UI2.WinForms.Guna2Panel pnlCard3;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard3Title;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard3Value;
        private Guna.UI2.WinForms.Guna2Panel pnlCard4;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard4Title;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCard4Value;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlExtraInfo;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider2;
        private Guna.UI2.WinForms.Guna2Panel pnlChartCard;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartSubtitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart systemChart;
        private Guna.UI2.WinForms.Guna2Button btnExportPdf;
    }
}
