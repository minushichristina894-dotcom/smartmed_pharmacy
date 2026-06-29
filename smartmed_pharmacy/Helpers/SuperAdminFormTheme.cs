using System.Drawing;
using System.Windows.Forms;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Abstraction: shared super-admin theme styling with gold accent highlights.
    /// </summary>
    public static class SuperAdminFormTheme
    {
        public static void StylePrimaryButton(Guna.UI2.WinForms.Guna2Button button)
        {
            SmartMedFormTheme.ClearDefaultButtonColors(button);
            button.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            button.ForeColor = SuperAdminThemeColors.White;
            button.BorderColor = SuperAdminThemeColors.GoldBorder;
            button.BorderThickness = 1;
            button.BorderRadius = 10;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = SuperAdminThemeColors.DarkRoyal;
            button.HoverState.ForeColor = SuperAdminThemeColors.White;
            button.HoverState.BorderColor = SuperAdminThemeColors.GoldAccent;
            button.PressedColor = SuperAdminThemeColors.DarkRoyal;
        }

        /// <summary>OOP - Polymorphism: gold accent for SAVE / DELETE actions.</summary>
        public static void StyleAccentButton(Guna.UI2.WinForms.Guna2Button button)
        {
            StylePrimaryButton(button);
            button.FillColor = SuperAdminThemeColors.GoldAccent;
            button.BorderColor = SuperAdminThemeColors.GoldBorder;
            button.ForeColor = SuperAdminThemeColors.DarkRoyal;
            button.HoverState.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            button.HoverState.ForeColor = SuperAdminThemeColors.White;
            button.HoverState.BorderColor = SuperAdminThemeColors.GoldAccent;
            button.PressedColor = SuperAdminThemeColors.DarkRoyal;
        }

        public static void StyleSideNavButton(Guna.UI2.WinForms.Guna2Button button)
        {
            SmartMedFormTheme.ClearDefaultButtonColors(button);
            button.FillColor = SuperAdminThemeColors.DarkRoyal;
            button.ForeColor = SuperAdminThemeColors.White;
            button.BorderColor = SuperAdminThemeColors.DarkRoyal;
            button.BorderThickness = 0;
            button.BorderRadius = 10;
            button.TextAlign = HorizontalAlignment.Left;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            button.HoverState.ForeColor = SuperAdminThemeColors.White;
            button.HoverState.BorderColor = SuperAdminThemeColors.GoldAccent;
            button.PressedColor = SuperAdminThemeColors.PrimaryRoyal;
        }

        /// <summary>OOP - Polymorphism: active nav reuses side button style with gold border.</summary>
        public static void StyleSideNavActiveButton(Guna.UI2.WinForms.Guna2Button button)
        {
            StyleSideNavButton(button);
            button.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            button.BorderColor = SuperAdminThemeColors.GoldAccent;
            button.BorderThickness = 2;
            button.HoverState.FillColor = SuperAdminThemeColors.PrimaryRoyal;
        }

        public static void StyleSideLogoutButton(Guna.UI2.WinForms.Guna2Button button)
        {
            SmartMedFormTheme.ClearDefaultButtonColors(button);
            button.FillColor = SuperAdminThemeColors.DarkRoyal;
            button.ForeColor = SuperAdminThemeColors.White;
            button.BorderColor = SuperAdminThemeColors.GoldBorder;
            button.BorderThickness = 2;
            button.BorderRadius = 10;
            button.TextAlign = HorizontalAlignment.Left;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            button.HoverState.ForeColor = SuperAdminThemeColors.White;
            button.HoverState.BorderColor = SuperAdminThemeColors.GoldAccent;
            button.PressedColor = SuperAdminThemeColors.PrimaryRoyal;
        }

        public static void StyleStatCard(Guna.UI2.WinForms.Guna2Panel panel)
        {
            panel.FillColor = SuperAdminThemeColors.White;
            panel.BorderColor = SuperAdminThemeColors.CardBorder;
            panel.BorderThickness = 1;
            panel.BorderRadius = 12;
        }

        /// <summary>OOP - Polymorphism: summary cards use gold left accent via thicker border.</summary>
        public static void StyleSummaryCard(Guna.UI2.WinForms.Guna2Panel panel)
        {
            StyleStatCard(panel);
            panel.BorderColor = SuperAdminThemeColors.GoldBorder;
            panel.BorderThickness = 1;
        }

        /// <summary>Primary action button for report screens (Generate).</summary>
        public static void StyleReportActionButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearSuperAdminButtonColors(button);
            button.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            button.ForeColor = SuperAdminThemeColors.White;
            button.BorderColor = SuperAdminThemeColors.PrimaryRoyal;
            button.BorderThickness = 0;
            button.BorderRadius = 10;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = SuperAdminThemeColors.DarkRoyal;
            button.HoverState.ForeColor = SuperAdminThemeColors.White;
            button.HoverState.BorderColor = SuperAdminThemeColors.DarkRoyal;
            button.PressedColor = SuperAdminThemeColors.DarkRoyal;
        }

        /// <summary>Secondary export action with gold accent.</summary>
        public static void StyleReportExportButton(Guna.UI2.WinForms.Guna2Button button)
        {
            ClearSuperAdminButtonColors(button);
            button.FillColor = SuperAdminThemeColors.GoldAccent;
            button.ForeColor = SuperAdminThemeColors.DarkRoyal;
            button.BorderColor = SuperAdminThemeColors.GoldBorder;
            button.BorderThickness = 1;
            button.BorderRadius = 10;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.HoverState.FillColor = SuperAdminThemeColors.PrimaryRoyal;
            button.HoverState.ForeColor = SuperAdminThemeColors.White;
            button.HoverState.BorderColor = SuperAdminThemeColors.PrimaryRoyal;
            button.PressedColor = SuperAdminThemeColors.DarkRoyal;
        }

        private static void ClearSuperAdminButtonColors(Guna.UI2.WinForms.Guna2Button button)
        {
            button.UseTransparentBackground = false;
            button.DisabledState.BorderColor = SuperAdminThemeColors.CardBorder;
            button.DisabledState.CustomBorderColor = SuperAdminThemeColors.CardBorder;
            button.DisabledState.FillColor = SuperAdminThemeColors.CardBorder;
            button.DisabledState.ForeColor = SuperAdminThemeColors.TextMuted;
        }
    }
}
