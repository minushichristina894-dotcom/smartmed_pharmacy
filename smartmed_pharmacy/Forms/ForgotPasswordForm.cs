using System;
using System.Drawing;
using System.Windows.Forms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 03 - SmartMed Pharmacy Forgot Password Page (centered layout).
    /// OOP: uses PasswordRecoveryService for READ and UPDATE operations.
    /// </summary>
    public partial class ForgotPasswordForm : Form
    {
        // OOP - Dependency: service layer handles password recovery logic
        private readonly PasswordRecoveryService recoveryService;

        public ForgotPasswordForm()
        {
            InitializeComponent();
            recoveryService = new PasswordRecoveryService(PharmacyDataStore.CustomerRepository);
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
            ApplyThemeAndLayout();
            CenterPageLayout();
        }

        /// <summary>
        /// Sets dark green and white theme for the centered wireframe layout.
        /// </summary>
        private void ApplyThemeAndLayout()
        {
            lblSmartMedPharmacy.ForeColor = ThemeColors.DarkGreen;
            lblTagline.ForeColor = ThemeColors.DarkGreen;
            lblTagline.BackColor = ThemeColors.White;

            SetWhiteCardLabel(lblForgotPassword);
            SetWhiteCardLabel(lblUsername);
            SetWhiteCardLabel(lblEmail);
            SetWhiteCardLabel(lblNewPassword);
            SetWhiteCardLabel(lblConfirmPassword);

            StyleTextBox(txtUsername);
            StyleTextBox(txtEmail);
            StyleTextBox(txtNewPassword);
            StyleTextBox(txtConfirmPassword);
        }

        private static void SetWhiteCardLabel(Label label)
        {
            label.BackColor = ThemeColors.White;
        }

        private static void StyleTextBox(Guna.UI2.WinForms.Guna2TextBox textBox)
        {
            textBox.FillColor = ThemeColors.White;
            textBox.BorderColor = ThemeColors.InputBorder;
            textBox.FocusedState.BorderColor = ThemeColors.PrimaryGreen;
            textBox.HoverState.BorderColor = ThemeColors.AccentGreen;
        }

        /// <summary>
        /// Centers the white card below the title.
        /// </summary>
        private void CenterPageLayout()
        {
            pnlRecoveryCard.Left = Math.Max(20, (pnlMain.ClientSize.Width - pnlRecoveryCard.Width) / 2);

            int topSpace = lblSmartMedPharmacy.Bottom + 12;
            int availableHeight = pnlMain.ClientSize.Height - topSpace;
            pnlRecoveryCard.Top = topSpace + Math.Max(0, (availableHeight - pnlRecoveryCard.Height) / 2);
        }

        private void pnlMain_Resize(object sender, EventArgs e)
        {
            CenterPageLayout();
        }

        /// <summary>
        /// RESET PASSWORD button - READ account, then UPDATE new password.
        /// </summary>
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                // CRUD - READ + UPDATE: verify username/email and save new password
                recoveryService.RecoverPassword(
                    txtUsername.Text,
                    txtEmail.Text,
                    txtNewPassword.Text,
                    txtConfirmPassword.Text);

                MessageBox.Show(
                    "Password reset successfully!\nYou can now login with your new password.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Reset Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// BACK TO LOGIN button - close this form and return to login page.
        /// </summary>
        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
