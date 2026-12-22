using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RememberLogin
{
    // Gray button with a gear before its text.
    class SettingsButton : BlueButton
    {
        static readonly int GearSize = Dpi.Px(16), GearGap = Dpi.Px(6);

        public SettingsButton(string text, Font font) : base(text, font, false)
        {
            Width = MeasureText() + GearSize + GearGap + Dpi.Px(28);
        }

        protected override Color HoveredColor { get { return Color.FromArgb(0xF8, 0xF9, 0xFA); } }
        protected override Color PressedColor { get { return Color.FromArgb(0xF1, 0xF1, 0xF1); } }
        protected override Color TextColor { get { return Color.FromArgb(0x5F, 0x63, 0x68); } }

        protected override void DrawContent(Graphics g, Color color)
        {
            bool mirrored = RightToLeft == RightToLeft.Yes;
            int textWidth = MeasureText(), left = (Width - GearSize - GearGap - textWidth) / 2;
            int gearLeft = mirrored ? left + textWidth + GearGap : left;
            int textLeft = mirrored ? left : left + GearSize + GearGap;
            DrawGear(g, gearLeft + GearSize / 2F - 0.5F, (Height - 1) / 2F, color);

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
            if (mirrored) flags |= TextFormatFlags.RightToLeft | TextFormatFlags.Right;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(textLeft, 0, textWidth, Height), color, flags);
        }

        int MeasureText()
        {
            return TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
        }

        static void DrawGear(Graphics g, float x, float y, Color color)
        {
            const int Teeth = 8;
            const float Outer = 7.8F, Inner = 5.7F, Hole = 2.6F;
            // Each tooth: two points on the outer circle and two on the inner one, in fractions of its angle.
            float[] angles = { -0.17F, 0.17F, 0.29F, 0.71F };
            var points = new PointF[Teeth * 4];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = (i / 4 + angles[i % 4]) * 2 * Math.PI / Teeth;
                float radius = (i % 4 < 2 ? Outer : Inner) * Dpi.Factor;
                points[i] = new PointF(x + radius * (float)Math.Cos(angle), y + radius * (float)Math.Sin(angle));
            }
            float hole = Hole * Dpi.Factor;
            using (var path = new GraphicsPath())   // the hole is left empty by the default fill mode
            using (var brush = new SolidBrush(color))
            {
                path.AddPolygon(points);
                path.AddEllipse(x - hole, y - hole, hole * 2, hole * 2);
                g.FillPath(brush, path);
            }
        }
    }
}
