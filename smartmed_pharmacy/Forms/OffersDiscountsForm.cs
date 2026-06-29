using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Controls;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 10 - Offers and Discounts page (green/white SmartMed theme).
    /// OOP - Encapsulation: private fields keep username and promotion service inside this form.
    /// </summary>
    public partial class OffersDiscountsForm : Form
    {
        // OOP - Encapsulation: logged-in customer username
        private readonly string loggedInUsername;

        // OOP - Abstraction: offer data loaded through IPromotionService
        private readonly IPromotionService promotionService;

        public OffersDiscountsForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: PromotionService implements IPromotionService
            promotionService = PharmacyDataStore.PromotionService;
            ApplyTheme();
        }

        private void OffersDiscountsForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindOffers();
            BindSpecialPromotions();
            htmlHeaderCustomer.Text = loggedInUsername + " ðŸ‘¤";
            SetActiveSideNav(btnNavOffers);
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
            pnlSpecialPromotions.FillColor = ThemeColors.White;
            pnlDivider.FillColor = ThemeColors.InputBorder;
            pnlSideDivider.FillColor = ThemeColors.LogoInner;

            htmlHeaderTitle.ForeColor = ThemeColors.White;
            htmlHeaderCustomer.ForeColor = ThemeColors.White;
            htmlSideBrand.ForeColor = ThemeColors.White;
            htmlSideSub.ForeColor = ThemeColors.InputBorder;
            htmlSpecialPromotionsTitle.ForeColor = ThemeColors.DarkGreen;
            htmlPromotion1.ForeColor = ThemeColors.TextDark;
            htmlPromotion2.ForeColor = ThemeColors.TextDark;

            lblFormTitle.ForeColor = ThemeColors.DarkGreen;
            lblOffersSectionTitle.ForeColor = ThemeColors.DarkGreen;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblOffersSectionTitle);

            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StyleTopNavButton(btnBackToDashboard);
        }


        private void BindOffers()
        {
            List<MedicineOfferDetail> offers = promotionService.GetActiveMedicineOffers();

            flpOfferCards.SuspendLayout();
            flpOfferCards.Controls.Clear();

            foreach (MedicineOfferDetail offer in offers)
            {
                // OOP - Inheritance: OfferCardControl displays each MedicineOfferDetail
                OfferCardControl card = new OfferCardControl();
                card.BindOffer(offer);
                card.ViewMedicine += OfferCard_ViewMedicine;
                flpOfferCards.Controls.Add(card);
            }

            flpOfferCards.ResumeLayout();
        }

        private void BindSpecialPromotions()
        {
            List<string> promotions = promotionService.GetSpecialPromotions();
            htmlPromotion1.Text = promotions.Count > 0 ? promotions[0] : string.Empty;
            htmlPromotion2.Text = promotions.Count > 1 ? promotions[1] : string.Empty;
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

        // OOP - Abstraction: opens Medicine Store and focuses selected medicine
        private void OfferCard_ViewMedicine(object sender, MedicineOfferEventArgs e)
        {
            Close();
            using (MedicineStoreForm medicineStoreForm = new MedicineStoreForm(loggedInUsername, e.MedicineName))
            {
                medicineStoreForm.ShowDialog();
            }
        }

        // OOP - Encapsulation: returns customer to dashboard
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Close();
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
            Close();
            using (CustomerProfileForm profileForm = new CustomerProfileForm(loggedInUsername))
            {
                profileForm.ShowDialog();
            }
        }

        private void btnNavOffers_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOffers);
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
