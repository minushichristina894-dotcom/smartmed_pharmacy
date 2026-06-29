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
    /// Form 04 - SmartMed Pharmacy Customer Dashboard (Side Navigation Style).
    /// OOP - Encapsulation: private fields hold user and service data inside this form.
    /// </summary>
    public partial class CustomerDashboardForm : Form
    {
        // OOP - Encapsulation: logged-in username is kept private inside this form
        private readonly string loggedInUsername;

        // OOP - Abstraction: dashboard logic is accessed through an interface, not concrete details
        private readonly ICustomerDashboardService dashboardService;

        public CustomerDashboardForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;
            dashboardService = new CustomerDashboardService(PharmacyDataStore.CustomerRepository);
            ApplyThemeAndLayout();
        }

        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            ApplyThemeAndLayout();
            LoadDashboardData();
            SetActiveNavButton(btnNavDashboard);
        }

        /// <summary>Applies SmartMed green/white theme to sidebar, header, and buttons.</summary>
        private void ApplyThemeAndLayout()
        {
            pnlSideNav.FillColor = ThemeColors.DarkGreen;
            pnlSideDivider.FillColor = ThemeColors.LogoInner;
            pnlHeader.FillColor = ThemeColors.PrimaryGreen;
            pnlContent.FillColor = ThemeColors.LightGreen;
            pnlMain.FillColor = ThemeColors.LightGreen;

            htmlSideBrand.ForeColor = ThemeColors.White;
            htmlSideSub.ForeColor = ThemeColors.InputBorder;
            htmlHeaderTitle.ForeColor = ThemeColors.White;
            htmlHeaderCustomer.ForeColor = ThemeColors.White;
            lblWelcome.ForeColor = ThemeColors.DarkGreen;
            lblWelcomeSub.ForeColor = ThemeColors.TextMuted;
            lblQuickOverview.ForeColor = ThemeColors.DarkGreen;
            lblCustomerServices.ForeColor = ThemeColors.DarkGreen;

            StyleStatCard(pnlCartCard);
            StyleStatCard(pnlOrdersCard);
            StyleStatCard(pnlMedicinesCard);

            // OOP - Abstraction: sidebar button styles come from SmartMedFormTheme helper
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StyleServiceButton(btnSearchMedicines);
            SmartMedFormTheme.StyleServiceButton(btnViewCart);
            SmartMedFormTheme.StyleServiceButton(btnTrackOrders);
            SmartMedFormTheme.StyleServiceButton(btnUploadPrescription);
            SmartMedFormTheme.StyleServiceButton(btnManageProfile);
            SmartMedFormTheme.StyleServiceButton(btnDiscountsOffers);
        }


        private void LoadSideLogo()
        {
            PharmacyLogoHelper.ApplySideNavLogo(
                picSideLogo,
                ThemeColors.DarkGreen,
                htmlSideBrand,
                htmlSideSub,
                28,
                52);
        }

        /// <summary>READ - loads welcome text and quick overview numbers from the service layer.</summary>
        private void LoadDashboardData()
        {
            string displayName = dashboardService.GetCustomerDisplayName(loggedInUsername);
            lblWelcome.Text = "Welcome Back, " + displayName + " 👋";
            htmlHeaderCustomer.Text = displayName + " 👤";

            // OOP - Encapsulation: overview data is returned as one DashboardOverview object
            DashboardOverview overview = dashboardService.GetOverview(loggedInUsername);
            lblCartCount.Text = overview.CartItems.ToString();
            lblOrdersCount.Text = overview.ActiveOrders.ToString();
            lblMedicinesCount.Text = overview.MedicinesAvailable.ToString();
        }

        private static void StyleStatCard(Guna2Panel card)
        {
            card.FillColor = ThemeColors.White;
            card.BorderColor = ThemeColors.InputBorder;
        }

        private void SetActiveNavButton(Guna2Button activeButton)
        {
            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavActiveButton(activeButton);
        }

        private void ShowComingSoon(string sectionName)
        {
            MessageBox.Show(
                sectionName + " will open in the next form.",
                "SmartMed Pharmacy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // --- Side Navigation Buttons ---

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavDashboard);
            htmlHeaderTitle.Text = "Customer Dashboard";
        }

        private void btnNavMedicines_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavMedicines);
            htmlHeaderTitle.Text = "Medicines";
            OpenMedicineStore();
        }

        private void btnNavCart_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavCart);
            htmlHeaderTitle.Text = "Shopping Cart";
            OpenCustomerCart();
        }

        private void btnNavOrders_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavOrders);
            htmlHeaderTitle.Text = "My Orders";
            OpenCustomerOrders();
        }

        private void btnNavPrescription_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavPrescription);
            htmlHeaderTitle.Text = "Prescription";
            OpenPrescriptionUpload();
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavProfile);
            htmlHeaderTitle.Text = "My Profile";
            OpenCustomerProfile();
        }

        private void btnNavOffers_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavOffers);
            htmlHeaderTitle.Text = "Offers";
            OpenOffersDiscounts();
        }

        private void btnNavHistory_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavHistory);
            htmlHeaderTitle.Text = "Order History";
            OpenOrderHistory();
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            CustomerNavigationHelper.Logout(this);
        }

        // --- Customer Services Buttons ---

        private void btnSearchMedicines_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavMedicines);
            OpenMedicineStore();
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavCart);
            OpenCustomerCart();
        }

        private void btnTrackOrders_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavOrders);
            OpenCustomerOrders();
        }

        private void btnUploadPrescription_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavPrescription);
            OpenPrescriptionUpload();
        }

        private void btnManageProfile_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavProfile);
            OpenCustomerProfile();
        }

        private void btnDiscountsOffers_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNavOffers);
            OpenOffersDiscounts();
        }

        private void OpenMedicineStore()
        {
            using (MedicineStoreForm medicineStoreForm = new MedicineStoreForm(loggedInUsername))
            {
                medicineStoreForm.ShowDialog();
            }
        }

        private void OpenCustomerCart()
        {
            using (CustomerCartForm cartForm = new CustomerCartForm(loggedInUsername))
            {
                cartForm.ShowDialog();
            }

            LoadDashboardData();
        }

        private void OpenCustomerOrders()
        {
            using (CustomerOrdersForm ordersForm = new CustomerOrdersForm(loggedInUsername))
            {
                ordersForm.ShowDialog();
            }

            LoadDashboardData();
        }

        private void OpenPrescriptionUpload()
        {
            using (PrescriptionUploadForm prescriptionForm = new PrescriptionUploadForm(loggedInUsername))
            {
                prescriptionForm.ShowDialog();
            }
        }

        private void OpenCustomerProfile()
        {
            using (CustomerProfileForm profileForm = new CustomerProfileForm(loggedInUsername))
            {
                profileForm.ShowDialog();
            }

            LoadDashboardData();
        }

        private void OpenOffersDiscounts()
        {
            using (OffersDiscountsForm offersForm = new OffersDiscountsForm(loggedInUsername))
            {
                offersForm.ShowDialog();
            }
        }

        private void OpenOrderHistory()
        {
            using (CustomerOrderHistoryForm historyForm = new CustomerOrderHistoryForm(loggedInUsername))
            {
                historyForm.ShowDialog();
            }
        }
    }
}
