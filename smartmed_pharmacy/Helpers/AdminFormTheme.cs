using System.Drawing;
using System.Windows.Forms;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Abstraction: shared admin theme styling separate from customer SmartMedFormTheme.
    /// </summary>
    public static class AdminFormTheme
    {
        public static void StylePrimaryButton(Guna.UI2.WinForms.Guna2Button button)
        {
            SmartMedFormTheme.ClearDefaultButtonColors(button);
            button.FillColor = AdminThemeColors.PrimaryTeal;
            button.ForeColor = AdminThemeColors.White;
            button.BorderColor = AdminThemeColors.PrimaryTeal;
            button.BorderThickness = 0;
            button.BorderRadius = 10;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = AdminThemeColors.DarkTeal;
            button.HoverState.ForeColor = AdminThemeColors.White;
            button.HoverState.BorderColor = AdminThemeColors.DarkTeal;
            button.PressedColor = AdminThemeColors.DarkTeal;
        }

        /// <summary>OOP - Polymorphism: accent style reuses primary button logic with lighter teal.</summary>
        public static void StyleAccentButton(Guna.UI2.WinForms.Guna2Button button)
        {
            StylePrimaryButton(button);
            button.FillColor = AdminThemeColors.AccentTeal;
            button.BorderColor = AdminThemeColors.AccentTeal;
            button.HoverState.FillColor = AdminThemeColors.PrimaryTeal;
            button.HoverState.BorderColor = AdminThemeColors.PrimaryTeal;
            button.PressedColor = AdminThemeColors.PrimaryTeal;
        }

        public static void StyleSideNavButton(Guna.UI2.WinForms.Guna2Button button)
        {
            SmartMedFormTheme.ClearDefaultButtonColors(button);
            button.FillColor = AdminThemeColors.DarkTeal;
            button.ForeColor = AdminThemeColors.White;
            button.BorderColor = AdminThemeColors.DarkTeal;
            button.BorderThickness = 0;
            button.BorderRadius = 10;
            button.TextAlign = HorizontalAlignment.Left;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = AdminThemeColors.PrimaryTeal;
            button.HoverState.ForeColor = AdminThemeColors.White;
            button.HoverState.BorderColor = AdminThemeColors.PrimaryTeal;
            button.PressedColor = AdminThemeColors.PrimaryTeal;
        }

        public static void StyleSideNavActiveButton(Guna.UI2.WinForms.Guna2Button button)
        {
            StyleSideNavButton(button);
            button.FillColor = AdminThemeColors.PrimaryTeal;
            button.HoverState.FillColor = AdminThemeColors.PrimaryTeal;
        }

        public static void StyleSideLogoutButton(Guna.UI2.WinForms.Guna2Button button)
        {
            SmartMedFormTheme.ClearDefaultButtonColors(button);
            button.FillColor = AdminThemeColors.DarkTeal;
            button.ForeColor = AdminThemeColors.White;
            button.BorderColor = AdminThemeColors.CardBorder;
            button.BorderThickness = 2;
            button.BorderRadius = 10;
            button.TextAlign = HorizontalAlignment.Left;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = AdminThemeColors.PrimaryTeal;
            button.HoverState.ForeColor = AdminThemeColors.White;
            button.HoverState.BorderColor = AdminThemeColors.White;
            button.PressedColor = AdminThemeColors.PrimaryTeal;
        }

        public static void StyleStatCard(Guna.UI2.WinForms.Guna2Panel panel)
        {
            panel.FillColor = AdminThemeColors.White;
            panel.BorderColor = AdminThemeColors.CardBorder;
            panel.BorderThickness = 1;
            panel.BorderRadius = 12;
        }
    }
}
