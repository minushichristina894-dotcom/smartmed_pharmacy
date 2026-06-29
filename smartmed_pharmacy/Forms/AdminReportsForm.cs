using System;
using System.Collections.Generic;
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
    /// Form 16 - Admin Reports (sales, stock, customer order history).
    /// OOP - Encapsulation: private fields keep admin session and report service inside this form.
    /// </summary>
    public partial class AdminReportsForm : Form
    {
        // OOP - Encapsulation: logged-in admin username
        private readonly string loggedInUsername;

        // OOP - Encapsulation: admin role for navigation context
        private readonly UserRole adminRole;

        // OOP - Abstraction: report operations use interface, not concrete list logic
        private readonly IAdminReportService reportService;

        // OOP - Encapsulation: last generated report kept for PDF export
        private AdminReportResult currentReport;

        public AdminReportsForm(string username, UserRole role)
        {
            InitializeComponent();
            loggedInUsername = username;
            adminRole = role;

            // OOP - Polymorphism: AdminReportService implements IAdminReportService
            reportService = PharmacyDataStore.AdminReportService;
            ApplyTheme();
        }

        private void AdminReportsForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindReportTypes();
            SetupReportGrid();
            ConfigureChart();
            InitializeDateRange();
            SetActiveSideNav(btnNavReports);
            htmlHeaderAdmin.Text = "Admin ðŸ‘¨â€ðŸ’¼";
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
            pnlFilterCard.FillColor = AdminThemeColors.White;
            pnlSideDivider.FillColor = AdminThemeColors.LogoInner;
            pnlDivider1.FillColor = AdminThemeColors.Divider;
            pnlDivider2.FillColor = AdminThemeColors.Divider;
            pnlDivider3.FillColor = AdminThemeColors.Divider;

            htmlHeaderTitle.ForeColor = AdminThemeColors.White;
            htmlHeaderAdmin.ForeColor = AdminThemeColors.White;
            htmlSideBrand.ForeColor = AdminThemeColors.White;
            htmlSideSub.ForeColor = AdminThemeColors.CardBorder;

            lblFormTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblReportTypeTitle.ForeColor = AdminThemeColors.TextDark;
            lblDateRangeTitle.ForeColor = AdminThemeColors.TextDark;
            lblFromTitle.ForeColor = AdminThemeColors.TextDark;
            lblToTitle.ForeColor = AdminThemeColors.TextDark;
            lblSummaryTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblChartTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblTableTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            htmlExtraInfo.ForeColor = AdminThemeColors.TextMuted;

            htmlCard1Title.ForeColor = AdminThemeColors.TextMuted;
            htmlCard2Title.ForeColor = AdminThemeColors.TextMuted;
            htmlCard3Title.ForeColor = AdminThemeColors.TextMuted;
            htmlCard4Title.ForeColor = AdminThemeColors.TextMuted;
            htmlCard1Value.ForeColor = AdminThemeColors.PrimaryTeal;
            htmlCard2Value.ForeColor = AdminThemeColors.PrimaryTeal;
            htmlCard3Value.ForeColor = AdminThemeColors.PrimaryTeal;
            htmlCard4Value.ForeColor = AdminThemeColors.PrimaryTeal;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblSummaryTitle);
            StyleContentLabel(lblChartTitle);
            StyleContentLabel(lblTableTitle);

            AdminFormTheme.StyleStatCard(pnlCard1);
            AdminFormTheme.StyleStatCard(pnlCard2);
            AdminFormTheme.StyleStatCard(pnlCard3);
            AdminFormTheme.StyleStatCard(pnlCard4);

            AdminFormTheme.StyleSideNavButton(btnNavDashboard);
            AdminFormTheme.StyleSideNavButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavButton(btnNavOrders);
            AdminFormTheme.StyleSideNavActiveButton(btnNavReports);
            AdminFormTheme.StyleSideNavButton(btnNavSettings);
            AdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            AdminFormTheme.StylePrimaryButton(btnGenerateReport);
            AdminFormTheme.StyleAccentButton(btnExportPdf);

            StyleComboBox(cmbReportType);
            StyleDatePicker(dtpFrom);
            StyleDatePicker(dtpTo);
            StyleReportGrid();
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
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
        }

        private void SetupReportGrid()
        {
            dgvReports.AutoGenerateColumns = false;
            dgvReports.Columns.Clear();
        }

        private void ConfigureChart()
        {
            salesChart.BackColor = AdminThemeColors.White;
            salesChart.ChartAreas[0].BackColor = AdminThemeColors.White;
            salesChart.Legends[0].Enabled = false;
            salesChart.Series["ReportData"].ChartType = SeriesChartType.Column;
            salesChart.Series["ReportData"].Color = AdminThemeColors.AccentTeal;
            salesChart.Palette = ChartColorPalette.SeaGreen;
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // REPORT BUTTONS â€” event handlers wired inside each Guna2Button
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        /// <summary>
        /// GENERATE REPORT â€” builds sales, stock, or customer history based on combo selection.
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
                currentReport = reportService.GenerateReport(reportType, dtpFrom.Value, dtpTo.Value);
                BindReportSummary(currentReport);
                BindReportChart(currentReport);
                BindReportTable(currentReport);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// EXPORT PDF â€” saves the current report using the PDF exporter interface.
        /// OOP - Polymorphism: IAdminReportExporter can be swapped without changing the form.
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
                dialog.FileName = "SmartMed_" + currentReport.Header.ReportType.Replace(" ", string.Empty) + ".pdf";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    reportService.ExportReportPdf(dialog.FileName, currentReport);
                    MessageBox.Show(
                        "Report exported successfully.",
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

        private void BindReportSummary(AdminReportResult report)
        {
            AdminReportSummary summary = report.Summary;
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
            lblTableTitle.Text = report.TableTitle;
        }

        private void BindReportChart(AdminReportResult report)
        {
            salesChart.Series["ReportData"].Points.Clear();

            foreach (AdminReportChartPoint point in report.ChartPoints)
            {
                DataPoint chartPoint = salesChart.Series["ReportData"].Points.Add((double)point.Value);
                chartPoint.AxisLabel = point.Label;
                chartPoint.Label = point.Value.ToString("0.##");
            }
        }

        private void BindReportTable(AdminReportResult report)
        {
            dgvReports.Columns.Clear();
            dgvReports.DataSource = null;

            if (report.SalesRows.Count > 0)
            {
                dgvReports.Columns.Add(BuildGridColumn("ColDate", "Date", "DisplayDate", 80));
                dgvReports.Columns.Add(BuildGridColumn("ColMedicine", "Medicine", "Medicine", 180));
                dgvReports.Columns.Add(BuildGridColumn("ColQty", "Qty", "Quantity", 70));
                dgvReports.Columns.Add(BuildGridColumn("ColAmount", "Amount", "DisplayAmount", 110));
                dgvReports.DataSource = report.SalesRows;
                return;
            }

            if (report.StockRows.Count > 0)
            {
                dgvReports.Columns.Add(BuildGridColumn("ColMedicine", "Medicine", "MedicineName", 180));
                dgvReports.Columns.Add(BuildGridColumn("ColStock", "Current Stock", "CurrentStock", 110));
                dgvReports.Columns.Add(BuildGridColumn("ColStatus", "Status", "StockStatus", 110));
                dgvReports.Columns.Add(BuildGridColumn("ColExpiry", "Expiry", "ExpiryDate", 110));
                dgvReports.DataSource = report.StockRows;
                return;
            }

            if (report.CustomerOrderRows.Count > 0)
            {
                dgvReports.Columns.Add(BuildGridColumn("ColCustomer", "Customer", "CustomerName", 140));
                dgvReports.Columns.Add(BuildGridColumn("ColOrderId", "Order ID", "OrderID", 80));
                dgvReports.Columns.Add(BuildGridColumn("ColMedicines", "Medicines", "Medicines", 180));
                dgvReports.Columns.Add(BuildGridColumn("ColAmount", "Amount", "DisplayAmount", 100));
                dgvReports.Columns.Add(BuildGridColumn("ColStatus", "Status", "OrderStatus", 120));
                dgvReports.DataSource = report.CustomerOrderRows;
            }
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

        private void SetActiveSideNav(Guna2Button activeButton)
        {
            AdminFormTheme.StyleSideNavButton(btnNavDashboard);
            AdminFormTheme.StyleSideNavButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavButton(btnNavOrders);
            AdminFormTheme.StyleSideNavButton(btnNavReports);
            AdminFormTheme.StyleSideNavButton(btnNavSettings);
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

        private static void StyleComboBox(Guna2ComboBox comboBox)
        {
            comboBox.BorderColor = AdminThemeColors.CardBorder;
            comboBox.FocusedColor = AdminThemeColors.PrimaryTeal;
            comboBox.ForeColor = AdminThemeColors.TextDark;
            comboBox.Font = new Font("Segoe UI", 10F);
        }

        private static void StyleDatePicker(Guna2DateTimePicker picker)
        {
            picker.BorderColor = AdminThemeColors.CardBorder;
            picker.FocusedColor = AdminThemeColors.PrimaryTeal;
            picker.ForeColor = AdminThemeColors.TextDark;
            picker.Font = new Font("Segoe UI", 10F);
        }

        private void StyleReportGrid()
        {
            dgvReports.BackgroundColor = AdminThemeColors.White;
            dgvReports.BorderStyle = BorderStyle.None;
            dgvReports.GridColor = AdminThemeColors.CardBorder;
            dgvReports.ThemeStyle.HeaderStyle.BackColor = AdminThemeColors.PrimaryTeal;
            dgvReports.ThemeStyle.HeaderStyle.ForeColor = AdminThemeColors.White;
            dgvReports.ThemeStyle.RowsStyle.BackColor = AdminThemeColors.White;
            dgvReports.ThemeStyle.AlternatingRowsStyle.BackColor = AdminThemeColors.LightMint;
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavDashboard);
            AdminNavigationHelper.OpenDashboard(this, loggedInUsername, adminRole);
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
