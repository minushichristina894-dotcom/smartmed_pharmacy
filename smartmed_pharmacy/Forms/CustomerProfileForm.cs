using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 09 - Customer Profile Management page (green/white SmartMed theme).
    /// OOP - Encapsulation: private fields keep username, customer data, and services inside this form.
    /// </summary>
    public partial class CustomerProfileForm : Form
    {
        // OOP - Encapsulation: logged-in customer username
        private readonly string loggedInUsername;

        // OOP - Abstraction: profile operations use interface, not repository details
        private readonly ICustomerProfileService profileService;

        // OOP - Encapsulation: currently loaded customer record from database
        private Customer currentCustomer;

        // OOP - Encapsulation: new profile image path selected before update
        private string pendingProfileImagePath;

        public CustomerProfileForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: CustomerProfileService implements ICustomerProfileService
            profileService = PharmacyDataStore.CustomerProfileService;
            ApplyTheme();
        }

        private void CustomerProfileForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            LoadProfileData();
            SetActiveSideNav(btnNavProfile);
        }

        private void LoadSideLogo()
        {
            PharmacyLogoHelper.ApplySideNavLogo(picSideLogo, ThemeColors.DarkGreen, htmlSideBrand, htmlSideSub);
        }

        private void ApplyTheme()
        {
            pnlHeader.FillColor = ThemeColors.DarkGreen;
            pnlSideNav.FillColor = ThemeColors.DarkGreen;
            pnlMain.FillColor = ThemeColors.LightGreen;
            pnlProfileCard.FillColor = ThemeColors.White;
            pnlAccountInfo.FillColor = ThemeColors.White;
            pnlProfileImage.FillColor = ThemeColors.LightGreen;
            pnlSideDivider.FillColor = ThemeColors.LogoInner;

            htmlHeaderTitle.ForeColor = ThemeColors.White;
            htmlHeaderCustomer.ForeColor = ThemeColors.White;
            htmlSideBrand.ForeColor = ThemeColors.White;
            htmlSideSub.ForeColor = ThemeColors.InputBorder;

            lblFormTitle.ForeColor = ThemeColors.DarkGreen;
            lblProfileSectionTitle.ForeColor = ThemeColors.DarkGreen;
            lblAccountInfoTitle.ForeColor = ThemeColors.DarkGreen;
            lblName.ForeColor = ThemeColors.DarkGreen;
            lblEmail.ForeColor = ThemeColors.DarkGreen;
            lblPhone.ForeColor = ThemeColors.DarkGreen;
            lblAddress.ForeColor = ThemeColors.DarkGreen;
            lblPassword.ForeColor = ThemeColors.DarkGreen;
            lblCustomerIdTitle.ForeColor = ThemeColors.TextDark;
            lblMemberSinceTitle.ForeColor = ThemeColors.TextDark;
            lblCustomerIdValue.ForeColor = ThemeColors.TextDark;
            lblMemberSinceValue.ForeColor = ThemeColors.TextDark;
            lblProfilePlaceholder.ForeColor = ThemeColors.TextMuted;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblProfileSectionTitle);
            StyleContentLabel(lblAccountInfoTitle);

            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StyleTopNavButton(btnBackToDashboard);
            SmartMedFormTheme.StylePrimaryButton(btnUpdateProfile);

            StyleTextBox(txtName);
            StyleTextBox(txtEmail);
            StyleTextBox(txtPhone);
            StyleTextBox(txtAddress);
            StylePasswordBox(txtPassword);
        }


        private void LoadProfileData()
        {
            try
            {
                currentCustomer = profileService.GetProfile(loggedInUsername);
                pendingProfileImagePath = null;

                txtName.Text = currentCustomer.FullName;
                txtEmail.Text = currentCustomer.Email;
                txtPhone.Text = currentCustomer.PhoneNumber;
                txtAddress.Text = currentCustomer.Address;
                txtPassword.Text = currentCustomer.Password;

                lblCustomerIdValue.Text = currentCustomer.DisplayAccountId;
                lblMemberSinceValue.Text = currentCustomer.DisplayMemberSince;
                htmlHeaderCustomer.Text = currentCustomer.FullName + " ðŸ‘¤";

                LoadProfileImage(currentCustomer.ProfileImagePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LoadProfileImage(string imagePath)
        {
            if (picProfile.Image != null)
            {
                picProfile.Image.Dispose();
                picProfile.Image = null;
            }

            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                using (FileStream stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    picProfile.Image = Image.FromStream(stream);
                }

                lblProfilePlaceholder.Visible = false;
                return;
            }

            lblProfilePlaceholder.Visible = true;
            lblProfilePlaceholder.Text = "ðŸ‘¤\r\nIMAGE";
        }

        private void SetActiveSideNav(Guna2Button activeButton)
        {
            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideNavActiveButton(activeButton);
        }

        private void ShowComingSoon(string pageName)
        {
            MessageBox.Show(
                pageName + " page will open in the next form.",
                "SmartMed Pharmacy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void StyleContentLabel(Label label)
        {
            label.BackColor = ThemeColors.LightGreen;
            label.ForeColor = ThemeColors.DarkGreen;
        }

        private static void StyleTextBox(Guna2TextBox textBox)
        {
            textBox.BorderColor = ThemeColors.InputBorder;
            textBox.FocusedState.BorderColor = ThemeColors.PrimaryGreen;
            textBox.ForeColor = ThemeColors.TextDark;
            textBox.Font = new Font("Segoe UI", 10F);
        }

        private static void StylePasswordBox(Guna2TextBox textBox)
        {
            StyleTextBox(textBox);
            textBox.UseSystemPasswordChar = true;
        }

        private void ChooseProfileImage()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose Profile Image";
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                pendingProfileImagePath = dialog.FileName;

                if (picProfile.Image != null)
                {
                    picProfile.Image.Dispose();
                }

                using (FileStream stream = new FileStream(pendingProfileImagePath, FileMode.Open, FileAccess.Read))
                {
                    picProfile.Image = Image.FromStream(stream);
                }

                lblProfilePlaceholder.Visible = false;
            }
        }

        // OOP - Encapsulation: returns customer to dashboard
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        // OOP - Abstraction: image selection handled through file dialog
        private void picProfile_Click(object sender, EventArgs e)
        {
            ChooseProfileImage();
        }

        private void lblProfilePlaceholder_Click(object sender, EventArgs e)
        {
            ChooseProfileImage();
        }

        // OOP - Polymorphism: update uses ICustomerProfileService to save validated data
        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCustomer == null)
                {
                    throw new InvalidOperationException("Customer profile not loaded.");
                }

                currentCustomer.FullName = txtName.Text.Trim();
                currentCustomer.Email = txtEmail.Text.Trim();
                currentCustomer.PhoneNumber = txtPhone.Text.Trim();
                currentCustomer.Address = txtAddress.Text.Trim();
                currentCustomer.Password = txtPassword.Text;

                if (!string.IsNullOrWhiteSpace(pendingProfileImagePath))
                {
                    currentCustomer.ProfileImagePath = profileService.SaveProfileImage(
                        pendingProfileImagePath,
                        currentCustomer.Id);
                }

                profileService.UpdateProfile(currentCustomer);
                pendingProfileImagePath = null;

                htmlHeaderCustomer.Text = currentCustomer.FullName + " ðŸ‘¤";

                MessageBox.Show(
                    "Profile updated successfully.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavDashboard);
            Close();
        }

        private void btnNavMedicines_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavMedicines);
            Close();
            using (MedicineStoreForm medicineStoreForm = new MedicineStoreForm(loggedInUsername))
            {
                medicineStoreForm.ShowDialog();
            }
        }

        private void btnNavCart_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavCart);
            Close();
            using (CustomerCartForm cartForm = new CustomerCartForm(loggedInUsername))
            {
                cartForm.ShowDialog();
            }
        }

        private void btnNavOrders_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOrders);
            Close();
            using (CustomerOrdersForm ordersForm = new CustomerOrdersForm(loggedInUsername))
            {
                ordersForm.ShowDialog();
            }
        }

        private void btnNavPrescription_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavPrescription);
            Close();
            using (PrescriptionUploadForm prescriptionForm = new PrescriptionUploadForm(loggedInUsername))
            {
                prescriptionForm.ShowDialog();
            }
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavProfile);
        }

        private void btnNavOffers_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOffers);
            Close();
            using (OffersDiscountsForm offersForm = new OffersDiscountsForm(loggedInUsername))
            {
                offersForm.ShowDialog();
            }
        }

        private void btnNavHistory_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavHistory);
            Close();
            using (CustomerOrderHistoryForm historyForm = new CustomerOrderHistoryForm(loggedInUsername))
            {
                historyForm.ShowDialog();
            }
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            CustomerNavigationHelper.Logout(this);
        }
    }
}
