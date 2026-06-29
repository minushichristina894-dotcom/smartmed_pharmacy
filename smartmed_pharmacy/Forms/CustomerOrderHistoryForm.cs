using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Controls;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 11 - Customer Order History page (green/white SmartMed theme).
    /// OOP - Encapsulation: private fields keep username and history service inside this form.
    /// </summary>
    public partial class CustomerOrderHistoryForm : Form
    {
        // OOP - Encapsulation: logged-in customer username
        private readonly string loggedInUsername;

        // OOP - Abstraction: order history uses interface, not repository details
        private readonly IOrderHistoryService orderHistoryService;

        public CustomerOrderHistoryForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: OrderHistoryService implements IOrderHistoryService
            orderHistoryService = PharmacyDataStore.OrderHistoryService;
            ApplyTheme();
        }

        private void CustomerOrderHistoryForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            BindOrderHistory();
            htmlHeaderCustomer.Text = orderHistoryService.GetCustomerName(loggedInUsername) + " ðŸ‘¤";
            SetActiveSideNav(btnNavHistory);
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
            pnlSearch.FillColor = ThemeColors.White;
            pnlExport.FillColor = ThemeColors.White;
            pnlDivider.FillColor = ThemeColors.InputBorder;
            pnlSideDivider.FillColor = ThemeColors.LogoInner;

            htmlHeaderTitle.ForeColor = ThemeColors.White;
            htmlHeaderCustomer.ForeColor = ThemeColors.White;
            htmlSideBrand.ForeColor = ThemeColors.White;
            htmlSideSub.ForeColor = ThemeColors.InputBorder;
            htmlExportIcon.ForeColor = ThemeColors.DarkGreen;
            htmlExportTitle.ForeColor = ThemeColors.DarkGreen;

            lblFormTitle.ForeColor = ThemeColors.DarkGreen;
            lblPreviousOrdersTitle.ForeColor = ThemeColors.DarkGreen;
            lblSearchOrder.ForeColor = ThemeColors.DarkGreen;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblPreviousOrdersTitle);
            StyleContentLabel(lblSearchOrder);

            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavHistory);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StyleTopNavButton(btnBackToDashboard);
            SmartMedFormTheme.StylePrimaryButton(btnSearch);
            SmartMedFormTheme.StylePrimaryButton(btnExportPDF);

            StyleTextBox(txtSearchOrder);
        }


        private void BindOrderHistory()
        {
            List<PharmacyOrder> orders = orderHistoryService.SearchHistory(loggedInUsername, txtSearchOrder.Text);

            flpOrderCards.SuspendLayout();
            flpOrderCards.Controls.Clear();

            foreach (PharmacyOrder order in orders)
            {
                // OOP - Inheritance: OrderHistoryCardControl displays each PharmacyOrder
                OrderHistoryCardControl card = new OrderHistoryCardControl();
                card.BindOrder(order);
                card.ViewDetails += OrderHistoryCard_ViewDetails;
                flpOrderCards.Controls.Add(card);
            }

            flpOrderCards.ResumeLayout();

            if (orders.Count == 0)
            {
                MessageBox.Show(
                    "No previous orders found for this search.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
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

        private void ShowOrderDetails(PharmacyOrder order)
        {
            if (order == null)
            {
                return;
            }

            StringBuilder details = new StringBuilder();
            details.AppendLine("Order " + order.DisplayOrderId);
            details.AppendLine("Date: " + order.FormattedDate);
            details.AppendLine("Status: " + OrderStatusHelper.GetHistoryStatusBadge(order.Status));
            details.AppendLine("Payment: " + order.PaymentMethod);
            details.AppendLine();
            details.AppendLine("Medicines:");

            foreach (OrderDetail item in order.Details)
            {
                details.AppendLine(
                    "- " + item.MedicineName + " (" + item.BuyType + ") x " + item.Quantity +
                    " = Rs." + item.LineTotal.ToString("0.##"));
            }

            details.AppendLine();
            details.AppendLine("Sub Total: Rs." + order.SubTotal.ToString("0.##"));
            details.AppendLine("Discount: Rs." + order.Discount.ToString("0.##"));
            details.AppendLine("Final Total: " + order.DisplayTotal);

            MessageBox.Show(
                details.ToString(),
                "SmartMed Pharmacy - Order Details",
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

        // OOP - Abstraction: card event opens full order details popup
        private void OrderHistoryCard_ViewDetails(object sender, OrderHistoryEventArgs e)
        {
            ShowOrderDetails(e.Order);
        }

        // OOP - Encapsulation: returns customer to dashboard
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        // OOP - Abstraction: search uses IOrderHistoryService filter method
        private void btnSearch_Click(object sender, EventArgs e)
        {
            BindOrderHistory();
        }

        // OOP - Polymorphism: PDF export uses IOrderHistoryService and report exporter
        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Title = "Export Order History";
                    dialog.Filter = "PDF Files|*.pdf";
                    dialog.FileName = "SmartMed_Order_History.pdf";

                    if (dialog.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    orderHistoryService.ExportHistoryPdf(loggedInUsername, dialog.FileName);

                    MessageBox.Show(
                        "Order history exported successfully.\nSaved to:\n" + dialog.FileName,
                        "SmartMed Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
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
            Close();
            using (CustomerProfileForm profileForm = new CustomerProfileForm(loggedInUsername))
            {
                profileForm.ShowDialog();
            }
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
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            CustomerNavigationHelper.Logout(this);
        }
    }
}
