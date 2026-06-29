using System.Drawing;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: super-admin palette — cool blue-teal + gold (admin uses warmer green-teal).
    /// </summary>
    public static class SuperAdminThemeColors
    {
        // Sidebar — navy blue (admin sidebar is green-dark teal 8,52,62)
        public static readonly Color DarkRoyal = Color.FromArgb(18, 45, 78);

        // Header / active nav — ocean blue (admin header is 0,96,100 green-teal)
        public static readonly Color PrimaryRoyal = Color.FromArgb(25, 118, 155);

        // Crown / highlights — warm gold accent unique to super-admin
        public static readonly Color GoldAccent = Color.FromArgb(201, 162, 55);

        // Main background — cool ice blue (admin uses mint 224,242,241)
        public static readonly Color LightRoyal = Color.FromArgb(237, 244, 252);

        public static readonly Color White = Color.White;

        public static readonly Color CardBorder = Color.FromArgb(186, 210, 228);

        public static readonly Color GoldBorder = Color.FromArgb(201, 162, 55);

        public static readonly Color TextDark = Color.FromArgb(22, 45, 68);

        public static readonly Color TextMuted = Color.FromArgb(88, 110, 130);

        public static readonly Color Divider = Color.FromArgb(140, 175, 205);

        public static readonly Color LogoInner = Color.FromArgb(41, 128, 185);

        // Chart bars — soft blue (admin chart uses green/teal)
        public static readonly Color ChartBlue = Color.FromArgb(52, 152, 219);
    }
}
