using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 15 - Admin Order Management (teal admin theme).
    /// OOP - Encapsulation: private fields keep admin session and order service inside this form.
    /// </summary>
    public partial class AdminOrderManagementForm : Form
    {
        // OOP - Encapsulation: logged-in admin username
        private readonly string loggedInUsername;

        // OOP - Encapsulation: admin role for navigation context
        private readonly UserRole adminRole;

        // OOP - Abstraction: order operations use interface, not list details
        private readonly IAdminOrderService orderService;

        // OOP - Encapsulation: selected order id for view and status update
        private int selectedOrderId;

        public AdminOrderManagementForm(string username, UserRole role)
        {
            InitializeComponent();
            loggedInUsername = username;
            adminRole = role;

            // OOP - Polymorphism: AdminOrderService implements IAdminOrderService
            orderService = PharmacyDataStore.AdminOrderService;
            ApplyTheme();
        }

        private void AdminOrderManagementForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindStatusFilter();
            BindOrderStatusOptions();
            SetupOrderGrid();
            BindOrderGrid();
            ClearDetailsPanel();
            SetActiveSideNav(btnNavOrders);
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
            pnlSearch.FillColor = AdminThemeColors.White;
            pnlDetailsCard.FillColor = AdminThemeColors.White;
            pnlActionButtons.FillColor = AdminThemeColors.LightMint;
            pnlSideDivider.FillColor = AdminThemeColors.LogoInner;
            pnlDivider.FillColor = AdminThemeColors.Divider;

            htmlHeaderTitle.ForeColor = AdminThemeColors.White;
            htmlHeaderAdmin.ForeColor = AdminThemeColors.White;
            htmlSideBrand.ForeColor = AdminThemeColors.White;
            htmlSideSub.ForeColor = AdminThemeColors.CardBorder;

            lblFormTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblSearchTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblFilterTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblOrderListTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblDetailsTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblOrderIdTitle.ForeColor = AdminThemeColors.TextDark;
            lblCustomerTitle.ForeColor = AdminThemeColors.TextDark;
            lblMedicinesTitle.ForeColor = AdminThemeColors.TextDark;
            lblTotalTitle.ForeColor = AdminThemeColors.TextDark;
            lblPaymentTitle.ForeColor = AdminThemeColors.TextDark;
            lblOrderStatusTitle.ForeColor = AdminThemeColors.TextDark;

            htmlOrderId.ForeColor = AdminThemeColors.TextDark;
            htmlCustomerName.ForeColor = AdminThemeColors.TextDark;
            htmlMedicines.ForeColor = AdminThemeColors.TextDark;
            htmlTotalAmount.ForeColor = AdminThemeColors.PrimaryTeal;
            htmlPaymentStatus.ForeColor = AdminThemeColors.TextDark;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblSearchTitle);
            StyleContentLabel(lblFilterTitle);
            StyleContentLabel(lblOrderListTitle);
            StyleContentLabel(lblDetailsTitle);

            AdminFormTheme.StyleSideNavButton(btnNavDashboard);
            AdminFormTheme.StyleSideNavButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavActiveButton(btnNavOrders);
            AdminFormTheme.StyleSideNavButton(btnNavReports);
            AdminFormTheme.StyleSideNavButton(btnNavSettings);
            AdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            AdminFormTheme.StylePrimaryButton(btnViewOrder);
            AdminFormTheme.StyleAccentButton(btnUpdateStatus);

            StyleTextBox(txtSearchOrder);
            StyleComboBox(cmbStatusFilter);
            StyleComboBox(cmbOrderStatus);
            StyleOrderGrid();
        }


        private void BindStatusFilter()
        {
            cmbStatusFilter.Items.Clear();
            foreach (string option in orderService.GetStatusFilterOptions())
            {
                cmbStatusFilter.Items.Add(option);
            }

            if (cmbStatusFilter.Items.Count > 0)
            {
                cmbStatusFilter.SelectedIndex = 0;
            }
        }

        private void BindOrderStatusOptions()
        {
            cmbOrderStatus.Items.Clear();
            foreach (string option in orderService.GetOrderStatusOptions())
            {
                cmbOrderStatus.Items.Add(option);
            }
        }

        private void SetupOrderGrid()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add(BuildGridColumn("ColId", "ID", "Id", 60));
            dgvOrders.Columns.Add(BuildGridColumn("ColCustomer", "Customer", "Customer", 120));
            dgvOrders.Columns.Add(BuildGridColumn("ColAmount", "Amount", "Amount", 90));
            dgvOrders.Columns.Add(BuildGridColumn("ColStatus", "Status", "Status", 100));
            dgvOrders.Columns.Add(BuildGridColumn("ColDate", "Date", "Date", 80));
            dgvOrders.Columns.Add(BuildHiddenColumn("ColRawId", "Id", "Id"));
        }

        private void BindOrderGrid()
        {
            // OOP - Abstraction: READ â€” grid binds to service rows, not raw PharmacyOrder list
            string filter = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
            List<AdminOrderRow> rows = orderService.SearchOrders(txtSearchOrder.Text, filter);
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = rows;

            if (rows.Count > 0 && selectedOrderId > 0)
            {
                SelectOrderRow(selectedOrderId);
            }
        }

        private void SelectOrderRow(int orderId)
        {
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                AdminOrderRow orderRow = row.DataBoundItem as AdminOrderRow;
                if (orderRow != null && orderRow.Id == orderId)
                {
                    row.Selected = true;
                    dgvOrders.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void LoadSelectedOrderToPanel()
        {
            AdminOrderDetail detail = orderService.GetOrderDetail(selectedOrderId);
            if (detail == null)
            {
                return;
            }

            htmlOrderId.Text = "#" + detail.OrderID;
            htmlCustomerName.Text = detail.CustomerName;
            htmlMedicines.Text = detail.Medicines.Replace(Environment.NewLine, "<br/>");
            htmlTotalAmount.Text = "Rs." + detail.TotalAmount.ToString("0.##");
            htmlPaymentStatus.Text = detail.PaymentStatus;
            SelectOrderStatusCombo(detail.OrderStatusValue);
        }

        private void SelectOrderStatusCombo(OrderStatus status)
        {
            string statusText;
            switch (status)
            {
                case OrderStatus.ReadyForPickup:
                    statusText = "Ready for Pickup";
                    break;
                case OrderStatus.Delivered:
                    statusText = "Delivered";
                    break;
                default:
                    statusText = "Pending";
                    break;
            }

            cmbOrderStatus.SelectedItem = statusText;
            if (cmbOrderStatus.SelectedIndex < 0 && cmbOrderStatus.Items.Count > 0)
            {
                cmbOrderStatus.SelectedIndex = 0;
            }
        }

        private void ClearDetailsPanel()
        {
            selectedOrderId = 0;
            htmlOrderId.Text = string.Empty;
            htmlCustomerName.Text = string.Empty;
            htmlMedicines.Text = string.Empty;
            htmlTotalAmount.Text = string.Empty;
            htmlPaymentStatus.Text = string.Empty;

            if (cmbOrderStatus.Items.Count > 0)
            {
                cmbOrderStatus.SelectedIndex = 0;
            }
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

        private static DataGridViewTextBoxColumn BuildHiddenColumn(string name, string header, string dataProperty)
        {
            DataGridViewTextBoxColumn column = BuildGridColumn(name, header, dataProperty, 0);
            column.Visible = false;
            return column;
        }

        private static void StyleContentLabel(Label label)
        {
            label.BackColor = AdminThemeColors.LightMint;
            label.ForeColor = AdminThemeColors.PrimaryTeal;
        }

        private static void StyleTextBox(Guna2TextBox textBox)
        {
            textBox.BorderColor = AdminThemeColors.CardBorder;
            textBox.FocusedState.BorderColor = AdminThemeColors.PrimaryTeal;
            textBox.ForeColor = AdminThemeColors.TextDark;
            textBox.Font = new Font("Segoe UI", 10F);
        }

        private static void StyleComboBox(Guna2ComboBox comboBox)
        {
            comboBox.BorderColor = AdminThemeColors.CardBorder;
            comboBox.FocusedColor = AdminThemeColors.PrimaryTeal;
            comboBox.ForeColor = AdminThemeColors.TextDark;
            comboBox.Font = new Font("Segoe UI", 10F);
        }

        private void StyleOrderGrid()
        {
            dgvOrders.BackgroundColor = AdminThemeColors.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.GridColor = AdminThemeColors.CardBorder;
            dgvOrders.ThemeStyle.HeaderStyle.BackColor = AdminThemeColors.PrimaryTeal;
            dgvOrders.ThemeStyle.HeaderStyle.ForeColor = AdminThemeColors.White;
            dgvOrders.ThemeStyle.RowsStyle.BackColor = AdminThemeColors.White;
            dgvOrders.ThemeStyle.AlternatingRowsStyle.BackColor = AdminThemeColors.LightMint;
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                return;
            }

            AdminOrderRow row = dgvOrders.CurrentRow.DataBoundItem as AdminOrderRow;
            if (row != null)
            {
                selectedOrderId = row.Id;
            }
        }

        private void txtSearchOrder_TextChanged(object sender, EventArgs e)
        {
            BindOrderGrid();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindOrderGrid();
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // ORDER BUTTONS â€” event handlers wired inside each Guna2Button
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        /// <summary>
        /// VIEW ORDER â€” loads medicines, total amount, and payment status for selected order.
        /// OOP - Inheritance: AdminOrderDetail extends OrderBase with order fields.
        /// </summary>
        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId <= 0)
            {
                MessageBox.Show(
                    "Please select an order to view.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            LoadSelectedOrderToPanel();
        }

        /// <summary>
        /// UPDATE STATUS â€” changes order from Pending â†’ Ready for Pickup â†’ Delivered.
        /// OOP - Polymorphism: UpdateOrderStatus is defined on IAdminOrderService.
        /// </summary>
        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (selectedOrderId <= 0)
            {
                MessageBox.Show(
                    "Please select an order first, then click VIEW ORDER.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                string statusText = cmbOrderStatus.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(statusText))
                {
                    throw new ArgumentException("Please select an order status.");
                }

                // OOP - Abstraction: status update goes through service, not direct list edit
                OrderStatus newStatus = AdminOrderService.ParseStatusOption(statusText);
                orderService.UpdateOrderStatus(selectedOrderId, newStatus);

                MessageBox.Show(
                    "Order status updated to " + statusText + ".",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                BindOrderGrid();
                SelectOrderRow(selectedOrderId);
                LoadSelectedOrderToPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavDashboard);
            Close();
            using (AdminDashboardForm dashboardForm = new AdminDashboardForm(loggedInUsername, adminRole))
            {
                dashboardForm.ShowDialog();
            }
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
