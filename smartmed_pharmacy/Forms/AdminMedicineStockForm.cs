using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 13 - Admin Medicine and Stock Management (teal admin theme).
    /// OOP - Encapsulation: private fields keep admin session and stock service inside this form.
    /// </summary>
    public partial class AdminMedicineStockForm : Form
    {
        private enum StockFormMode
        {
            None,
            Add,
            Update
        }

        // OOP - Encapsulation: logged-in admin username
        private readonly string loggedInUsername;

        // OOP - Encapsulation: admin role for navigation context
        private readonly UserRole adminRole;

        // OOP - Abstraction: stock CRUD uses interface, not repository details
        private readonly IAdminMedicineStockService stockService;

        // OOP - Encapsulation: current form mode and selected medicine id
        private StockFormMode formMode = StockFormMode.None;
        private int selectedMedicineId;

        public AdminMedicineStockForm(string username, UserRole role)
        {
            InitializeComponent();
            loggedInUsername = username;
            adminRole = role;

            // OOP - Polymorphism: AdminMedicineStockService implements IAdminMedicineStockService
            stockService = PharmacyDataStore.AdminMedicineStockService;
            ApplyTheme();
        }

        private void AdminMedicineStockForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindCategories();
            SetupStockGrid();
            BindStockGrid();
            ClearDetailsForm();
            SetActiveSideNav(btnNavMedicines);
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
            htmlStockAlert.ForeColor = AdminThemeColors.PrimaryTeal;

            lblFormTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblSearchTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblStockInfoTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblDetailsTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblMedicineName.ForeColor = AdminThemeColors.TextDark;
            lblCategory.ForeColor = AdminThemeColors.TextDark;
            lblDosage.ForeColor = AdminThemeColors.TextDark;
            lblSellingPrice.ForeColor = AdminThemeColors.TextDark;
            lblBuyType.ForeColor = AdminThemeColors.TextDark;
            lblCurrentStock.ForeColor = AdminThemeColors.TextDark;
            lblMinimumStock.ForeColor = AdminThemeColors.TextDark;
            lblSupplier.ForeColor = AdminThemeColors.TextDark;
            lblExpiryDate.ForeColor = AdminThemeColors.TextDark;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblSearchTitle);
            StyleContentLabel(lblStockInfoTitle);
            StyleContentLabel(lblDetailsTitle);

            AdminFormTheme.StyleSideNavButton(btnNavDashboard);
            AdminFormTheme.StyleSideNavActiveButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavButton(btnNavOrders);
            AdminFormTheme.StyleSideNavButton(btnNavReports);
            AdminFormTheme.StyleSideNavButton(btnNavSettings);
            AdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            AdminFormTheme.StylePrimaryButton(btnAdd);
            AdminFormTheme.StylePrimaryButton(btnUpdate);
            AdminFormTheme.StylePrimaryButton(btnDelete);
            AdminFormTheme.StyleAccentButton(btnSave);

            StyleTextBox(txtSearchMedicine);
            StyleTextBox(txtMedicineName);
            StyleTextBox(txtDosage);
            StyleTextBox(txtSellingPrice);
            StyleTextBox(txtCurrentStock);
            StyleTextBox(txtMinimumStock);
            StyleTextBox(txtSupplier);
            StyleComboBox(cmbCategory);
            StyleDatePicker(dtpExpiryDate);
            StyleRadioButton(rdbBuyTypeBox);
            StyleRadioButton(rdbBuyTypeStrip);
            StyleRadioButton(rdbBuyTypeLoose);
            StyleStockGrid();
        }


        private void BindCategories()
        {
            cmbCategory.Items.Clear();
            foreach (string category in stockService.GetCategories())
            {
                cmbCategory.Items.Add(category);
            }

            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        private void SetupStockGrid()
        {
            dgvStock.AutoGenerateColumns = false;
            dgvStock.Columns.Clear();
            dgvStock.Columns.Add(BuildGridColumn("ColId", "ID", "Id", 50));
            dgvStock.Columns.Add(BuildGridColumn("ColName", "Name", "Name", 120));
            dgvStock.Columns.Add(BuildGridColumn("ColType", "Type", "Type", 80));
            dgvStock.Columns.Add(BuildGridColumn("ColStock", "Stock", "Stock", 70));
            dgvStock.Columns.Add(BuildGridColumn("ColMin", "Min", "Min", 60));
            dgvStock.Columns.Add(BuildGridColumn("ColStatus", "Status", "Status", 100));
            dgvStock.Columns.Add(BuildHiddenColumn("ColRawId", "Id", "Id"));
        }

        private void BindStockGrid()
        {
            // OOP - Abstraction: READ operation â€” grid binds to service rows, not raw MedicineItem list
            List<MedicineStockRow> rows = stockService.SearchStock(txtSearchMedicine.Text);
            dgvStock.DataSource = null;
            dgvStock.DataSource = rows;

            if (rows.Count > 0 && selectedMedicineId > 0)
            {
                SelectStockRow(selectedMedicineId);
            }
        }

        private void SelectStockRow(int medicineId)
        {
            foreach (DataGridViewRow row in dgvStock.Rows)
            {
                MedicineStockRow stockRow = row.DataBoundItem as MedicineStockRow;
                if (stockRow != null && stockRow.Id == medicineId)
                {
                    row.Selected = true;
                    dgvStock.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void LoadSelectedMedicineToForm()
        {
            if (dgvStock.CurrentRow == null)
            {
                return;
            }

            MedicineStockRow row = dgvStock.CurrentRow.DataBoundItem as MedicineStockRow;
            if (row == null)
            {
                return;
            }

            selectedMedicineId = row.Id;
            MedicineStockDetail detail = stockService.GetStockDetail(row.Id);
            if (detail == null)
            {
                return;
            }

            PopulateDetailsForm(detail);
            htmlStockAlert.Text = StockStatusHelper.GetLowStockMessage(detail.CurrentStock, detail.MinimumStockLevel);
        }

        private void PopulateDetailsForm(MedicineStockDetail detail)
        {
            txtMedicineName.Text = detail.Name;
            cmbCategory.SelectedItem = detail.Category;
            txtDosage.Text = detail.Dosage;
            txtSellingPrice.Text = detail.SellingPrice.ToString("0.##", CultureInfo.InvariantCulture);
            txtCurrentStock.Text = detail.CurrentStock.ToString();
            txtMinimumStock.Text = detail.MinimumStockLevel.ToString();
            txtSupplier.Text = detail.Supplier;
            dtpExpiryDate.Value = detail.ExpiryDate;
            SetBuyTypeRadio(detail.BuyType);
        }

        private void ClearDetailsForm(bool resetMode = true)
        {
            if (resetMode)
            {
                formMode = StockFormMode.None;
                selectedMedicineId = 0;
            }
            txtMedicineName.Clear();
            txtDosage.Clear();
            txtSellingPrice.Clear();
            txtCurrentStock.Clear();
            txtMinimumStock.Clear();
            txtSupplier.Clear();
            dtpExpiryDate.Value = DateTime.Today.AddYears(1);
            rdbBuyTypeStrip.Checked = true;
            htmlStockAlert.Text = string.Empty;

            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        private MedicineStockDetail ReadDetailsFromForm()
        {
            int currentStock;
            int minimumStock;
            decimal sellingPrice;

            if (!int.TryParse(txtCurrentStock.Text.Trim(), out currentStock))
            {
                throw new ArgumentException("Please enter a valid current stock value.");
            }

            if (!int.TryParse(txtMinimumStock.Text.Trim(), out minimumStock))
            {
                throw new ArgumentException("Please enter a valid minimum stock level.");
            }

            if (!decimal.TryParse(txtSellingPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out sellingPrice))
            {
                throw new ArgumentException("Please enter a valid selling price.");
            }

            return new MedicineStockDetail
            {
                Id = selectedMedicineId,
                Name = txtMedicineName.Text.Trim(),
                Category = cmbCategory.SelectedItem?.ToString(),
                Dosage = txtDosage.Text.Trim(),
                SellingPrice = sellingPrice,
                BuyType = GetSelectedBuyType(),
                CurrentStock = currentStock,
                MinimumStockLevel = minimumStock,
                Supplier = txtSupplier.Text.Trim(),
                ExpiryDate = dtpExpiryDate.Value.Date
            };
        }

        private string GetSelectedBuyType()
        {
            if (rdbBuyTypeBox.Checked)
            {
                return "Box";
            }

            if (rdbBuyTypeLoose.Checked)
            {
                return "Loose";
            }

            return "Strip";
        }

        private void SetBuyTypeRadio(string buyType)
        {
            rdbBuyTypeBox.Checked = string.Equals(buyType, "Box", StringComparison.OrdinalIgnoreCase);
            rdbBuyTypeStrip.Checked = string.Equals(buyType, "Strip", StringComparison.OrdinalIgnoreCase);
            rdbBuyTypeLoose.Checked = string.Equals(buyType, "Loose", StringComparison.OrdinalIgnoreCase);

            if (!rdbBuyTypeBox.Checked && !rdbBuyTypeStrip.Checked && !rdbBuyTypeLoose.Checked)
            {
                rdbBuyTypeStrip.Checked = true;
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

        private static void StyleDatePicker(Guna2DateTimePicker picker)
        {
            picker.BorderColor = AdminThemeColors.CardBorder;
            picker.FocusedColor = AdminThemeColors.PrimaryTeal;
            picker.ForeColor = AdminThemeColors.TextDark;
            picker.Font = new Font("Segoe UI", 10F);
        }

        private static void StyleRadioButton(Guna2RadioButton radioButton)
        {
            radioButton.ForeColor = AdminThemeColors.TextDark;
            radioButton.Font = new Font("Segoe UI", 10F);
            radioButton.CheckedState.BorderColor = AdminThemeColors.PrimaryTeal;
            radioButton.CheckedState.FillColor = AdminThemeColors.PrimaryTeal;
            radioButton.UncheckedState.BorderColor = AdminThemeColors.CardBorder;
        }

        private void StyleStockGrid()
        {
            dgvStock.BackgroundColor = AdminThemeColors.White;
            dgvStock.BorderStyle = BorderStyle.None;
            dgvStock.GridColor = AdminThemeColors.CardBorder;
            dgvStock.ThemeStyle.HeaderStyle.BackColor = AdminThemeColors.PrimaryTeal;
            dgvStock.ThemeStyle.HeaderStyle.ForeColor = AdminThemeColors.White;
            dgvStock.ThemeStyle.RowsStyle.BackColor = AdminThemeColors.White;
            dgvStock.ThemeStyle.AlternatingRowsStyle.BackColor = AdminThemeColors.LightMint;
        }

        private void dgvStock_SelectionChanged(object sender, EventArgs e)
        {
            if (formMode != StockFormMode.Add)
            {
                LoadSelectedMedicineToForm();
            }
        }

        private void txtSearchMedicine_TextChanged(object sender, EventArgs e)
        {
            BindStockGrid();
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // CRUD BUTTONS â€” event handlers wired inside each Guna2Button
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        /// <summary>
        /// ADD (Create) â€” prepares empty medicine details for a new record.
        /// OOP - Encapsulation: formMode and selectedMedicineId stay private inside this form.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Clear previous data so admin can enter a fresh medicine
            ClearDetailsForm(resetMode: false);

            // Switch form to Add mode (Create operation)
            formMode = StockFormMode.Add;
            selectedMedicineId = 0;
            htmlStockAlert.Text = string.Empty;
            txtMedicineName.Focus();
        }

        /// <summary>
        /// UPDATE â€” loads the selected grid row into the detail form for editing.
        /// OOP - Inheritance: MedicineItem data flows through MedicineStockDetail DTO.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStock.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a medicine to update.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Example: select Panadol (Stock = 20), change Stock to 100, then SAVE
            formMode = StockFormMode.Update;
            LoadSelectedMedicineToForm();
        }

        /// <summary>
        /// DELETE â€” removes expired or wrong medicine entries from stock.
        /// OOP - Abstraction: form calls IAdminMedicineStockService, not the list directly.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMedicineId <= 0)
            {
                MessageBox.Show(
                    "Please select a medicine to delete.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete this medicine from stock?",
                "SmartMed Pharmacy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // OOP - Polymorphism: DeleteStock is defined on the interface, implemented in AdminMedicineStockService
                stockService.DeleteStock(selectedMedicineId);
                ClearDetailsForm();
                BindStockGrid();

                MessageBox.Show(
                    "Medicine deleted successfully.",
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
        /// SAVE â€” commits Add or Update using medicine name, category, price, stock, supplier, expiry.
        /// OOP - Polymorphism: CreateStock / UpdateStock share the same MedicineStockDetail input type.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (formMode == StockFormMode.None)
                {
                    MessageBox.Show(
                        "Click ADD for new medicine or UPDATE to edit selected medicine.",
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // OOP - Encapsulation: ReadDetailsFromForm builds a clean DTO from UI fields
                MedicineStockDetail detail = ReadDetailsFromForm();

                if (formMode == StockFormMode.Add)
                {
                    selectedMedicineId = stockService.CreateStock(detail);
                    MessageBox.Show(
                        "New medicine added successfully.",
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    stockService.UpdateStock(detail);
                    MessageBox.Show(
                        "Medicine updated successfully.",
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                formMode = StockFormMode.None;
                BindStockGrid();
                SelectStockRow(selectedMedicineId);
                LoadSelectedMedicineToForm();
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
