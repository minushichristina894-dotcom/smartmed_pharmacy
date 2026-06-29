namespace smartmed_pharmacy.Forms
{
    partial class SuperAdminDashboardForm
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
            this.pnlActivitiesCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlActivity5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlActivity4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlActivity3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlActivity2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlActivity1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblRecentActivities = new System.Windows.Forms.Label();
            this.pnlDivider3 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlSalesPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.chartMonthlySales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblSalesOverview = new System.Windows.Forms.Label();
            this.pnlDivider2 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlOrdersCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlOrdersValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlOrdersTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlMedicinesCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlMedicinesValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlMedicinesTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlCustomersCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlCustomersValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlCustomersTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlAdminsCard = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlAdminsValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlAdminsTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSystemOverview = new System.Windows.Forms.Label();
            this.pnlDivider1 = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlActivitiesCard.SuspendLayout();
            this.pnlSalesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthlySales)).BeginInit();
            this.pnlOrdersCard.SuspendLayout();
            this.pnlMedicinesCard.SuspendLayout();
            this.pnlCustomersCard.SuspendLayout();
            this.pnlAdminsCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.htmlHeaderSuperAdmin);
            this.pnlHeader.Controls.Add(this.htmlHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 52);
            this.pnlHeader.TabIndex = 0;
            // 
            // htmlHeaderSuperAdmin
            // 
            this.htmlHeaderSuperAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.htmlHeaderSuperAdmin.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderSuperAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderSuperAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(55)))));
            this.htmlHeaderSuperAdmin.Location = new System.Drawing.Point(860, 14);
            this.htmlHeaderSuperAdmin.Name = "htmlHeaderSuperAdmin";
            this.htmlHeaderSuperAdmin.Size = new System.Drawing.Size(153, 27);
            this.htmlHeaderSuperAdmin.TabIndex = 1;
            this.htmlHeaderSuperAdmin.Text = "👑 Super Admin";
            this.htmlHeaderSuperAdmin.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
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
            this.pnlSideNav.Controls.Add(this.btnNavAdmins);
            this.pnlSideNav.Controls.Add(this.btnNavDashboard);
            this.pnlSideNav.Controls.Add(this.pnlSideDivider);
            this.pnlSideNav.Controls.Add(this.htmlSideSub);
            this.pnlSideNav.Controls.Add(this.htmlSideBrand);
            this.pnlSideNav.Controls.Add(this.picSideLogo);
            this.pnlSideNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideNav.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.pnlSideNav.Location = new System.Drawing.Point(0, 52);
            this.pnlSideNav.Name = "pnlSideNav";
            this.pnlSideNav.Size = new System.Drawing.Size(220, 708);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavLogout.ForeColor = System.Drawing.Color.White;
            this.btnNavLogout.Location = new System.Drawing.Point(12, 654);
            this.btnNavLogout.Name = "btnNavLogout";
            this.btnNavLogout.Size = new System.Drawing.Size(196, 42);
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
            this.btnNavSettings.Location = new System.Drawing.Point(12, 310);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Size = new System.Drawing.Size(196, 42);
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
            this.btnNavReports.Location = new System.Drawing.Point(12, 262);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Size = new System.Drawing.Size(196, 42);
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
            this.btnNavAdmins.Location = new System.Drawing.Point(12, 214);
            this.btnNavAdmins.Name = "btnNavAdmins";
            this.btnNavAdmins.Size = new System.Drawing.Size(196, 42);
            this.btnNavAdmins.TabIndex = 7;
            this.btnNavAdmins.Text = "   👨‍💼 Admins";
            this.btnNavAdmins.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavAdmins.Click += new System.EventHandler(this.btnNavAdmins_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 166);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(196, 42);
            this.btnNavDashboard.TabIndex = 6;
            this.btnNavDashboard.Text = "   🏠 Dashboard";
            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSideDivider
            // 
            this.pnlSideDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(55)))));
            this.pnlSideDivider.Location = new System.Drawing.Point(16, 58);
            this.pnlSideDivider.Name = "pnlSideDivider";
            this.pnlSideDivider.Size = new System.Drawing.Size(188, 2);
            this.pnlSideDivider.TabIndex = 3;
            // 
            // htmlSideSub
            // 
            this.htmlSideSub.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideSub.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlSideSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(210)))), ((int)(((byte)(228)))));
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
            this.pnlMain.Controls.Add(this.pnlActivitiesCard);
            this.pnlMain.Controls.Add(this.lblRecentActivities);
            this.pnlMain.Controls.Add(this.pnlDivider3);
            this.pnlMain.Controls.Add(this.pnlSalesPanel);
            this.pnlMain.Controls.Add(this.lblSalesOverview);
            this.pnlMain.Controls.Add(this.pnlDivider2);
            this.pnlMain.Controls.Add(this.pnlOrdersCard);
            this.pnlMain.Controls.Add(this.pnlMedicinesCard);
            this.pnlMain.Controls.Add(this.pnlCustomersCard);
            this.pnlMain.Controls.Add(this.pnlAdminsCard);
            this.pnlMain.Controls.Add(this.lblSystemOverview);
            this.pnlMain.Controls.Add(this.pnlDivider1);
            this.pnlMain.Controls.Add(this.htmlWelcome);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlActivitiesCard
            // 
            this.pnlActivitiesCard.Controls.Add(this.htmlActivity5);
            this.pnlActivitiesCard.Controls.Add(this.htmlActivity4);
            this.pnlActivitiesCard.Controls.Add(this.htmlActivity3);
            this.pnlActivitiesCard.Controls.Add(this.htmlActivity2);
            this.pnlActivitiesCard.Controls.Add(this.htmlActivity1);
            this.pnlActivitiesCard.FillColor = System.Drawing.Color.White;
            this.pnlActivitiesCard.Location = new System.Drawing.Point(24, 596);
            this.pnlActivitiesCard.Name = "pnlActivitiesCard";
            this.pnlActivitiesCard.Size = new System.Drawing.Size(832, 168);
            this.pnlActivitiesCard.TabIndex = 13;
            // 
            // htmlActivity5
            // 
            this.htmlActivity5.BackColor = System.Drawing.Color.Transparent;
            this.htmlActivity5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlActivity5.Location = new System.Drawing.Point(16, 132);
            this.htmlActivity5.Name = "htmlActivity5";
            this.htmlActivity5.Size = new System.Drawing.Size(800, 24);
            this.htmlActivity5.TabIndex = 4;
            this.htmlActivity5.Text = "";
            // 
            // htmlActivity4
            // 
            this.htmlActivity4.BackColor = System.Drawing.Color.Transparent;
            this.htmlActivity4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlActivity4.Location = new System.Drawing.Point(16, 104);
            this.htmlActivity4.Name = "htmlActivity4";
            this.htmlActivity4.Size = new System.Drawing.Size(800, 24);
            this.htmlActivity4.TabIndex = 3;
            this.htmlActivity4.Text = "";
            // 
            // htmlActivity3
            // 
            this.htmlActivity3.BackColor = System.Drawing.Color.Transparent;
            this.htmlActivity3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlActivity3.Location = new System.Drawing.Point(16, 76);
            this.htmlActivity3.Name = "htmlActivity3";
            this.htmlActivity3.Size = new System.Drawing.Size(800, 24);
            this.htmlActivity3.TabIndex = 2;
            this.htmlActivity3.Text = "✔ New customer registered";
            // 
            // htmlActivity2
            // 
            this.htmlActivity2.BackColor = System.Drawing.Color.Transparent;
            this.htmlActivity2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlActivity2.Location = new System.Drawing.Point(16, 48);
            this.htmlActivity2.Name = "htmlActivity2";
            this.htmlActivity2.Size = new System.Drawing.Size(800, 24);
            this.htmlActivity2.TabIndex = 1;
            this.htmlActivity2.Text = "✔ Order status updated";
            // 
            // htmlActivity1
            // 
            this.htmlActivity1.BackColor = System.Drawing.Color.Transparent;
            this.htmlActivity1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.htmlActivity1.Location = new System.Drawing.Point(16, 20);
            this.htmlActivity1.Name = "htmlActivity1";
            this.htmlActivity1.Size = new System.Drawing.Size(800, 24);
            this.htmlActivity1.TabIndex = 0;
            this.htmlActivity1.Text = "✔ Admin added medicine";
            // 
            // lblRecentActivities
            // 
            this.lblRecentActivities.AutoSize = true;
            this.lblRecentActivities.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.lblRecentActivities.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecentActivities.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.lblRecentActivities.Location = new System.Drawing.Point(24, 568);
            this.lblRecentActivities.Name = "lblRecentActivities";
            this.lblRecentActivities.Size = new System.Drawing.Size(184, 25);
            this.lblRecentActivities.TabIndex = 12;
            this.lblRecentActivities.Text = "RECENT ACTIVITIES";
            // 
            // pnlDivider3
            // 
            this.pnlDivider3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(175)))), ((int)(((byte)(205)))));
            this.pnlDivider3.Location = new System.Drawing.Point(24, 556);
            this.pnlDivider3.Name = "pnlDivider3";
            this.pnlDivider3.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider3.TabIndex = 11;
            // 
            // pnlSalesPanel
            // 
            this.pnlSalesPanel.Controls.Add(this.chartMonthlySales);
            this.pnlSalesPanel.FillColor = System.Drawing.Color.White;
            this.pnlSalesPanel.Location = new System.Drawing.Point(24, 372);
            this.pnlSalesPanel.Name = "pnlSalesPanel";
            this.pnlSalesPanel.Size = new System.Drawing.Size(832, 172);
            this.pnlSalesPanel.TabIndex = 10;
            // 
            // chartMonthlySales
            // 
            chartArea1.Name = "MainArea";
            this.chartMonthlySales.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartMonthlySales.Legends.Add(legend1);
            this.chartMonthlySales.Location = new System.Drawing.Point(8, 8);
            this.chartMonthlySales.Name = "chartMonthlySales";
            series1.ChartArea = "MainArea";
            series1.Legend = "Legend1";
            series1.Name = "Sales";
            this.chartMonthlySales.Series.Add(series1);
            this.chartMonthlySales.Size = new System.Drawing.Size(816, 156);
            this.chartMonthlySales.TabIndex = 0;
            this.chartMonthlySales.Text = "chartMonthlySales";
            // 
            // lblSalesOverview
            // 
            this.lblSalesOverview.AutoSize = true;
            this.lblSalesOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.lblSalesOverview.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSalesOverview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.lblSalesOverview.Location = new System.Drawing.Point(24, 344);
            this.lblSalesOverview.Name = "lblSalesOverview";
            this.lblSalesOverview.Size = new System.Drawing.Size(158, 25);
            this.lblSalesOverview.TabIndex = 9;
            this.lblSalesOverview.Text = "SALES OVERVIEW";
            // 
            // pnlDivider2
            // 
            this.pnlDivider2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(175)))), ((int)(((byte)(205)))));
            this.pnlDivider2.Location = new System.Drawing.Point(24, 332);
            this.pnlDivider2.Name = "pnlDivider2";
            this.pnlDivider2.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider2.TabIndex = 8;
            // 
            // pnlOrdersCard
            // 
            this.pnlOrdersCard.Controls.Add(this.htmlOrdersValue);
            this.pnlOrdersCard.Controls.Add(this.htmlOrdersTitle);
            this.pnlOrdersCard.FillColor = System.Drawing.Color.White;
            this.pnlOrdersCard.Location = new System.Drawing.Point(456, 260);
            this.pnlOrdersCard.Name = "pnlOrdersCard";
            this.pnlOrdersCard.Size = new System.Drawing.Size(400, 56);
            this.pnlOrdersCard.TabIndex = 7;
            // 
            // htmlOrdersValue
            // 
            this.htmlOrdersValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlOrdersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlOrdersValue.Location = new System.Drawing.Point(12, 26);
            this.htmlOrdersValue.Name = "htmlOrdersValue";
            this.htmlOrdersValue.Size = new System.Drawing.Size(376, 24);
            this.htmlOrdersValue.TabIndex = 1;
            this.htmlOrdersValue.Text = "—";
            // 
            // htmlOrdersTitle
            // 
            this.htmlOrdersTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlOrdersTitle.Location = new System.Drawing.Point(12, 8);
            this.htmlOrdersTitle.Name = "htmlOrdersTitle";
            this.htmlOrdersTitle.Size = new System.Drawing.Size(376, 20);
            this.htmlOrdersTitle.TabIndex = 0;
            this.htmlOrdersTitle.Text = "Total Orders";
            // 
            // pnlMedicinesCard
            // 
            this.pnlMedicinesCard.Controls.Add(this.htmlMedicinesValue);
            this.pnlMedicinesCard.Controls.Add(this.htmlMedicinesTitle);
            this.pnlMedicinesCard.FillColor = System.Drawing.Color.White;
            this.pnlMedicinesCard.Location = new System.Drawing.Point(24, 260);
            this.pnlMedicinesCard.Name = "pnlMedicinesCard";
            this.pnlMedicinesCard.Size = new System.Drawing.Size(400, 56);
            this.pnlMedicinesCard.TabIndex = 6;
            // 
            // htmlMedicinesValue
            // 
            this.htmlMedicinesValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlMedicinesValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlMedicinesValue.Location = new System.Drawing.Point(12, 26);
            this.htmlMedicinesValue.Name = "htmlMedicinesValue";
            this.htmlMedicinesValue.Size = new System.Drawing.Size(376, 24);
            this.htmlMedicinesValue.TabIndex = 1;
            this.htmlMedicinesValue.Text = "—";
            // 
            // htmlMedicinesTitle
            // 
            this.htmlMedicinesTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlMedicinesTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlMedicinesTitle.Location = new System.Drawing.Point(12, 8);
            this.htmlMedicinesTitle.Name = "htmlMedicinesTitle";
            this.htmlMedicinesTitle.Size = new System.Drawing.Size(376, 20);
            this.htmlMedicinesTitle.TabIndex = 0;
            this.htmlMedicinesTitle.Text = "Total Medicines";
            // 
            // pnlCustomersCard
            // 
            this.pnlCustomersCard.Controls.Add(this.htmlCustomersValue);
            this.pnlCustomersCard.Controls.Add(this.htmlCustomersTitle);
            this.pnlCustomersCard.FillColor = System.Drawing.Color.White;
            this.pnlCustomersCard.Location = new System.Drawing.Point(456, 196);
            this.pnlCustomersCard.Name = "pnlCustomersCard";
            this.pnlCustomersCard.Size = new System.Drawing.Size(400, 56);
            this.pnlCustomersCard.TabIndex = 5;
            // 
            // htmlCustomersValue
            // 
            this.htmlCustomersValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlCustomersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlCustomersValue.Location = new System.Drawing.Point(12, 26);
            this.htmlCustomersValue.Name = "htmlCustomersValue";
            this.htmlCustomersValue.Size = new System.Drawing.Size(376, 24);
            this.htmlCustomersValue.TabIndex = 1;
            this.htmlCustomersValue.Text = "—";
            // 
            // htmlCustomersTitle
            // 
            this.htmlCustomersTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlCustomersTitle.Location = new System.Drawing.Point(12, 8);
            this.htmlCustomersTitle.Name = "htmlCustomersTitle";
            this.htmlCustomersTitle.Size = new System.Drawing.Size(376, 20);
            this.htmlCustomersTitle.TabIndex = 0;
            this.htmlCustomersTitle.Text = "Total Customers";
            // 
            // pnlAdminsCard
            // 
            this.pnlAdminsCard.Controls.Add(this.htmlAdminsValue);
            this.pnlAdminsCard.Controls.Add(this.htmlAdminsTitle);
            this.pnlAdminsCard.FillColor = System.Drawing.Color.White;
            this.pnlAdminsCard.Location = new System.Drawing.Point(24, 196);
            this.pnlAdminsCard.Name = "pnlAdminsCard";
            this.pnlAdminsCard.Size = new System.Drawing.Size(400, 56);
            this.pnlAdminsCard.TabIndex = 4;
            // 
            // htmlAdminsValue
            // 
            this.htmlAdminsValue.BackColor = System.Drawing.Color.Transparent;
            this.htmlAdminsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.htmlAdminsValue.Location = new System.Drawing.Point(12, 26);
            this.htmlAdminsValue.Name = "htmlAdminsValue";
            this.htmlAdminsValue.Size = new System.Drawing.Size(376, 24);
            this.htmlAdminsValue.TabIndex = 1;
            this.htmlAdminsValue.Text = "—";
            // 
            // htmlAdminsTitle
            // 
            this.htmlAdminsTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlAdminsTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.htmlAdminsTitle.Location = new System.Drawing.Point(12, 8);
            this.htmlAdminsTitle.Name = "htmlAdminsTitle";
            this.htmlAdminsTitle.Size = new System.Drawing.Size(376, 20);
            this.htmlAdminsTitle.TabIndex = 0;
            this.htmlAdminsTitle.Text = "Total Admins";
            // 
            // lblSystemOverview
            // 
            this.lblSystemOverview.AutoSize = true;
            this.lblSystemOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.lblSystemOverview.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSystemOverview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.lblSystemOverview.Location = new System.Drawing.Point(24, 168);
            this.lblSystemOverview.Name = "lblSystemOverview";
            this.lblSystemOverview.Size = new System.Drawing.Size(171, 25);
            this.lblSystemOverview.TabIndex = 3;
            this.lblSystemOverview.Text = "SYSTEM OVERVIEW";
            // 
            // pnlDivider1
            // 
            this.pnlDivider1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(175)))), ((int)(((byte)(205)))));
            this.pnlDivider1.Location = new System.Drawing.Point(24, 156);
            this.pnlDivider1.Name = "pnlDivider1";
            this.pnlDivider1.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider1.TabIndex = 2;
            // 
            // htmlWelcome
            // 
            this.htmlWelcome.BackColor = System.Drawing.Color.Transparent;
            this.htmlWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.htmlWelcome.Location = new System.Drawing.Point(24, 52);
            this.htmlWelcome.Name = "htmlWelcome";
            this.htmlWelcome.Size = new System.Drawing.Size(500, 28);
            this.htmlWelcome.TabIndex = 1;
            this.htmlWelcome.Text = "Welcome Superior Admin 👋";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(155)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 12);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(318, 32);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "👑 SUPER ADMIN DASHBOARD";
            // 
            // SuperAdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Super Admin Dashboard";
            this.Load += new System.EventHandler(this.SuperAdminDashboardForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlActivitiesCard.ResumeLayout(false);
            this.pnlActivitiesCard.PerformLayout();
            this.pnlSalesPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthlySales)).EndInit();
            this.pnlOrdersCard.ResumeLayout(false);
            this.pnlOrdersCard.PerformLayout();
            this.pnlMedicinesCard.ResumeLayout(false);
            this.pnlMedicinesCard.PerformLayout();
            this.pnlCustomersCard.ResumeLayout(false);
            this.pnlCustomersCard.PerformLayout();
            this.pnlAdminsCard.ResumeLayout(false);
            this.pnlAdminsCard.PerformLayout();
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
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlWelcome;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider1;
        private System.Windows.Forms.Label lblSystemOverview;
        private Guna.UI2.WinForms.Guna2Panel pnlAdminsCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlAdminsTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlAdminsValue;
        private Guna.UI2.WinForms.Guna2Panel pnlCustomersCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCustomersValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlCustomersTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlMedicinesCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlMedicinesValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlMedicinesTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlOrdersCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlOrdersValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlOrdersTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider2;
        private System.Windows.Forms.Label lblSalesOverview;
        private Guna.UI2.WinForms.Guna2Panel pnlSalesPanel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMonthlySales;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider3;
        private System.Windows.Forms.Label lblRecentActivities;
        private Guna.UI2.WinForms.Guna2Panel pnlActivitiesCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlActivity1;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlActivity2;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlActivity3;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlActivity4;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlActivity5;
    }
}
