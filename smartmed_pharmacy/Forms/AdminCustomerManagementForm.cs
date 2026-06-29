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
    /// Form 14 - Admin Customer Management (teal admin theme).
    /// OOP - Encapsulation: private fields keep admin session and customer service inside this form.
    /// </summary>
    public partial class AdminCustomerManagementForm : Form
    {
        private enum CustomerFormMode
        {
            None,
            View,
            Update
        }

        // OOP - Encapsulation: logged-in admin username
        private readonly string loggedInUsername;

        // OOP - Encapsulation: admin role for navigation context
        private readonly UserRole adminRole;

        // OOP - Abstraction: customer operations use interface, not repository details
        private readonly IAdminCustomerService customerService;

        // OOP - Encapsulation: current form mode and selected customer
        private CustomerFormMode formMode = CustomerFormMode.None;
        private int selectedCustomerId;
        private string selectedCustomerUsername = string.Empty;

        public AdminCustomerManagementForm(string username, UserRole role)
        {
            InitializeComponent();
            loggedInUsername = username;
            adminRole = role;

            // OOP - Polymorphism: AdminCustomerService implements IAdminCustomerService
            customerService = PharmacyDataStore.AdminCustomerService;
            ApplyTheme();
        }

        private void AdminCustomerManagementForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindStatusOptions();
            SetupCustomerGrid();
            BindCustomerGrid();
            ClearDetailsForm();
            SetActiveSideNav(btnNavCustomers);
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
            pnlCrudButtons.FillColor = AdminThemeColors.LightMint;
            pnlSideDivider.FillColor = AdminThemeColors.LogoInner;
            pnlDivider.FillColor = AdminThemeColors.Divider;

            htmlHeaderTitle.ForeColor = AdminThemeColors.White;
            htmlHeaderAdmin.ForeColor = AdminThemeColors.White;
            htmlSideBrand.ForeColor = AdminThemeColors.White;
            htmlSideSub.ForeColor = AdminThemeColors.CardBorder;

            lblFormTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblSearchTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblCustomerListTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblDetailsTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblCustomerId.ForeColor = AdminThemeColors.TextDark;
            lblFullName.ForeColor = AdminThemeColors.TextDark;
            lblEmail.ForeColor = AdminThemeColors.TextDark;
            lblPhone.ForeColor = AdminThemeColors.TextDark;
            lblAddress.ForeColor = AdminThemeColors.TextDark;
            lblStatus.ForeColor = AdminThemeColors.TextDark;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblSearchTitle);
            StyleContentLabel(lblCustomerListTitle);
            StyleContentLabel(lblDetailsTitle);

            AdminFormTheme.StyleSideNavButton(btnNavDashboard);
            AdminFormTheme.StyleSideNavButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavActiveButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavButton(btnNavOrders);
            AdminFormTheme.StyleSideNavButton(btnNavReports);
            AdminFormTheme.StyleSideNavButton(btnNavSettings);
            AdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            AdminFormTheme.StylePrimaryButton(btnView);
            AdminFormTheme.StylePrimaryButton(btnUpdate);
            AdminFormTheme.StylePrimaryButton(btnDelete);
            AdminFormTheme.StylePrimaryButton(btnViewOrderHistory);
            AdminFormTheme.StyleAccentButton(btnSave);

            StyleTextBox(txtSearchCustomer);
            StyleTextBox(txtCustomerId);
            StyleTextBox(txtFullName);
            StyleTextBox(txtEmail);
            StyleTextBox(txtPhone);
            StyleTextBox(txtAddress);
            StyleComboBox(cmbStatus);
            StyleCustomerGrid();
        }


        private void BindStatusOptions()
        {
            cmbStatus.Items.Clear();
            foreach (string status in customerService.GetStatusOptions())
            {
                cmbStatus.Items.Add(status);
            }

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void SetupCustomerGrid()
        {
            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomers.Columns.Clear();
            dgvCustomers.Columns.Add(BuildGridColumn("ColId", "ID", "Id", 50));
            dgvCustomers.Columns.Add(BuildGridColumn("ColName", "Name", "Name", 140));
            dgvCustomers.Columns.Add(BuildGridColumn("ColEmail", "Email", "Email", 180));
            dgvCustomers.Columns.Add(BuildGridColumn("ColPhone", "Phone", "Phone", 100));
            dgvCustomers.Columns.Add(BuildGridColumn("ColStatus", "Status", "Status", 110));
            dgvCustomers.Columns.Add(BuildHiddenColumn("ColRawId", "Id", "Id"));
        }

        private void BindCustomerGrid()
        {
            // OOP - Abstraction: READ â€” grid binds to service rows, not raw Customer list
            List<AdminCustomerRow> rows = customerService.SearchCustomers(txtSearchCustomer.Text);
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = rows;

            if (rows.Count > 0 && selectedCustomerId > 0)
            {
                SelectCustomerRow(selectedCustomerId);
            }
        }

        private void SelectCustomerRow(int customerId)
        {
            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                AdminCustomerRow customerRow = row.DataBoundItem as AdminCustomerRow;
                if (customerRow != null && customerRow.Id == customerId)
                {
                    row.Selected = true;
                    dgvCustomers.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void LoadSelectedCustomerToForm()
        {
            if (dgvCustomers.CurrentRow == null)
            {
                return;
            }

            AdminCustomerRow row = dgvCustomers.CurrentRow.DataBoundItem as AdminCustomerRow;
            if (row == null)
            {
                return;
            }

            selectedCustomerId = row.Id;
            AdminCustomerDetail detail = customerService.GetCustomerDetail(row.Id);
            if (detail == null)
            {
                return;
            }

            selectedCustomerUsername = detail.Username;
            PopulateDetailsForm(detail);
        }

        private void PopulateDetailsForm(AdminCustomerDetail detail)
        {
            txtCustomerId.Text = detail.CustomerId.ToString();
            txtFullName.Text = detail.FullName;
            txtEmail.Text = detail.Email;
            txtPhone.Text = detail.Phone;
            txtAddress.Text = detail.Address;
            cmbStatus.SelectedItem = detail.Status;

            if (cmbStatus.SelectedIndex < 0 && cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void ClearDetailsForm(bool resetMode = true)
        {
            if (resetMode)
            {
                formMode = CustomerFormMode.None;
                selectedCustomerId = 0;
                selectedCustomerUsername = string.Empty;
            }

            txtCustomerId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            SetDetailsReadOnly(true);
        }

        private void SetDetailsReadOnly(bool readOnly)
        {
            txtFullName.ReadOnly = readOnly;
            txtEmail.ReadOnly = readOnly;
            txtPhone.ReadOnly = readOnly;
            txtAddress.ReadOnly = readOnly;
            cmbStatus.Enabled = !readOnly;
        }

        private AdminCustomerDetail ReadDetailsFromForm()
        {
            return new AdminCustomerDetail
            {
                CustomerId = selectedCustomerId,
                FullName = txtFullName.Text.Trim(),
                Username = selectedCustomerUsername,
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Status = cmbStatus.SelectedItem?.ToString()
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

        private void StyleCustomerGrid()
        {
            dgvCustomers.BackgroundColor = AdminThemeColors.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.GridColor = AdminThemeColors.CardBorder;
            dgvCustomers.ThemeStyle.HeaderStyle.BackColor = AdminThemeColors.PrimaryTeal;
            dgvCustomers.ThemeStyle.HeaderStyle.ForeColor = AdminThemeColors.White;
            dgvCustomers.ThemeStyle.RowsStyle.BackColor = AdminThemeColors.White;
            dgvCustomers.ThemeStyle.AlternatingRowsStyle.BackColor = AdminThemeColors.LightMint;
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                return;
            }

            AdminCustomerRow row = dgvCustomers.CurrentRow.DataBoundItem as AdminCustomerRow;
            if (row == null)
            {
                return;
            }

            selectedCustomerId = row.Id;

            AdminCustomerDetail detail = customerService.GetCustomerDetail(row.Id);
            if (detail != null)
            {
                selectedCustomerUsername = detail.Username;
            }
        }

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            BindCustomerGrid();
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // CUSTOMER BUTTONS â€” event handlers wired inside each Guna2Button
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        /// <summary>
        /// VIEW â€” loads selected customer profile into the detail panel (read-only).
        /// OOP - Inheritance: Customer data flows through AdminCustomerDetail DTO from AccountProfile base.
        /// </summary>
        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a customer to view.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            formMode = CustomerFormMode.View;
            LoadSelectedCustomerToForm();
            SetDetailsReadOnly(true);
        }

        /// <summary>
        /// UPDATE â€” enables detail fields so admin can edit customer information.
        /// OOP - Encapsulation: formMode stays private inside this form.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a customer to update.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            formMode = CustomerFormMode.Update;
            LoadSelectedCustomerToForm();
            SetDetailsReadOnly(false);
            txtFullName.Focus();
        }

        /// <summary>
        /// DELETE â€” removes customer account with admin confirmation.
        /// OOP - Abstraction: form calls IAdminCustomerService, not the repository directly.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId <= 0)
            {
                MessageBox.Show(
                    "Please select a customer to delete.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete this customer account permanently?",
                "SmartMed Pharmacy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // OOP - Polymorphism: DeleteCustomer is defined on the interface
                customerService.DeleteCustomer(selectedCustomerId);
                ClearDetailsForm();
                BindCustomerGrid();

                MessageBox.Show(
                    "Customer account deleted successfully.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// SAVE â€” commits updated customer details (name, email, phone, address, status).
        /// OOP - Polymorphism: UpdateCustomer uses AdminCustomerDetail input type.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (formMode != CustomerFormMode.Update)
                {
                    MessageBox.Show(
                        "Click UPDATE to edit a customer, then SAVE your changes.",
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                AdminCustomerDetail detail = ReadDetailsFromForm();
                customerService.UpdateCustomer(detail);

                MessageBox.Show(
                    "Customer details updated successfully.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                formMode = CustomerFormMode.View;
                BindCustomerGrid();
                SelectCustomerRow(selectedCustomerId);
                LoadSelectedCustomerToForm();
                SetDetailsReadOnly(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// VIEW ORDER HISTORY â€” shows previous orders for the selected customer.
        /// OOP - Abstraction: order history comes from IAdminCustomerService / IOrderHistoryService.
        /// </summary>
        private void btnViewOrderHistory_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId <= 0)
            {
                MessageBox.Show(
                    "Please select a customer from the list first.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(selectedCustomerUsername))
            {
                AdminCustomerDetail detail = customerService.GetCustomerDetail(selectedCustomerId);
                if (detail != null)
                {
                    selectedCustomerUsername = detail.Username;
                }
            }

            string customerName = txtFullName.Text;
            if (string.IsNullOrWhiteSpace(customerName))
            {
                AdminCustomerDetail detail = customerService.GetCustomerDetail(selectedCustomerId);
                customerName = detail?.FullName ?? "Customer";
            }

            List<PharmacyOrder> orders = customerService.GetCustomerOrderHistory(selectedCustomerUsername);

            using (AdminCustomerOrderHistoryDialog historyDialog = new AdminCustomerOrderHistoryDialog(
                customerName,
                orders))
            {
                historyDialog.ShowDialog(this);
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
