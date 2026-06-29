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
    /// Form 17 - Admin Settings (profile, password, notifications).
    /// OOP - Encapsulation: private fields keep admin session and settings service inside this form.
    /// </summary>
    public partial class AdminSettingsForm : Form
    {
        // OOP - Encapsulation: logged-in admin username
        private readonly string loggedInUsername;

        // OOP - Encapsulation: admin role for navigation context
        private readonly UserRole adminRole;

        // OOP - Abstraction: settings operations use interface, not repository details
        private readonly IAdminSettingsService settingsService;

        // OOP - Encapsulation: blocks toggle save while form is loading data
        private bool isLoadingSettings;

        public AdminSettingsForm(string username, UserRole role)
        {
            InitializeComponent();
            loggedInUsername = username;
            adminRole = role;

            // OOP - Polymorphism: AdminSettingsService implements IAdminSettingsService
            settingsService = PharmacyDataStore.AdminSettingsService;
            ApplyTheme();
        }

        private void AdminSettingsForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            LoadSettingsData();
            SetActiveSideNav(btnNavSettings);
            htmlHeaderAdmin.Text = PharmacyDataStore.AdminDashboardService
                .GetAdminDisplayName(loggedInUsername) + " ðŸ‘¨â€ðŸ’¼";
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
            pnlProfileCard.FillColor = AdminThemeColors.White;
            pnlPasswordCard.FillColor = AdminThemeColors.White;
            pnlNotificationCard.FillColor = AdminThemeColors.White;
            pnlPharmacyCard.FillColor = AdminThemeColors.White;

            htmlHeaderTitle.ForeColor = AdminThemeColors.White;
            htmlHeaderAdmin.ForeColor = AdminThemeColors.White;
            htmlSideBrand.ForeColor = AdminThemeColors.White;
            htmlSideSub.ForeColor = AdminThemeColors.CardBorder;

            lblFormTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblProfileTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblPasswordSection.ForeColor = AdminThemeColors.PrimaryTeal;
            lblNotificationTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblPharmacyTitle.ForeColor = AdminThemeColors.PrimaryTeal;
            lblAdminName.ForeColor = AdminThemeColors.TextDark;
            lblEmail.ForeColor = AdminThemeColors.TextDark;
            lblPhone.ForeColor = AdminThemeColors.TextDark;
            lblCurrentPassword.ForeColor = AdminThemeColors.TextDark;
            lblNewPassword.ForeColor = AdminThemeColors.TextDark;
            lblConfirmPassword.ForeColor = AdminThemeColors.TextDark;
            lblLowStock.ForeColor = AdminThemeColors.TextDark;
            lblOrderNotification.ForeColor = AdminThemeColors.TextDark;
            lblExpiryAlert.ForeColor = AdminThemeColors.TextDark;
            htmlPharmacyName.ForeColor = AdminThemeColors.TextDark;
            htmlPharmacyContact.ForeColor = AdminThemeColors.TextDark;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblProfileTitle);
            StyleContentLabel(lblPasswordSection);
            StyleContentLabel(lblNotificationTitle);
            StyleContentLabel(lblPharmacyTitle);

            AdminFormTheme.StyleSideNavButton(btnNavDashboard);
            AdminFormTheme.StyleSideNavButton(btnNavMedicines);
            AdminFormTheme.StyleSideNavButton(btnNavCustomers);
            AdminFormTheme.StyleSideNavButton(btnNavOrders);
            AdminFormTheme.StyleSideNavButton(btnNavReports);
            AdminFormTheme.StyleSideNavActiveButton(btnNavSettings);
            AdminFormTheme.StyleSideLogoutButton(btnNavLogout);

            AdminFormTheme.StylePrimaryButton(btnUpdateProfile);
            AdminFormTheme.StyleAccentButton(btnChangePassword);

            StyleTextBox(txtAdminName);
            StyleTextBox(txtEmail);
            StyleTextBox(txtPhone);
            StylePasswordBox(txtCurrentPassword);
            StylePasswordBox(txtNewPassword);
            StylePasswordBox(txtConfirmPassword);
            StyleToggleSwitch(toggleLowStock);
            StyleToggleSwitch(toggleOrderNotification);
            StyleToggleSwitch(toggleExpiryAlert);

            AdminFormTheme.StyleStatCard(pnlProfileCard);
            AdminFormTheme.StyleStatCard(pnlPasswordCard);
            AdminFormTheme.StyleStatCard(pnlNotificationCard);
            AdminFormTheme.StyleStatCard(pnlPharmacyCard);
        }


        private void LoadSettingsData()
        {
            isLoadingSettings = true;

            try
            {
                // OOP - Abstraction: form loads one overview object from the service
                AdminSettingsOverview overview = settingsService.GetSettings(loggedInUsername);

                txtAdminName.Text = overview.Profile.Name;
                txtEmail.Text = overview.Profile.Email;
                txtPhone.Text = overview.Profile.Phone;

                toggleLowStock.Checked = overview.Notifications.LowStockAlert;
                toggleOrderNotification.Checked = overview.Notifications.OrderNotification;
                toggleExpiryAlert.Checked = overview.Notifications.ExpiryAlert;

                htmlPharmacyName.Text = "Name: " + overview.Pharmacy.Name;
                htmlPharmacyContact.Text = "Contact: " + overview.Pharmacy.Contact;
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
        /// UPDATE PROFILE â€” saves admin name, email, and phone number.
        /// OOP - Encapsulation: Admin model holds profile fields in one place.
        /// </summary>
        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                settingsService.UpdateProfile(
                    loggedInUsername,
                    txtAdminName.Text,
                    txtEmail.Text,
                    txtPhone.Text);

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
        /// OOP - Polymorphism: password change is handled through IAdminSettingsService.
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

        private void SaveNotificationToggles()
        {
            if (isLoadingSettings)
            {
                return;
            }

            try
            {
                AdminNotificationSettings settings = new AdminNotificationSettings
                {
                    LowStockAlert = toggleLowStock.Checked,
                    OrderNotification = toggleOrderNotification.Checked,
                    ExpiryAlert = toggleExpiryAlert.Checked
                };

                settingsService.SaveNotificationSettings(loggedInUsername, settings);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmartMed Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toggleLowStock_CheckedChanged(object sender, EventArgs e)
        {
            SaveNotificationToggles();
        }

        private void toggleOrderNotification_CheckedChanged(object sender, EventArgs e)
        {
            SaveNotificationToggles();
        }

        private void toggleExpiryAlert_CheckedChanged(object sender, EventArgs e)
        {
            SaveNotificationToggles();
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

        private static void StylePasswordBox(Guna2TextBox textBox)
        {
            StyleTextBox(textBox);
            textBox.UseSystemPasswordChar = true;
        }

        private static void StyleToggleSwitch(Guna2ToggleSwitch toggle)
        {
            toggle.CheckedState.FillColor = AdminThemeColors.AccentTeal;
            toggle.CheckedState.BorderColor = AdminThemeColors.AccentTeal;
            toggle.UncheckedState.FillColor = AdminThemeColors.CardBorder;
            toggle.UncheckedState.BorderColor = AdminThemeColors.CardBorder;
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
            Close();
            using (AdminReportsForm reportsForm = new AdminReportsForm(loggedInUsername, adminRole))
            {
                reportsForm.ShowDialog();
            }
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
