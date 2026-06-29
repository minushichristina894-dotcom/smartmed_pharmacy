using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// Loads the SmartMed pharmacy logo image for forms that support it.
    /// </summary>
    public static class PharmacyLogoHelper
    {
        /// <summary>
        /// Loads pharmacy_logo.png from the Resources folder.
        /// </summary>
        public static Image LoadPharmacyLogo()
        {
            string logoPath = Path.Combine(Application.StartupPath, "Resources", "pharmacy_logo.png");

            if (File.Exists(logoPath))
            {
                return Image.FromFile(logoPath);
            }

            return null;
        }

        public static void ApplySideNavLogo(
            PictureBox pictureBox,
            Color backColor,
            Control brandLabel,
            Control subLabel,
            int hiddenBrandY = 20,
            int hiddenSubY = 44)
        {
            pictureBox.BackColor = backColor;
            Image logo = LoadPharmacyLogo();

            if (logo != null)
            {
                pictureBox.Image = logo;
                pictureBox.Visible = true;
            }
            else
            {
                pictureBox.Visible = false;

                if (brandLabel != null)
                {
                    brandLabel.Location = new Point(16, hiddenBrandY);
                }

                if (subLabel != null)
                {
                    subLabel.Location = new Point(16, hiddenSubY);
                }
            }
        }
    }
}
