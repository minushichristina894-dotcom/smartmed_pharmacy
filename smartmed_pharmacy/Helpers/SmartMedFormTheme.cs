using System.Drawing;
using System.Windows.Forms;
using smartmed_pharmacy.Helpers;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Abstraction / Encapsulation: shared SmartMed theme styling for all forms.
    /// This is a helper class only — NOT a WinForm page. Open CustomerDashboardForm.cs [Design] for Form 04.
    /// </summary>
    public static class SmartMedFormTheme
    {
        /// <summary>Removes default Guna blue from all button states.</summary>
        public static void ClearDefaultButtonColors(Guna.UI2.WinForms.Guna2Button button)
        {
            button.UseTransparentBackground = false;
            button.DisabledState.BorderColor = ThemeColors.InputBorder;
            button.DisabledState.CustomBorderColor = ThemeColors.InputBorder;
            button.DisabledState.FillColor = ThemeColors.InputBorder;
            button.DisabledState.ForeColor = ThemeColors.TextMuted;
        }

        /// <summary>Primary green filled button (LOGOUT, main actions).</summary>
        public static void StylePrimaryButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.PrimaryGreen;
            button.ForeColor = ThemeColors.White;
            button.BorderColor = ThemeColors.PrimaryGreen;
            button.BorderThickness = 0;
            button.BorderRadius = 10;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.DarkGreen;
            button.HoverState.ForeColor = ThemeColors.White;
            button.HoverState.BorderColor = ThemeColors.DarkGreen;
            button.PressedColor = ThemeColors.DarkGreen;
        }

        /// <summary>Top navigation button on white bar.</summary>
        public static void StyleTopNavButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.White;
            button.ForeColor = ThemeColors.PrimaryGreen;
            button.BorderColor = ThemeColors.White;
            button.BorderThickness = 0;
            button.BorderRadius = 8;
            button.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.LightGreen;
            button.HoverState.ForeColor = ThemeColors.DarkGreen;
            button.HoverState.BorderColor = ThemeColors.LightGreen;
            button.PressedColor = ThemeColors.LightGreen;
        }

        /// <summary>Active top navigation button.</summary>
        public static void StyleTopNavActiveButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.PrimaryGreen;
            button.ForeColor = ThemeColors.White;
            button.BorderColor = ThemeColors.PrimaryGreen;
            button.BorderThickness = 0;
            button.BorderRadius = 8;
            button.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.DarkGreen;
            button.HoverState.ForeColor = ThemeColors.White;
            button.HoverState.BorderColor = ThemeColors.DarkGreen;
            button.PressedColor = ThemeColors.DarkGreen;
        }

        /// <summary>Logout button in top navigation row.</summary>
        public static void StyleLogoutNavButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.White;
            button.ForeColor = ThemeColors.PrimaryGreen;
            button.BorderColor = ThemeColors.PrimaryGreen;
            button.BorderThickness = 2;
            button.BorderRadius = 8;
            button.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.LightGreen;
            button.HoverState.ForeColor = ThemeColors.DarkGreen;
            button.HoverState.BorderColor = ThemeColors.DarkGreen;
            button.PressedColor = ThemeColors.LightGreen;
        }

        /// <summary>Side navigation button on dark green panel.</summary>
        public static void StyleSideNavButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.DarkGreen;
            button.ForeColor = ThemeColors.White;
            button.BorderColor = ThemeColors.DarkGreen;
            button.BorderThickness = 0;
            button.BorderRadius = 10;
            button.TextAlign = HorizontalAlignment.Left;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.PrimaryGreen;
            button.HoverState.ForeColor = ThemeColors.White;
            button.HoverState.BorderColor = ThemeColors.PrimaryGreen;
            button.PressedColor = ThemeColors.PrimaryGreen;
        }

        /// <summary>Active/selected side navigation button.</summary>
        public static void StyleSideNavActiveButton(Guna.UI2.WinForms.Guna2Button button)
        {
            StyleSideNavButton(button);
            button.FillColor = ThemeColors.PrimaryGreen;
            button.HoverState.FillColor = ThemeColors.PrimaryGreen;
        }

        /// <summary>Logout button at bottom of dark green sidebar.</summary>
        public static void StyleSideLogoutButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.DarkGreen;
            button.ForeColor = ThemeColors.White;
            button.BorderColor = ThemeColors.InputBorder;
            button.BorderThickness = 2;
            button.BorderRadius = 10;
            button.TextAlign = HorizontalAlignment.Left;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.PrimaryGreen;
            button.HoverState.ForeColor = ThemeColors.White;
            button.HoverState.BorderColor = ThemeColors.White;
            button.PressedColor = ThemeColors.PrimaryGreen;
        }

        /// <summary>Category filter chip (inactive).</summary>
        public static void StyleCategoryChipButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.White;
            button.ForeColor = ThemeColors.PrimaryGreen;
            button.BorderColor = ThemeColors.InputBorder;
            button.BorderThickness = 1;
            button.BorderRadius = 18;
            button.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.LightGreen;
            button.HoverState.ForeColor = ThemeColors.DarkGreen;
            button.HoverState.BorderColor = ThemeColors.PrimaryGreen;
            button.PressedColor = ThemeColors.LightGreen;
        }

        /// <summary>Active category filter chip.</summary>
        public static void StyleCategoryChipActiveButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.PrimaryGreen;
            button.ForeColor = ThemeColors.White;
            button.BorderColor = ThemeColors.PrimaryGreen;
            button.BorderThickness = 1;
            button.BorderRadius = 18;
            button.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.DarkGreen;
            button.HoverState.ForeColor = ThemeColors.White;
            button.HoverState.BorderColor = ThemeColors.DarkGreen;
            button.PressedColor = ThemeColors.DarkGreen;
        }

        /// <summary>White service card button with green hover.</summary>
        public static void StyleServiceButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearDefaultButtonColors(button);
            button.FillColor = ThemeColors.White;
            button.ForeColor = ThemeColors.TextDark;
            button.BorderColor = ThemeColors.InputBorder;
            button.BorderThickness = 1;
            button.BorderRadius = 12;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = ThemeColors.LightGreen;
            button.HoverState.ForeColor = ThemeColors.PrimaryGreen;
            button.HoverState.BorderColor = ThemeColors.PrimaryGreen;
            button.PressedColor = ThemeColors.LightGreen;
        }
    }
}
