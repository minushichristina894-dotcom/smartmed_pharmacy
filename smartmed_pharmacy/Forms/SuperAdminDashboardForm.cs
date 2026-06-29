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
    /// Form 18 - Super Admin Dashboard (deep teal + gold theme).
    /// OOP - Encapsulation: private fields keep super-admin session and service inside this form.
    /// </summary>
    public partial class SuperAdminDashboardForm : Form
    {
        // OOP - Encapsulation: logged-in super-admin username
        private readonly string loggedInUsername;

        // OOP - Abstraction: dashboard data loaded through ISuperAdminDashboardService
        private readonly ISuperAdminDashboardService superAdminDashboardService;

        public SuperAdminDashboardForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: SuperAdminDashboardService implements ISuperAdminDashboardService
            superAdminDashboardService = PharmacyDataStore.SuperAdminDashboardService;
            ApplyTheme();
        }

        private void SuperAdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            LoadDashboardData();
            SetActiveSideNav(btnNavDashboard);
        }

        private void LoadSideLogo()
        {
            PharmacyLogoHelper.ApplySideNavLogo(picSideLogo, SuperAdminThemeColors.DarkRoyal, htmlSideBrand, htmlSideSub);
        }

        private void ApplyTheme()
        {
            pnlHeader.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            pnlSideNav.FillColor = SuperAdminThemeColors.DarkRoyal;
            pnlMain.FillColor = SuperAdminThemeColors.LightRoyal;
            pnlSideDivider.FillColor = SuperAdminThemeColors.GoldAccent;
            pnlDivider1.FillColor = SuperAdminThemeColors.Divider;
            pnlDivider2.FillColor = SuperAdminThemeColors.Divider;
            pnlDivider3.FillColor = SuperAdminThemeColors.Divider;
            pnlSalesPanel.FillColor = SuperAdminThemeColors.White;
            pnlActivitiesCard.FillColor = SuperAdminThemeColors.White;

            htmlHeaderTitle.ForeColor = SuperAdminThemeColors.White;
            htmlHeaderSuperAdmin.ForeColor = SuperAdminThemeColors.GoldAccent;
            htmlSideBrand.ForeColor = SuperAdminThemeColors.White;
            htmlSideSub.ForeColor = SuperAdminThemeColors.CardBorder;
            htmlWelcome.ForeColor = SuperAdminThemeColors.TextDark;

            lblFormTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblSystemOverview.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblSalesOverview.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblRecentActivities.ForeColor = SuperAdminThemeColors.PrimaryRoyal;

            htmlAdminsTitle.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlCustomersTitle.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlMedicinesTitle.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlOrdersTitle.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlAdminsValue.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlCustomersValue.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlMedicinesValue.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlOrdersValue.ForeColor = SuperAdminThemeColors.PrimaryRoyal;

            htmlActivity1.ForeColor = SuperAdminThemeColors.TextDark;
            htmlActivity2.ForeColor = SuperAdminThemeColors.TextDark;
            htmlActivity3.ForeColor = SuperAdminThemeColors.TextDark;
            htmlActivity4.ForeColor = SuperAdminThemeColors.TextDark;
            htmlActivity5.ForeColor = SuperAdminThemeColors.TextDark;

            pnlActivitiesCard.BorderColor = SuperAdminThemeColors.CardBorder;
            pnlActivitiesCard.BorderThickness = 1;
            pnlActivitiesCard.BorderRadius = 12;
            pnlSalesPanel.BorderColor = SuperAdminThemeColors.CardBorder;
            pnlSalesPanel.BorderThickness = 1;
            pnlSalesPanel.BorderRadius = 12;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblSystemOverview);
            StyleContentLabel(lblSalesOverview);
            StyleContentLabel(lblRecentActivities);

            SuperAdminFormTheme.StyleStatCard(pnlAdminsCard);
            SuperAdminFormTheme.StyleStatCard(pnlCustomersCard);
            SuperAdminFormTheme.StyleStatCard(pnlMedicinesCard);
            SuperAdminFormTheme.StyleStatCard(pnlOrdersCard);

            SuperAdminFormTheme.StyleSideNavButton(btnNavAdmins);
            SuperAdminFormTheme.StyleSideNavButton(btnNavReports);
            SuperAdminFormTheme.StyleSideNavButton(btnNavSettings);
            SuperAdminFormTheme.StyleSideNavActiveButton(btnNavDashboard);
            SuperAdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            ConfigureChart();
        }


        private void LoadDashboardData()
        {
            SuperAdminOverview overview = superAdminDashboardService.GetOverview();
            string displayName = superAdminDashboardService.GetSuperAdminDisplayName(loggedInUsername);

            htmlHeaderSuperAdmin.Text = "ðŸ‘‘ Super Admin";
            htmlWelcome.Text = "Welcome " + displayName + " ðŸ‘‹";

            htmlAdminsTitle.Text = overview.TotalAdmins.Title;
            htmlAdminsValue.Text = overview.TotalAdmins.DisplayValue;
            htmlCustomersTitle.Text = overview.TotalCustomers.Title;
            htmlCustomersValue.Text = overview.TotalCustomers.DisplayValue;
            htmlMedicinesTitle.Text = overview.TotalMedicines.Title;
            htmlMedicinesValue.Text = overview.TotalMedicines.DisplayValue;
            htmlOrdersTitle.Text = overview.TotalOrders.Title;
            htmlOrdersValue.Text = overview.TotalOrders.DisplayValue;

            BindMonthlyChart(overview);
            BindRecentActivities(overview);
        }

        private void BindMonthlyChart(SuperAdminOverview overview)
        {
            chartMonthlySales.Series["Sales"].Points.Clear();

            foreach (MonthlySalesPoint point in overview.MonthlySales)
            {
                DataPoint chartPoint = chartMonthlySales.Series["Sales"].Points.Add((double)point.Amount);
                chartPoint.AxisLabel = point.Month.Substring(0, 3);
                chartPoint.Label = "Rs." + point.Amount.ToString("N0");
            }
        }

        private void BindRecentActivities(SuperAdminOverview overview)
        {
            Guna2HtmlLabel[] activityLabels =
            {
                htmlActivity1,
                htmlActivity2,
                htmlActivity3,
                htmlActivity4,
                htmlActivity5
            };

            for (int index = 0; index < activityLabels.Length; index++)
            {
                if (overview.RecentActivities.Count > index)
                {
                    activityLabels[index].Text = overview.RecentActivities[index].DisplayLine;
                    activityLabels[index].Visible = true;
                }
                else
                {
                    activityLabels[index].Text = string.Empty;
                    activityLabels[index].Visible = false;
                }
            }
        }

        private void ConfigureChart()
        {
            chartMonthlySales.BackColor = SuperAdminThemeColors.White;
            chartMonthlySales.ChartAreas[0].BackColor = SuperAdminThemeColors.White;
            chartMonthlySales.Legends[0].Enabled = false;
            chartMonthlySales.Series["Sales"].ChartType = SeriesChartType.Column;
            chartMonthlySales.Series["Sales"].Color = SuperAdminThemeColors.ChartBlue;
            chartMonthlySales.Palette = ChartColorPalette.BrightPastel;
        }

        private void SetActiveSideNav(Guna2Button activeButton)
        {
            SuperAdminFormTheme.StyleSideNavButton(btnNavAdmins);
            SuperAdminFormTheme.StyleSideNavButton(btnNavReports);
            SuperAdminFormTheme.StyleSideNavButton(btnNavSettings);
            SuperAdminFormTheme.StyleSideNavButton(btnNavDashboard);
            SuperAdminFormTheme.StyleSideNavActiveButton(activeButton);
        }

        private void ShowComingSoon(string pageName)
        {
            MessageBox.Show(
                pageName + " page will open in the next super-admin form.",
                "SmartMed Pharmacy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void StyleContentLabel(Label label)
        {
            label.BackColor = SuperAdminThemeColors.LightRoyal;
            label.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // SUPER ADMIN NAV â€” event handlers wired inside each Guna2Button
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SuperAdminNavigationHelper.OpenDashboard(this, loggedInUsername);
        }

        private void btnNavAdmins_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavAdmins);
            SuperAdminNavigationHelper.OpenManageAdmins(this, loggedInUsername);
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            SuperAdminNavigationHelper.OpenReports(this, loggedInUsername);
        }

        private void btnNavSettings_Click(object sender, EventArgs e)
        {
            SuperAdminNavigationHelper.OpenSettings(this, loggedInUsername);
        }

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
