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
    /// Form 19 - Super Admin Manage Admins (blue + gold super-admin theme).
    /// OOP - Encapsulation: private fields keep session, service, and form mode inside this form.
    /// </summary>
    public partial class SuperAdminManageAdminsForm : Form
    {
        private enum AdminFormMode
        {
            None,
            Add,
            Update
        }

        // OOP - Encapsulation: logged-in super-admin username
        private readonly string loggedInUsername;

        // OOP - Abstraction: admin CRUD uses interface, not repository details
        private readonly ISuperAdminAdminService adminManageService;

        // OOP - Encapsulation: current form mode and selected admin id
        private AdminFormMode formMode = AdminFormMode.None;
        private int selectedAdminId;

        public SuperAdminManageAdminsForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: SuperAdminAdminService implements ISuperAdminAdminService
            adminManageService = PharmacyDataStore.SuperAdminAdminService;
            ApplyTheme();
        }

        private void SuperAdminManageAdminsForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindRoleOptions();
            BindStatusOptions();
            SetupAdminGrid();
            BindAdminGrid();
            ClearDetailsForm();
            SetActiveSideNav(btnNavAdmins);
            htmlHeaderSuperAdmin.Text = "ðŸ‘‘ Super Admin";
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
            pnlSearch.FillColor = SuperAdminThemeColors.White;
            pnlDetailsCard.FillColor = SuperAdminThemeColors.White;
            pnlCrudButtons.FillColor = SuperAdminThemeColors.LightRoyal;
            pnlSideDivider.FillColor = SuperAdminThemeColors.GoldAccent;
            pnlDivider.FillColor = SuperAdminThemeColors.Divider;

            htmlHeaderTitle.ForeColor = SuperAdminThemeColors.White;
            htmlHeaderSuperAdmin.ForeColor = SuperAdminThemeColors.GoldAccent;
            htmlSideBrand.ForeColor = SuperAdminThemeColors.White;
            htmlSideSub.ForeColor = SuperAdminThemeColors.CardBorder;

            lblFormTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblSearchTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblAdminListTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblDetailsTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblFullName.ForeColor = SuperAdminThemeColors.TextDark;
            lblEmail.ForeColor = SuperAdminThemeColors.TextDark;
            lblUsername.ForeColor = SuperAdminThemeColors.TextDark;
            lblPassword.ForeColor = SuperAdminThemeColors.TextDark;
            lblRole.ForeColor = SuperAdminThemeColors.TextDark;
            lblStatus.ForeColor = SuperAdminThemeColors.TextDark;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblSearchTitle);
            StyleContentLabel(lblAdminListTitle);
            StyleContentLabel(lblDetailsTitle);

            SuperAdminFormTheme.StyleSideNavButton(btnNavDashboard);
            SuperAdminFormTheme.StyleSideNavActiveButton(btnNavAdmins);
            SuperAdminFormTheme.StyleSideNavButton(btnNavReports);
            SuperAdminFormTheme.StyleSideNavButton(btnNavSettings);
            SuperAdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            SuperAdminFormTheme.StylePrimaryButton(btnAddAdmin);
            SuperAdminFormTheme.StylePrimaryButton(btnUpdateAdmin);
            SuperAdminFormTheme.StyleAccentButton(btnDeleteAdmin);
            SuperAdminFormTheme.StyleAccentButton(btnSave);

            StyleTextBox(txtSearchAdmin);
            StyleTextBox(txtFullName);
            StyleTextBox(txtEmail);
            StyleTextBox(txtUsername);
            StylePasswordBox(txtPassword);
            StyleComboBox(cmbRole);
            StyleComboBox(cmbStatus);
            StyleAdminGrid();

            SuperAdminFormTheme.StyleStatCard(pnlSearch);
            SuperAdminFormTheme.StyleStatCard(pnlDetailsCard);
        }


        private void BindRoleOptions()
        {
            cmbRole.Items.Clear();
            foreach (string role in adminManageService.GetRoleOptions())
            {
                cmbRole.Items.Add(role);
            }

            if (cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }
        }

        private void BindStatusOptions()
        {
            cmbStatus.Items.Clear();
            foreach (string status in adminManageService.GetStatusOptions())
            {
                cmbStatus.Items.Add(status);
            }

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void SetupAdminGrid()
        {
            dgvAdmins.AutoGenerateColumns = false;
            dgvAdmins.Columns.Clear();
            dgvAdmins.Columns.Add(BuildGridColumn("ColId", "ID", "Id", 50));
            dgvAdmins.Columns.Add(BuildGridColumn("ColName", "Name", "Name", 140));
            dgvAdmins.Columns.Add(BuildGridColumn("ColEmail", "Email", "Email", 200));
            dgvAdmins.Columns.Add(BuildGridColumn("ColStatus", "Status", "Status", 120));
            dgvAdmins.Columns.Add(BuildHiddenColumn("ColRawId", "Id", "Id"));
        }

        private void BindAdminGrid()
        {
            // OOP - Abstraction: READ â€” grid binds to service rows, not raw Admin list
            List<AdminManageRow> rows = adminManageService.SearchAdmins(txtSearchAdmin.Text);
            dgvAdmins.DataSource = null;
            dgvAdmins.DataSource = rows;

            if (rows.Count > 0 && selectedAdminId > 0)
            {
                SelectAdminRow(selectedAdminId);
            }
        }

        private void SelectAdminRow(int adminId)
        {
            foreach (DataGridViewRow row in dgvAdmins.Rows)
            {
                AdminManageRow adminRow = row.DataBoundItem as AdminManageRow;
                if (adminRow != null && adminRow.Id == adminId)
                {
                    row.Selected = true;
                    dgvAdmins.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void LoadSelectedAdminToForm()
        {
            if (selectedAdminId <= 0)
            {
                return;
            }

            AdminManageDetail detail = adminManageService.GetAdminDetail(selectedAdminId);
            if (detail == null)
            {
                return;
            }

            PopulateDetailsForm(detail);
        }

        private void PopulateDetailsForm(AdminManageDetail detail)
        {
            txtFullName.Text = detail.FullName;
            txtEmail.Text = detail.Email;
            txtUsername.Text = detail.Username;
            txtPassword.Clear();
            txtPassword.PlaceholderText = GetPasswordPlaceholder();
            cmbRole.SelectedItem = detail.Role;
            cmbStatus.SelectedItem = detail.Status;

            if (cmbRole.SelectedIndex < 0 && cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }

            if (cmbStatus.SelectedIndex < 0 && cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            bool isSuperAdminRecord = string.Equals(detail.Role, "Super Admin", StringComparison.OrdinalIgnoreCase);
            cmbRole.Enabled = !isSuperAdminRecord;
        }

        private string GetPasswordPlaceholder()
        {
            if (formMode == AdminFormMode.Update)
            {
                return "Leave blank to keep current password";
            }

            if (formMode == AdminFormMode.Add)
            {
                return "Enter password (required for new admin)";
            }

            return "Password hidden (click Update to change)";
        }

        private void ClearDetailsForm(bool resetMode = true)
        {
            if (resetMode)
            {
                formMode = AdminFormMode.None;
                selectedAdminId = 0;
            }

            txtFullName.Clear();
            txtEmail.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtPassword.PlaceholderText = GetPasswordPlaceholder();

            if (cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            cmbRole.Enabled = true;
            SetDetailsReadOnly(true);
        }

        private void SetDetailsReadOnly(bool readOnly)
        {
            txtFullName.ReadOnly = readOnly;
            txtEmail.ReadOnly = readOnly;
            txtUsername.ReadOnly = readOnly;
            txtPassword.ReadOnly = readOnly;
            cmbRole.Enabled = !readOnly;
            cmbStatus.Enabled = !readOnly;
        }

        private AdminManageDetail ReadDetailsFromForm()
        {
            return new AdminManageDetail
            {
                AdminId = selectedAdminId,
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                Role = cmbRole.SelectedItem?.ToString(),
                Status = cmbStatus.SelectedItem?.ToString()
            };
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // ADMIN CRUD BUTTONS â€” event handlers wired inside Guna2Buttons
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        /// <summary>
        /// ADD ADMIN â€” prepares empty form for creating a new admin account.
        /// OOP - Encapsulation: form mode switches to Add without touching repository directly.
        /// </summary>
        private void btnAddAdmin_Click(object sender, EventArgs e)
        {
            formMode = AdminFormMode.Add;
            selectedAdminId = 0;
            ClearDetailsForm(resetMode: false);
            SetDetailsReadOnly(false);
            txtPassword.PlaceholderText = GetPasswordPlaceholder();
            txtFullName.Focus();
        }

        /// <summary>
        /// UPDATE ADMIN â€” loads selected admin into the details panel for editing.
        /// OOP - Abstraction: detail loaded through ISuperAdminAdminService.GetAdminDetail().
        /// </summary>
        private void btnUpdateAdmin_Click(object sender, EventArgs e)
        {
            if (selectedAdminId <= 0)
            {
                MessageBox.Show(
                    "Please select an admin from the list first.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            formMode = AdminFormMode.Update;
            LoadSelectedAdminToForm();
            SetDetailsReadOnly(false);
            txtPassword.PlaceholderText = GetPasswordPlaceholder();
        }

        /// <summary>
        /// DELETE ADMIN â€” removes selected admin after confirmation.
        /// OOP - Polymorphism: delete logic handled by SuperAdminAdminService.
        /// </summary>
        private void btnDeleteAdmin_Click(object sender, EventArgs e)
        {
            if (selectedAdminId <= 0)
            {
                MessageBox.Show(
                    "Please select an admin to delete.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this admin account?",
                "SmartMed Pharmacy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                adminManageService.DeleteAdmin(selectedAdminId, loggedInUsername);
                MessageBox.Show(
                    "Admin account deleted successfully.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearDetailsForm();
                BindAdminGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// SAVE â€” creates or updates admin based on current form mode.
        /// OOP - Polymorphism: CreateAdmin and UpdateAdmin share one save button.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (formMode == AdminFormMode.None)
            {
                MessageBox.Show(
                    "Click ADD ADMIN or UPDATE ADMIN before saving.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                AdminManageDetail detail = ReadDetailsFromForm();

                if (formMode == AdminFormMode.Add)
                {
                    selectedAdminId = adminManageService.CreateAdmin(detail);
                    MessageBox.Show(
                        "Admin account created successfully.",
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    adminManageService.UpdateAdmin(detail);
                    MessageBox.Show(
                        "Admin account updated successfully.",
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                formMode = AdminFormMode.None;
                SetDetailsReadOnly(true);
                txtPassword.PlaceholderText = GetPasswordPlaceholder();
                BindAdminGrid();
                SelectAdminRow(selectedAdminId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvAdmins_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAdmins.CurrentRow == null)
            {
                return;
            }

            AdminManageRow row = dgvAdmins.CurrentRow.DataBoundItem as AdminManageRow;
            if (row != null)
            {
                selectedAdminId = row.Id;

                if (formMode == AdminFormMode.None)
                {
                    LoadSelectedAdminToForm();
                    SetDetailsReadOnly(true);
                }
            }
        }

        private void txtSearchAdmin_TextChanged(object sender, EventArgs e)
        {
            BindAdminGrid();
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

        private static void StyleTextBox(Guna2TextBox textBox)
        {
            textBox.BorderColor = SuperAdminThemeColors.CardBorder;
            textBox.FocusedState.BorderColor = SuperAdminThemeColors.PrimaryRoyal;
            textBox.ForeColor = SuperAdminThemeColors.TextDark;
            textBox.Font = new Font("Segoe UI", 10F);
        }

        private static void StylePasswordBox(Guna2TextBox textBox)
        {
            StyleTextBox(textBox);
            textBox.FillColor = SuperAdminThemeColors.White;
            textBox.BorderRadius = 8;
            textBox.PasswordChar = '●';
            textBox.UseSystemPasswordChar = false;
            textBox.PlaceholderForeColor = SuperAdminThemeColors.TextMuted;
        }

        private static void StyleComboBox(Guna2ComboBox comboBox)
        {
            comboBox.BorderColor = SuperAdminThemeColors.CardBorder;
            comboBox.FocusedColor = SuperAdminThemeColors.PrimaryRoyal;
            comboBox.ForeColor = SuperAdminThemeColors.TextDark;
            comboBox.Font = new Font("Segoe UI", 10F);
        }

        private void StyleAdminGrid()
        {
            dgvAdmins.BackgroundColor = SuperAdminThemeColors.White;
            dgvAdmins.BorderStyle = BorderStyle.None;
            dgvAdmins.GridColor = SuperAdminThemeColors.CardBorder;
            dgvAdmins.ThemeStyle.HeaderStyle.BackColor = SuperAdminThemeColors.PrimaryRoyal;
            dgvAdmins.ThemeStyle.HeaderStyle.ForeColor = SuperAdminThemeColors.White;
            dgvAdmins.ThemeStyle.RowsStyle.BackColor = SuperAdminThemeColors.White;
            dgvAdmins.ThemeStyle.AlternatingRowsStyle.BackColor = SuperAdminThemeColors.LightRoyal;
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

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SuperAdminNavigationHelper.OpenDashboard(this, loggedInUsername);
        }

        private void btnNavAdmins_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavAdmins);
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
