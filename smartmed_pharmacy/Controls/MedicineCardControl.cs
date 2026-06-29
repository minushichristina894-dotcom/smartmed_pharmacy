using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Controls
{
    /// <summary>
    /// OOP - Encapsulation: each medicine card keeps its own quantity and buy-type state.
    /// OOP - Inheritance: UserControl base provides reusable UI building block.
    /// </summary>
    public class MedicineCardControl : UserControl
    {
        // OOP - Encapsulation: medicine data hidden behind BindMedicine()
        private MedicineItem medicine;
        private MedicinePriceOption selectedOption;
        private int quantity = 1;

        private readonly Guna2Panel cardPanel;
        private readonly Label lblIcon;
        private readonly Label lblName;
        private readonly Label lblCategory;
        private readonly Label lblDosage;
        private readonly Label lblPrice;
        private readonly Label lblStock;
        private readonly Label lblExpiry;
        private readonly Label lblBuyType;
        private readonly Guna2ComboBox cmbBuyType;
        private readonly Label lblQtyTitle;
        private readonly Guna2Button btnMinus;
        private readonly Label lblQtyValue;
        private readonly Guna2Button btnPlus;
        private readonly Guna2Button btnAddToCart;

        public event EventHandler<MedicineCartEventArgs> AddToCart;

        public MedicineCardControl()
        {
            Size = new Size(300, 420);
            Margin = new Padding(12, 8, 12, 8);
            BackColor = ThemeColors.LightGreen;

            cardPanel = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = ThemeColors.White,
                BorderColor = ThemeColors.InputBorder,
                BorderRadius = 12,
                BorderThickness = 1
            };

            lblIcon = CreateLabel(16, 14, 268, 36, "💊", 28F, FontStyle.Regular, ThemeColors.PrimaryGreen, ContentAlignment.MiddleCenter);
            lblName = CreateLabel(16, 52, 268, 32, "PANADOL", 13F, FontStyle.Bold, ThemeColors.DarkGreen, ContentAlignment.MiddleCenter);
            lblCategory = CreateLabel(20, 88, 260, 22, "Pain Relief", 9.5F, FontStyle.Regular, ThemeColors.TextMuted, ContentAlignment.MiddleCenter);
            lblDosage = CreateLabel(20, 112, 260, 22, "500mg", 9.5F, FontStyle.Regular, ThemeColors.TextDark, ContentAlignment.MiddleCenter);
            lblPrice = CreateLabel(20, 138, 260, 24, "Rs.10 Tablet", 10F, FontStyle.Bold, ThemeColors.PrimaryGreen, ContentAlignment.MiddleCenter);
            lblStock = CreateLabel(20, 168, 260, 22, "Stock: Available", 9F, FontStyle.Regular, ThemeColors.TextDark, ContentAlignment.MiddleCenter);
            lblExpiry = CreateLabel(20, 192, 260, 22, "Expiry 2027", 9F, FontStyle.Regular, ThemeColors.TextMuted, ContentAlignment.MiddleCenter);

            lblBuyType = CreateLabel(20, 224, 80, 22, "Buy Type", 9F, FontStyle.Bold, ThemeColors.DarkGreen, ContentAlignment.MiddleLeft);

            cmbBuyType = new Guna2ComboBox
            {
                Location = new Point(20, 248),
                Size = new Size(260, 34),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.Transparent,
                BorderColor = ThemeColors.InputBorder,
                FocusedColor = ThemeColors.PrimaryGreen,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = ThemeColors.TextDark,
                ItemHeight = 28
            };
            cmbBuyType.SelectedIndexChanged += CmbBuyType_SelectedIndexChanged;

            lblQtyTitle = CreateLabel(20, 292, 40, 22, "Qty", 9F, FontStyle.Bold, ThemeColors.DarkGreen, ContentAlignment.MiddleLeft);

            btnMinus = CreateQtyButton("-", 100, 288);
            lblQtyValue = CreateLabel(148, 290, 44, 28, "1", 11F, FontStyle.Bold, ThemeColors.DarkGreen, ContentAlignment.MiddleCenter);
            btnPlus = CreateQtyButton("+", 200, 288);

            btnAddToCart = new Guna2Button
            {
                Location = new Point(48, 368),
                Size = new Size(204, 38),
                Text = "ADD TO CART",
                Cursor = Cursors.Hand
            };
            SmartMedFormTheme.StylePrimaryButton(btnAddToCart);
            // OOP - Encapsulation: ADD TO CART click handled inside MedicineCardControl
            btnAddToCart.Click += BtnAddToCart_Click;

            cardPanel.Controls.Add(lblIcon);
            cardPanel.Controls.Add(lblName);
            cardPanel.Controls.Add(lblCategory);
            cardPanel.Controls.Add(lblDosage);
            cardPanel.Controls.Add(lblPrice);
            cardPanel.Controls.Add(lblStock);
            cardPanel.Controls.Add(lblExpiry);
            cardPanel.Controls.Add(lblBuyType);
            cardPanel.Controls.Add(cmbBuyType);
            cardPanel.Controls.Add(lblQtyTitle);
            cardPanel.Controls.Add(btnMinus);
            cardPanel.Controls.Add(lblQtyValue);
            cardPanel.Controls.Add(btnPlus);
            cardPanel.Controls.Add(btnAddToCart);

            Controls.Add(cardPanel);
        }

        /// <summary>OOP - Polymorphism: accepts any MedicineItem (subtype of StoreItem).</summary>
        public void BindMedicine(MedicineItem item, bool showExpiryWarning)
        {
            medicine = item;
            quantity = 1;
            selectedOption = item.PriceOptions.First();

            lblName.Text = item.Name;
            lblCategory.Text = item.Category;
            lblDosage.Text = item.Dosage;
            lblStock.Text = "Stock: " + (item.IsAvailable ? "Available" : "Out of Stock");
            lblExpiry.Text = (showExpiryWarning ? "⚠ " : string.Empty) + "Expiry " + item.ExpiryYear;

            cmbBuyType.DataSource = null;
            cmbBuyType.DataSource = item.PriceOptions.ToList();
            cmbBuyType.DisplayMember = "OptionName";

            UpdatePriceLabel();
            lblQtyValue.Text = quantity.ToString();
        }

        private void CmbBuyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            MedicinePriceOption option = cmbBuyType.SelectedItem as MedicinePriceOption;
            if (option == null)
            {
                return;
            }

            selectedOption = option;
            UpdatePriceLabel();
        }

        // OOP - Abstraction: raises AddToCart event with MedicineCartEventArgs
        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (medicine == null || selectedOption == null)
            {
                return;
            }

            AddToCart?.Invoke(this, new MedicineCartEventArgs(medicine, selectedOption, quantity));
        }

        // OOP - Encapsulation: quantity minus kept inside the card control
        private void BtnMinus_Click(object sender, EventArgs e)
        {
            if (quantity > 1)
            {
                quantity--;
                lblQtyValue.Text = quantity.ToString();
            }
        }

        // OOP - Encapsulation: quantity plus kept inside the card control
        private void BtnPlus_Click(object sender, EventArgs e)
        {
            quantity++;
            lblQtyValue.Text = quantity.ToString();
        }

        private void UpdatePriceLabel()
        {
            if (selectedOption == null)
            {
                return;
            }

            string unitLabel = selectedOption.UnitDescription.Contains("Tablet")
                ? "Tablet"
                : selectedOption.OptionName;

            lblPrice.Text = "Rs." + selectedOption.UnitPrice.ToString("0.##") + " " + unitLabel;
        }

        private Guna2Button CreateQtyButton(string text, int x, int y)
        {
            Guna2Button button = new Guna2Button
            {
                Location = new Point(x, y),
                Size = new Size(40, 32),
                Text = text,
                Cursor = Cursors.Hand
            };
            SmartMedFormTheme.StyleTopNavButton(button);

            if (text == "-")
            {
                button.Click += BtnMinus_Click;
            }
            else
            {
                button.Click += BtnPlus_Click;
            }

            return button;
        }

        private static Label CreateLabel(int x, int y, int w, int h, string text, float fontSize, FontStyle style, Color color, ContentAlignment align)
        {
            return new Label
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                Text = text,
                Font = new Font("Segoe UI", fontSize, style),
                ForeColor = color,
                BackColor = ThemeColors.White,
                TextAlign = align
            };
        }
    }
}
