using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Controls
{
    /// <summary>
    /// OOP - Inheritance: reusable offer card built on UserControl.
    /// OOP - Encapsulation: offer details and button click stay inside this control.
    /// </summary>
    public class OfferCardControl : UserControl
    {
        private MedicineOfferDetail offerDetail;

        private readonly Guna2Panel pnlOfferCard;
        private readonly Guna2HtmlLabel htmlMedicineName;
        private readonly Guna2HtmlLabel htmlCategory;
        private readonly Guna2HtmlLabel htmlNormalPrice;
        private readonly Guna2HtmlLabel htmlDiscount;
        private readonly Guna2HtmlLabel htmlNewPrice;
        private readonly Guna2Button btnViewMedicine;

        public event EventHandler<MedicineOfferEventArgs> ViewMedicine;

        public OfferCardControl()
        {
            Size = new Size(400, 220);
            Margin = new Padding(12, 8, 12, 8);
            BackColor = ThemeColors.LightGreen;

            pnlOfferCard = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = ThemeColors.White,
                BorderColor = ThemeColors.InputBorder,
                BorderRadius = 12,
                BorderThickness = 1
            };

            htmlMedicineName = CreateHtmlLabel(20, 16, 360, 32, "💊 PANADOL", 14F, ThemeColors.DarkGreen);
            htmlCategory = CreateHtmlLabel(20, 52, 360, 24, "Category: Pain Relief", 10F, ThemeColors.TextMuted);
            htmlNormalPrice = CreateHtmlLabel(20, 82, 360, 24, "Normal Price : Rs.100", 10F, ThemeColors.TextDark);
            htmlDiscount = CreateHtmlLabel(20, 108, 360, 24, "Discount : 10% OFF", 10F, ThemeColors.PrimaryGreen);
            htmlNewPrice = CreateHtmlLabel(20, 134, 360, 24, "New Price : Rs.90", 10.5F, ThemeColors.DarkGreen);

            btnViewMedicine = new Guna2Button
            {
                Location = new Point(110, 168),
                Size = new Size(180, 38),
                Text = "VIEW MEDICINE",
                Cursor = Cursors.Hand
            };
            SmartMedFormTheme.StylePrimaryButton(btnViewMedicine);
            // OOP - Encapsulation: VIEW MEDICINE click handled inside OfferCardControl
            btnViewMedicine.Click += BtnViewMedicine_Click;

            pnlOfferCard.Controls.Add(htmlMedicineName);
            pnlOfferCard.Controls.Add(htmlCategory);
            pnlOfferCard.Controls.Add(htmlNormalPrice);
            pnlOfferCard.Controls.Add(htmlDiscount);
            pnlOfferCard.Controls.Add(htmlNewPrice);
            pnlOfferCard.Controls.Add(btnViewMedicine);
            Controls.Add(pnlOfferCard);
        }

        /// <summary>OOP - Polymorphism: binds any MedicineOfferDetail built from Promotion data.</summary>
        public void BindOffer(MedicineOfferDetail detail)
        {
            offerDetail = detail;

            htmlMedicineName.Text = "💊 " + detail.Medicine.Name;
            htmlCategory.Text = "Category: " + detail.Medicine.Category;
            htmlNormalPrice.Text = "Normal Price : Rs." + detail.OriginalPrice.ToString("0.##");
            htmlDiscount.Text = "Discount : " + detail.DiscountLabel;
            htmlNewPrice.Text = "<b>New Price : Rs." + detail.FinalPrice.ToString("0.##") + "</b>";
        }

        // OOP - Abstraction: raises ViewMedicine event with selected medicine name
        private void BtnViewMedicine_Click(object sender, EventArgs e)
        {
            if (offerDetail == null || offerDetail.Medicine == null)
            {
                return;
            }

            ViewMedicine?.Invoke(this, new MedicineOfferEventArgs(offerDetail.Medicine.Name));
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
