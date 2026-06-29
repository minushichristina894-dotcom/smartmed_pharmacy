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
    /// Form 20 - Super Admin System Reports (blue + gold super-admin theme).
    /// OOP - Encapsulation: private fields keep session, service, and last report inside this form.
    /// </summary>
    public partial class SuperAdminReportsForm : Form
    {
        // OOP - Encapsulation: logged-in super-admin username
        private readonly string loggedInUsername;

        // OOP - Abstraction: system reports use interface, not repository details
        private readonly ISuperAdminReportService reportService;

        // OOP - Encapsulation: last generated report kept for PDF export
        private SuperAdminReportResult currentReport;

        public SuperAdminReportsForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: SuperAdminReportService implements ISuperAdminReportService
            reportService = PharmacyDataStore.SuperAdminReportService;
            ApplyTheme();
        }

        private void SuperAdminReportsForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindReportTypes();
            ConfigureChart();
            InitializeDateRange();
            SetActiveSideNav(btnNavReports);
            htmlHeaderSuperAdmin.Text = "ðŸ‘‘ Super Admin";
            ApplyTheme();
            LoadDefaultReport();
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

            htmlHeaderTitle.ForeColor = SuperAdminThemeColors.White;
            htmlHeaderSuperAdmin.ForeColor = SuperAdminThemeColors.GoldAccent;
            htmlSideBrand.ForeColor = SuperAdminThemeColors.White;
            htmlSideSub.ForeColor = SuperAdminThemeColors.CardBorder;

            lblFormTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblReportTypeTitle.ForeColor = SuperAdminThemeColors.TextDark;
            lblDateRangeTitle.ForeColor = SuperAdminThemeColors.TextDark;
            lblFromTitle.ForeColor = SuperAdminThemeColors.TextDark;
            lblToTitle.ForeColor = SuperAdminThemeColors.TextDark;
            lblSummaryTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblChartTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblChartSubtitle.ForeColor = SuperAdminThemeColors.TextMuted;

            htmlCard1Title.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlCard2Title.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlCard3Title.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlCard4Title.ForeColor = SuperAdminThemeColors.TextMuted;
            htmlCard1Value.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlCard2Value.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlCard3Value.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlCard4Value.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlExtraInfo.ForeColor = SuperAdminThemeColors.TextMuted;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblSummaryTitle);
            StyleContentLabel(lblChartTitle);

            SuperAdminFormTheme.StyleStatCard(pnlFilterCard);
            SuperAdminFormTheme.StyleStatCard(pnlChartCard);
            SuperAdminFormTheme.StyleSummaryCard(pnlCard1);
            SuperAdminFormTheme.StyleSummaryCard(pnlCard2);
            SuperAdminFormTheme.StyleSummaryCard(pnlCard3);
            SuperAdminFormTheme.StyleSummaryCard(pnlCard4);

            pnlOptionsBox.FillColor = Color.FromArgb(245, 250, 255);
            pnlOptionsBox.BorderColor = SuperAdminThemeColors.CardBorder;
            pnlOptionsBox.BorderThickness = 1;
            pnlOptionsBox.BorderRadius = 10;

            SuperAdminFormTheme.StyleSideNavButton(btnNavDashboard);
            SuperAdminFormTheme.StyleSideNavButton(btnNavAdmins);
            SuperAdminFormTheme.StyleSideNavActiveButton(btnNavReports);
            SuperAdminFormTheme.StyleSideNavButton(btnNavSettings);
            SuperAdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            SuperAdminFormTheme.StyleReportActionButton(btnGenerateReport);
            SuperAdminFormTheme.StyleReportExportButton(btnExportPdf);

            StyleComboBox(cmbReportType);
            StyleDatePicker(dtFrom);
            StyleDatePicker(dtTo);
        }


        private void BindReportTypes()
        {
            cmbReportType.Items.Clear();
            foreach (string reportType in reportService.GetReportTypes())
            {
                cmbReportType.Items.Add(reportType);
            }

            if (cmbReportType.Items.Count > 0)
            {
                cmbReportType.SelectedIndex = 0;
            }
        }

        private void InitializeDateRange()
        {
            dtTo.Value = DateTime.Today;
            dtFrom.Value = DateTime.Today.AddMonths(-6);
        }

        private void ConfigureChart()
        {
            systemChart.BackColor = SuperAdminThemeColors.White;
            systemChart.BorderlineColor = Color.Transparent;
            systemChart.AntiAliasing = AntiAliasingStyles.All;
            systemChart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            ChartArea area = systemChart.ChartAreas[0];
            area.BackColor = SuperAdminThemeColors.White;
            area.BorderColor = Color.Transparent;
            area.AxisX.Title = string.Empty;
            area.AxisY.Title = string.Empty;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            area.AxisX.LineColor = SuperAdminThemeColors.CardBorder;
            area.AxisY.LineColor = SuperAdminThemeColors.CardBorder;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(232, 240, 248);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(232, 240, 248);
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;

            systemChart.Legends[0].Enabled = false;
            Series series = systemChart.Series["SystemData"];
            series.ChartType = SeriesChartType.Column;
            series.Color = SuperAdminThemeColors.ChartBlue;
            series.IsValueShownAsLabel = false;
            series["PointWidth"] = "0.65";
            series.BorderWidth = 0;
        }

        /// <summary>Loads a default sales overview so the page looks complete on open.</summary>
        private void LoadDefaultReport()
        {
            try
            {
                currentReport = reportService.GenerateReport(
                    SuperAdminReportService.SalesOverviewType,
                    dtFrom.Value,
                    dtTo.Value);
                BindReportSummary(currentReport);
                BindReportChart(currentReport);
            }
            catch
            {
                // Keep empty state if demo data is unavailable.
            }
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // REPORT BUTTONS â€” event handlers wired inside each Guna2Button
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        /// <summary>
        /// GENERATE REPORT â€” builds system-wide sales, admin, order, or growth report.
        /// OOP - Polymorphism: one service method returns different report shapes by type.
        /// </summary>
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                string reportType = cmbReportType.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(reportType))
                {
                    throw new ArgumentException("Please select a report type.");
                }

                // OOP - Abstraction: form asks service for data, not raw order lists
                currentReport = reportService.GenerateReport(reportType, dtFrom.Value, dtTo.Value);
                BindReportSummary(currentReport);
                BindReportChart(currentReport);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// EXPORT PDF â€” saves the current system report using the PDF exporter interface.
        /// OOP - Polymorphism: ISuperAdminReportExporter can be swapped without changing the form.
        /// </summary>
        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            if (currentReport == null)
            {
                MessageBox.Show(
                    "Please generate a report before exporting to PDF.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "PDF files (*.pdf)|*.pdf";
                dialog.FileName = "SmartMed_System_" + currentReport.Header.ReportType.Replace(" ", string.Empty) + ".pdf";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    reportService.ExportReportPdf(dialog.FileName, currentReport);
                    MessageBox.Show(
                        "System report exported successfully.",
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BindReportSummary(SuperAdminReportResult report)
        {
            SuperAdminReportSummary summary = report.Summary;
            htmlCard1Title.Text = summary.Card1Title;
            htmlCard1Value.Text = summary.Card1Value;
            htmlCard2Title.Text = summary.Card2Title;
            htmlCard2Value.Text = summary.Card2Value;
            htmlCard3Title.Text = summary.Card3Title;
            htmlCard3Value.Text = summary.Card3Value;
            htmlCard4Title.Text = summary.Card4Title;
            htmlCard4Value.Text = summary.Card4Value;
            htmlExtraInfo.Text = summary.ExtraInfo ?? string.Empty;
            lblChartTitle.Text = report.ChartTitle;
            lblChartSubtitle.Text = "Monthly business overview across the full SmartMed system";
        }

        private void BindReportChart(SuperAdminReportResult report)
        {
            systemChart.Series["SystemData"].Points.Clear();

            Color[] barColors =
            {
                SuperAdminThemeColors.ChartBlue,
                SuperAdminThemeColors.PrimaryRoyal,
                Color.FromArgb(65, 145, 185),
                Color.FromArgb(41, 128, 185),
                SuperAdminThemeColors.GoldAccent,
                Color.FromArgb(52, 152, 219)
            };

            int colorIndex = 0;
            foreach (SuperAdminReportChartPoint point in report.ChartPoints)
            {
                DataPoint chartPoint = systemChart.Series["SystemData"].Points.Add((double)point.Value);
                chartPoint.AxisLabel = point.Label;
                chartPoint.Color = barColors[colorIndex % barColors.Length];
                colorIndex++;
            }
        }

        private void SetActiveSideNav(Guna2Button activeButton)
        {
            SuperAdminFormTheme.StyleSideNavButton(btnNavDashboard);
            SuperAdminFormTheme.StyleSideNavButton(btnNavAdmins);
            SuperAdminFormTheme.StyleSideNavButton(btnNavReports);
            SuperAdminFormTheme.StyleSideNavButton(btnNavSettings);
            SuperAdminFormTheme.StyleSideNavActiveButton(activeButton);
        }

        private static void StyleContentLabel(Label label)
        {
            label.BackColor = SuperAdminThemeColors.LightRoyal;
            label.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
        }

        private static void StyleComboBox(Guna2ComboBox comboBox)
        {
            comboBox.FillColor = SuperAdminThemeColors.White;
            comboBox.BorderColor = SuperAdminThemeColors.CardBorder;
            comboBox.BorderRadius = 8;
            comboBox.FocusedColor = SuperAdminThemeColors.PrimaryRoyal;
            comboBox.ForeColor = SuperAdminThemeColors.TextDark;
            comboBox.Font = new Font("Segoe UI", 10F);
        }

        private static void StyleDatePicker(Guna2DateTimePicker picker)
        {
            picker.FillColor = SuperAdminThemeColors.White;
            picker.BorderColor = SuperAdminThemeColors.CardBorder;
            picker.BorderRadius = 8;
            picker.FocusedColor = SuperAdminThemeColors.PrimaryRoyal;
            picker.ForeColor = SuperAdminThemeColors.TextDark;
            picker.Font = new Font("Segoe UI", 10F);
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
            SuperAdminNavigationHelper.OpenManageAdmins(this, loggedInUsername);
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavReports);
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
