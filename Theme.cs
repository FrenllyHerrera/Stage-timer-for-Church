using System.Drawing;

namespace Cronom_IAR
{
    public static class Theme
    {
        // Colores — tema oscuro elegante con acento dorado
        public static readonly Color BgMain = Color.FromArgb(15, 20, 30);
        public static readonly Color BgPanel = Color.FromArgb(24, 30, 45);
        public static readonly Color BgCard = Color.FromArgb(38, 46, 64);
        public static readonly Color Accent = Color.FromArgb(212, 175, 55);  // Dorado
        public static readonly Color TextLight = Color.FromArgb(240, 244, 250);
        public static readonly Color TextMuted = Color.FromArgb(140, 155, 175);
        public static readonly Color Success = Color.FromArgb(76, 175, 80);
        public static readonly Color Warning = Color.FromArgb(255, 183, 77);
        public static readonly Color Danger = Color.FromArgb(244, 67, 54);

        // Fuentes
        public static readonly Font FontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
        public static readonly Font FontBody = new Font("Segoe UI", 10, FontStyle.Regular);
        public static readonly Font FontButton = new Font("Segoe UI", 10, FontStyle.Bold);
        public static readonly Font FontPreview = new Font("Segoe UI", 60, FontStyle.Bold);
    }
}