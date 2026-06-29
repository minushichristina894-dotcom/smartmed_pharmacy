using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 12 - Admin Dashboard (teal admin theme, separate from customer green theme).
    /// OOP - Encapsulation: private fields keep admin username and dashboard service inside this form.
    /// </summary>
    public partial class AdminDashboardForm : Form
    {
        // OOP - Encapsulation: logged-in admin username
        private readonly string loggedInUsername;

        // OOP - Encapsulation: admin role for header display
        private readonly UserRole adminRole;

        // OOP - Abstraction: dashboard data loaded through IAdminDashboardService
        private readonly IAdminDashboardService adminDashboardService;

        public AdminDashboardForm(string username, UserRole role)
        {
            InitializeComponent();
            loggedInUsername = username;
            adminRole = role;

            // OOP - Polymorphism: AdminDashboardService implements IAdminDashboardService
            adminDashboardService = PharmacyDataStore.AdminDashboardService;
            ApplyTheme();
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            LoadDashboardData();
            SetActiveSideNav(btnNavDashboard);
        }

        private void LoadSideLogo()
        {
            PharmacyLogoHelper.ApplySideNavLogo(picSideLogo, AdminThemeColors.DarkTeal, htmlSideBrand, htmlSideSub);
        }

        private void ApplyTheme()
        {
            pnlHeader.FillColor = AdminThemeColors.PrimaryTeal;
            pnlSideNav.FillColor = AdminThemeColors.DarkTeal;
            pnlMain.FillColor = AdminThemeColors.LightMint;
            pnlSideDivider.FillColor = AdminThemeColors.LogoInner;
            pnlDivider1.FillColor = AdminThemeColors.Divider;
            pnlDivider2.FillColor = AdminThemeColors.Divider;
            pnlDivider3.FillColor = AdminThemeColors.Divider;
            pnlDivider4.FillColor = AdminThemeColors.Divider;
            pnlSalesPanel.FillColor = AdminThemeColors.White;
            pnlOrderStatus.FillColor = AdminThemeColors.White;
            pnlBarLegend.FillColor = AdminThemeColors.White;

            htmlHeaderTitle.ForeColor = AdminThemeColors.White;
            htmlHeaderAdmin.ForeColor = AdminThemeColors.White;
            htmlSideBrand.ForeColor = AdminThemeColors.White;
            htmlSideSub.ForeColor = AdminThemeColors.CardBorder;
            htmlWelcome.ForeColor = AdminThemeColors.TextDark;

            lblFormTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblQuickStats.ForeColor = AdminThemeColors.PrimaryTeal;
            lblSalesAnalysis.ForeColor = AdminThemeColors.PrimaryTeal;
            lblOrderStatusTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblRecentOrdersTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblMedicineSalesTitle.ForeColor = AdminThemeColors.TextDark;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblQuickStats);
            StyleContentLabel(lblSalesAnalysis);
            StyleContentLabel(lblOrderStatusTitle);
            StyleContentLabel(lblRecentOrdersTitle);

            AdminFormTheme.StyleStatCard(pnlTotalSalesCard);
            AdminFormTheme.StyleStatCard(pnlMedicineStockCard);
            AdminFormTheme.StyleStatCard(pnlActiveOrdersCard);
            AdminFormTheme.StyleStatCard(pnlCustomersCard);

            AdminFormTheme.StyleSideNavButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavButton(btnNavOrders);
            AdminFormTheme.StyleSideNavButton(btnNavReports);
            AdminFormTheme.StyleSideNavButton(btnNavSettings);
            AdminFormTheme.StyleSideNavActiveButton(btnNavDashboard);
            AdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            StyleOrdersGrid();
            ConfigureChart();
        }


        private void LoadDashboardData()
        {
            AdminDashboardOverview overview = adminDashboardService.GetOverview();

            htmlHeaderAdmin.Text = adminDashboardService.GetAdminDisplayName(loggedInUsername) + " ðŸ‘¨â€ðŸ’¼";
            htmlWelcome.Text = "Welcome Back " + adminDashboardService.GetAdminDisplayName(loggedInUsername) + " ðŸ‘‹";

            htmlTotalSalesTitle.Text = overview.TotalSales.Title;
            htmlTotalSalesValue.Text = overview.TotalSales.DisplayValue;
            htmlMedicineStockTitle.Text = overview.MedicineStock.Title;
            htmlMedicineStockValue.Text = overview.MedicineStock.DisplayValue;
            htmlActiveOrdersTitle.Text = overview.ActiveOrders.Title;
            htmlActiveOrdersValue.Text = overview.ActiveOrders.DisplayValue;
            htmlCustomersTitle.Text = overview.TotalCustomers.Title;
            htmlCustomersValue.Text = overview.TotalCustomers.DisplayValue;

            BindCategoryChart(overview);
            BindCategoryBars(overview);
            BindOrderStatus(overview);
            BindRecentOrders(overview);
        }

        private void BindCategoryChart(AdminDashboardOverview overview)
        {
            chartCategorySales.Series["Sales"].Points.Clear();

            foreach (CategorySalesShare share in overview.CategorySales)
            {
                DataPoint point = chartCategorySales.Series["Sales"].Points.Add((double)share.Percentage);
                point.AxisLabel = share.Category;
                point.LegendText = share.Category;
            }
        }

        private void BindCategoryBars(AdminDashboardOverview overview)
        {
            BindSingleBar(htmlBarLabel1, pnlBar1, htmlBarPercent1, overview, 0);
            BindSingleBar(htmlBarLabel2, pnlBar2, htmlBarPercent2, overview, 1);
            BindSingleBar(htmlBarLabel3, pnlBar3, htmlBarPercent3, overview, 2);
            BindSingleBar(htmlBarLabel4, pnlBar4, htmlBarPercent4, overview, 3);
        }

        private static void BindSingleBar(
            Guna2HtmlLabel label,
            Guna2Panel bar,
            Guna2HtmlLabel percentLabel,
            AdminDashboardOverview overview,
            int index)
        {
            if (overview.CategorySales.Count <= index)
            {
                label.Text = string.Empty;
                bar.Width = 0;
                percentLabel.Text = string.Empty;
                return;
            }

            CategorySalesShare share = overview.CategorySales[index];
            label.Text = share.Category;
            bar.Width = Math.Max(40, (int)(share.Percentage * 2.2m));
            percentLabel.Text = share.Percentage.ToString("0") + "%";
        }

        private void BindOrderStatus(AdminDashboardOverview overview)
        {
            if (overview.OrderStatusBreakdown.Count > 0)
            {
                htmlStatusPending.Text = overview.OrderStatusBreakdown[0].Label + "          " +
                    overview.OrderStatusBreakdown[0].Badge + " " + overview.OrderStatusBreakdown[0].Count;
            }

            if (overview.OrderStatusBreakdown.Count > 1)
            {
                htmlStatusReady.Text = overview.OrderStatusBreakdown[1].Label + "     " +
                    overview.OrderStatusBreakdown[1].Badge + " " + overview.OrderStatusBreakdown[1].Count;
            }

            if (overview.OrderStatusBreakdown.Count > 2)
            {
                htmlStatusDelivered.Text = overview.OrderStatusBreakdown[2].Label + "        " +
                    overview.OrderStatusBreakdown[2].Badge + " " + overview.OrderStatusBreakdown[2].Count;
            }
        }

        private void BindRecentOrders(AdminDashboardOverview overview)
        {
            dgvRecentOrders.DataSource = null;
            dgvRecentOrders.DataSource = overview.RecentOrders;
        }

        private void ConfigureChart()
        {
            chartCategorySales.BackColor = AdminThemeColors.White;
            chartCategorySales.ChartAreas[0].BackColor = AdminThemeColors.White;
            chartCategorySales.Legends[0].BackColor = AdminThemeColors.White;
            chartCategorySales.Series["Sales"].ChartType = SeriesChartType.Pie;
            chartCategorySales.Series["Sales"]["PieLabelStyle"] = "Disabled";
            chartCategorySales.Palette = ChartColorPalette.SeaGreen;
        }

        private void SetupOrdersGrid()
        {
            dgvRecentOrders.AutoGenerateColumns = false;
            dgvRecentOrders.Columns.Clear();
            dgvRecentOrders.Columns.Add(BuildGridColumn("ColOrderId", "Order ID", "DisplayOrderId", 100));
            dgvRecentOrders.Columns.Add(BuildGridColumn("ColCustomer", "Customer", "CustomerName", 140));
            dgvRecentOrders.Columns.Add(BuildGridColumn("ColAmount", "Amount", "DisplayAmount", 120));
            dgvRecentOrders.Columns.Add(BuildGridColumn("ColStatus", "Status", "StatusLabel", 160));
        }

        private static DataGridViewTextBoxColumn BuildGridColumn(string name, string header, string dataProperty, int width)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = dataProperty,
                Width = width,
                ReadOnly = true
            };
        }

        private void StyleOrdersGrid()
        {
            dgvRecentOrders.BackgroundColor = AdminThemeColors.White;
            dgvRecentOrders.BorderStyle = BorderStyle.None;
            dgvRecentOrders.GridColor = AdminThemeColors.CardBorder;
            dgvRecentOrders.ThemeStyle.HeaderStyle.BackColor = AdminThemeColors.PrimaryTeal;
            dgvRecentOrders.ThemeStyle.HeaderStyle.ForeColor = AdminThemeColors.White;
            dgvRecentOrders.ThemeStyle.RowsStyle.BackColor = AdminThemeColors.White;
            dgvRecentOrders.ThemeStyle.AlternatingRowsStyle.BackColor = AdminThemeColors.LightMint;
        }

        private void SetActiveSideNav(Guna2Button activeButton)
        {
            AdminFormTheme.StyleSideNavButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavButton(btnNavOrders);
            AdminFormTheme.StyleSideNavButton(btnNavReports);
            AdminFormTheme.StyleSideNavButton(btnNavSettings);
            AdminFormTheme.StyleSideNavButton(btnNavDashboard);
            AdminFormTheme.StyleSideNavActiveButton(activeButton);
        }

        private void ShowComingSoon(string pageName)
        {
            MessageBox.Show(
                pageName + " page will open in the next admin form.",
                "SmartMed Pharmacy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void StyleContentLabel(Label label)
        {
            label.BackColor = AdminThemeColors.LightMint;
            label.ForeColor = AdminThemeColors.PrimaryTeal;
        }

        private void AdminDashboardForm_Shown(object sender, EventArgs e)
        {
            SetupOrdersGrid();
            LoadDashboardData();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavDashboard);
        }

        private void btnNavMedicines_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavMedicines);
            Close();
            using (AdminMedicineStockForm stockForm = new AdminMedicineStockForm(loggedInUsername, adminRole))
            {
                stockForm.ShowDialog();
            }
        }

        private void btnNavCustomers_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavCustomers);
            Close();
            using (AdminCustomerManagementForm customerForm = new AdminCustomerManagementForm(loggedInUsername, adminRole))
            {
                customerForm.ShowDialog();
            }
        }

        private void btnNavOrders_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOrders);
            Close();
            using (AdminOrderManagementForm orderForm = new AdminOrderManagementForm(loggedInUsername, adminRole))
            {
                orderForm.ShowDialog();
            }
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavReports);
            Close();
            using (AdminReportsForm reportsForm = new AdminReportsForm(loggedInUsername, adminRole))
            {
                reportsForm.ShowDialog();
            }
        }

        private void btnNavSettings_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavSettings);
            Close();
            using (AdminSettingsForm settingsForm = new AdminSettingsForm(loggedInUsername, adminRole))
            {
                settingsForm.ShowDialog();
            }
        }

        // OOP - Encapsulation: closes admin dashboard and returns to login
        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "SmartMed Pharmacy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
