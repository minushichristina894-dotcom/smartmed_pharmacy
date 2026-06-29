using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Controls
{
    /// <summary>
    /// OOP - Inheritance: reusable previous order card built on UserControl.
    /// OOP - Encapsulation: order data and VIEW DETAILS click stay inside this control.
    /// </summary>
    public class OrderHistoryCardControl : UserControl
    {
        private PharmacyOrder order;

        private readonly Guna2Panel pnlOrderCard;
        private readonly Guna2HtmlLabel htmlOrderId;
        private readonly Guna2HtmlLabel htmlOrderDate;
        private readonly Guna2HtmlLabel htmlMedicinesTitle;
        private readonly Guna2HtmlLabel htmlMedicines;
        private readonly Guna2HtmlLabel htmlTotalAmount;
        private readonly Guna2HtmlLabel htmlStatus;
        private readonly Guna2Button btnViewDetails;

        public event EventHandler<OrderHistoryEventArgs> ViewDetails;

        public OrderHistoryCardControl()
        {
            Size = new Size(400, 250);
            Margin = new Padding(12, 8, 12, 8);
            BackColor = ThemeColors.LightGreen;

            pnlOrderCard = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = ThemeColors.White,
                BorderColor = ThemeColors.InputBorder,
                BorderRadius = 12,
                BorderThickness = 1
            };

            htmlOrderId = CreateHtmlLabel(20, 16, 360, 24, "Order ID : #1001", 11F, ThemeColors.DarkGreen);
            htmlOrderDate = CreateHtmlLabel(20, 42, 360, 22, "Date : 10/06/2026", 10F, ThemeColors.TextDark);
            htmlMedicinesTitle = CreateHtmlLabel(20, 70, 360, 22, "Medicines:", 10F, ThemeColors.TextDark);
            htmlMedicines = CreateHtmlLabel(20, 94, 360, 56, "• Panadol", 10F, ThemeColors.TextDark);
            htmlTotalAmount = CreateHtmlLabel(20, 154, 360, 22, "Total Amount : Rs.480", 10F, ThemeColors.DarkGreen);
            htmlStatus = CreateHtmlLabel(20, 178, 360, 22, "Status : Delivered 🟢", 10F, ThemeColors.PrimaryGreen);

            btnViewDetails = new Guna2Button
            {
                Location = new Point(110, 204),
                Size = new Size(180, 36),
                Text = "VIEW DETAILS",
                Cursor = Cursors.Hand
            };
            SmartMedFormTheme.StylePrimaryButton(btnViewDetails);
            // OOP - Encapsulation: VIEW DETAILS click handled inside OrderHistoryCardControl
            btnViewDetails.Click += BtnViewDetails_Click;

            pnlOrderCard.Controls.Add(htmlOrderId);
            pnlOrderCard.Controls.Add(htmlOrderDate);
            pnlOrderCard.Controls.Add(htmlMedicinesTitle);
            pnlOrderCard.Controls.Add(htmlMedicines);
            pnlOrderCard.Controls.Add(htmlTotalAmount);
            pnlOrderCard.Controls.Add(htmlStatus);
            pnlOrderCard.Controls.Add(btnViewDetails);
            Controls.Add(pnlOrderCard);
        }

        /// <summary>OOP - Polymorphism: binds any PharmacyOrder record from history service.</summary>
        public void BindOrder(PharmacyOrder pharmacyOrder)
        {
            order = pharmacyOrder;

            htmlOrderId.Text = "Order ID : " + pharmacyOrder.DisplayOrderId;
            htmlOrderDate.Text = "Date : " + pharmacyOrder.FormattedDate;
            htmlMedicines.Text = pharmacyOrder.MedicineBulletList.Replace(
                Environment.NewLine,
                "<br/>");
            htmlTotalAmount.Text = "Total Amount : " + pharmacyOrder.DisplayTotal;
            htmlStatus.Text = "Status : " + OrderStatusHelper.GetHistoryStatusBadge(pharmacyOrder.Status);
        }

        // OOP - Abstraction: raises ViewDetails event with selected order
        private void BtnViewDetails_Click(object sender, EventArgs e)
        {
            if (order == null)
            {
                return;
            }

            ViewDetails?.Invoke(this, new OrderHistoryEventArgs(order));
        }

        private static Guna2HtmlLabel CreateHtmlLabel(int x, int y, int width, int height, string text, float fontSize, Color color)
        {
            return new Guna2HtmlLabel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", fontSize, FontStyle.Regular),
                ForeColor = color,
                Text = text
            };
        }
    }
}
