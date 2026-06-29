using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 21 - Super Admin Settings (blue + gold super-admin theme).
    /// OOP - Encapsulation: private fields keep session and settings service inside this form.
    /// </summary>
    public partial class SuperAdminSettingsForm : Form
    {
        // OOP - Encapsulation: logged-in super-admin username
        private readonly string loggedInUsername;

        // OOP - Abstraction: settings use interface, not repository details
        private readonly ISuperAdminSettingsService settingsService;

        // OOP - Encapsulation: blocks toggle save while form is loading data
        private bool isLoadingSettings;

        public SuperAdminSettingsForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: SuperAdminSettingsService implements ISuperAdminSettingsService
            settingsService = PharmacyDataStore.SuperAdminSettingsService;
            ApplyTheme();
        }

        private void SuperAdminSettingsForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            LoadSettingsData();
            SetActiveSideNav(btnNavSettings);
            htmlHeaderSuperAdmin.Text = "ðŸ‘‘ Super Admin";
            ApplyTheme();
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
            lblProfileTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblPasswordTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblSystemTitle.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            lblFullName.ForeColor = SuperAdminThemeColors.TextDark;
            lblEmail.ForeColor = SuperAdminThemeColors.TextDark;
            lblCurrentPassword.ForeColor = SuperAdminThemeColors.TextDark;
            lblNewPassword.ForeColor = SuperAdminThemeColors.TextDark;
            lblConfirmPassword.ForeColor = SuperAdminThemeColors.TextDark;
            lblPharmacyNameTitle.ForeColor = SuperAdminThemeColors.TextDark;
            lblLowStock.ForeColor = SuperAdminThemeColors.TextDark;
            lblBackupTitle.ForeColor = SuperAdminThemeColors.TextDark;
            htmlPharmacyName.ForeColor = SuperAdminThemeColors.PrimaryRoyal;
            htmlToggleStatus.ForeColor = SuperAdminThemeColors.TextMuted;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblProfileTitle);
            StyleContentLabel(lblPasswordTitle);
            StyleContentLabel(lblSystemTitle);

            SuperAdminFormTheme.StyleStatCard(pnlProfileCard);
            SuperAdminFormTheme.StyleStatCard(pnlPasswordCard);
            SuperAdminFormTheme.StyleStatCard(pnlSystemCard);

            SuperAdminFormTheme.StyleSideNavButton(btnNavDashboard);
            SuperAdminFormTheme.StyleSideNavButton(btnNavAdmins);
            SuperAdminFormTheme.StyleSideNavButton(btnNavReports);
            SuperAdminFormTheme.StyleSideNavActiveButton(btnNavSettings);
            SuperAdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            SuperAdminFormTheme.StyleReportActionButton(btnUpdateProfile);
            SuperAdminFormTheme.StyleReportActionButton(btnChangePassword);
            SuperAdminFormTheme.StyleReportExportButton(btnBackupData);

            StyleTextBox(txtFullName);
            StyleTextBox(txtEmail);
            StylePasswordBox(txtCurrentPassword);
            StylePasswordBox(txtNewPassword);
            StylePasswordBox(txtConfirmPassword);
            StyleToggleSwitch(toggleLowStock);
        }


        private void LoadSettingsData()
        {
            isLoadingSettings = true;

            try
            {
                // OOP - Abstraction: form loads one overview object from the service
                SuperAdminSettingsOverview overview = settingsService.GetSettings(loggedInUsername);

                txtFullName.Text = overview.Profile.Name;
                txtEmail.Text = overview.Profile.Email;
                htmlPharmacyName.Text = overview.Pharmacy.Name;
                toggleLowStock.Checked = overview.SystemSettings.LowStockNotification;
                UpdateToggleStatusLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                isLoadingSettings = false;
            }
        }

        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // SETTINGS BUTTONS â€” event handlers wired inside each Guna2Button
        // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        /// <summary>
        /// UPDATE PROFILE â€” saves super-admin name and email.
        /// OOP - Encapsulation: Admin model holds profile fields in one place.
        /// </summary>
        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                settingsService.UpdateProfile(loggedInUsername, txtFullName.Text, txtEmail.Text);

                MessageBox.Show(
                    "Profile updated successfully.",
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
        /// CHANGE PASSWORD â€” validates current password then saves the new one.
        /// OOP - Polymorphism: password change is handled through ISuperAdminSettingsService.
        /// </summary>
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                settingsService.ChangePassword(
                    loggedInUsername,
                    txtCurrentPassword.Text,
                    txtNewPassword.Text,
                    txtConfirmPassword.Text);

                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();

                MessageBox.Show(
                    "Password changed successfully.",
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
        /// BACKUP DATA â€” exports a simple system snapshot file.
        /// OOP - Abstraction: backup logic stays inside the settings service.
        /// </summary>
        private void btnBackupData_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Backup files (*.txt)|*.txt|All files (*.*)|*.*";
                dialog.FileName = "SmartMed_System_Backup_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string savedPath = settingsService.BackupData(dialog.FileName);
                    MessageBox.Show(
                        "System backup saved successfully.\n" + savedPath,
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

        private void toggleLowStock_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToggleStatusLabel();

            if (isLoadingSettings)
            {
                return;
            }

            try
            {
                SuperAdminSystemSettings settings = new SuperAdminSystemSettings
                {
                    LowStockNotification = toggleLowStock.Checked
                };

                settingsService.SaveSystemSettings(settings);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateToggleStatusLabel()
        {
            htmlToggleStatus.Text = toggleLowStock.Checked ? "ON" : "OFF";
            htmlToggleStatus.ForeColor = toggleLowStock.Checked
                ? SuperAdminThemeColors.PrimaryRoyal
                : SuperAdminThemeColors.TextMuted;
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
            textBox.BorderRadius = 8;
            textBox.FocusedState.BorderColor = SuperAdminThemeColors.PrimaryRoyal;
            textBox.ForeColor = SuperAdminThemeColors.TextDark;
            textBox.Font = new Font("Segoe UI", 10F);
        }

        private static void StylePasswordBox(Guna2TextBox textBox)
        {
            StyleTextBox(textBox);
            textBox.UseSystemPasswordChar = true;
        }

        private static void StyleToggleSwitch(Guna2ToggleSwitch toggle)
        {
            toggle.CheckedState.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            toggle.CheckedState.BorderColor = SuperAdminThemeColors.PrimaryRoyal;
            toggle.UncheckedState.FillColor = SuperAdminThemeColors.CardBorder;
            toggle.UncheckedState.BorderColor = SuperAdminThemeColors.CardBorder;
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
            SuperAdminNavigationHelper.OpenReports(this, loggedInUsername);
        }

        private void btnNavSettings_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavSettings);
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
