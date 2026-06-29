using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Admin dialog showing order history for a selected customer.
    /// </summary>
    public partial class AdminCustomerOrderHistoryDialog : Form
    {
        private readonly string _customerName;
        private readonly List<PharmacyOrder> _orders;

        public AdminCustomerOrderHistoryDialog(string customerName, List<PharmacyOrder> orders)
        {
            InitializeComponent();
            _customerName = customerName;
            _orders = orders ?? new List<PharmacyOrder>();
            ApplyTheme();
        }

        private void AdminCustomerOrderHistoryDialog_Load(object sender, EventArgs e)
        {
            Text = "Order History - " + _customerName;
            lblTitle.Text = "Order History: " + _customerName;
            BindOrders();
        }

        private void ApplyTheme()
        {
            BackColor = AdminThemeColors.LightMint;
            pnlHeader.FillColor = AdminThemeColors.PrimaryTeal;
            lblTitle.ForeColor = AdminThemeColors.White;
            lblTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            AdminFormTheme.StylePrimaryButton(btnClose);
        }

        private void BindOrders()
        {
            dgvOrders.Rows.Clear();

            foreach (PharmacyOrder order in _orders)
            {
                dgvOrders.Rows.Add(
                    order.DisplayOrderId,
                    order.FormattedDate,
                    order.MedicineSummary,
                    order.DisplayTotal,
                    order.StatusBadge);
            }

            if (_orders.Count == 0)
            {
                dgvOrders.Rows.Add("—", "—", "No orders found.", "—", "—");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
