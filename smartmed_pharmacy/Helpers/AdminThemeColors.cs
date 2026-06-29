using System.Drawing;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: admin-side palette (teal) to distinguish from customer green theme.
    /// </summary>
    public static class AdminThemeColors
    {
        public static readonly Color DarkTeal = Color.FromArgb(8, 52, 62);
        public static readonly Color PrimaryTeal = Color.FromArgb(0, 96, 100);
        public static readonly Color AccentTeal = Color.FromArgb(38, 166, 154);
        public static readonly Color LightMint = Color.FromArgb(224, 242, 241);
        public static readonly Color White = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(178, 223, 219);
        public static readonly Color TextDark = Color.FromArgb(15, 55, 58);
        public static readonly Color TextMuted = Color.FromArgb(77, 112, 115);
        public static readonly Color Divider = Color.FromArgb(128, 203, 196);
        public static readonly Color LogoInner = Color.FromArgb(0, 121, 107);
    }
}
