using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace RememberLogin
{
    // Box with rounded corners, shared by the buttons and the text fields.
    static class RoundedBox
    {
        public static int Radius { get { return Dpi.Px(4); } }

        public static void Draw(Graphics g, Rectangle area, int radius, Color fill, Color border)
        {
            // The border is drawn inside the area.
            int thickness = Math.Max(1, (int)Dpi.Factor);
            var middle = new RectangleF(area.Left + (thickness - 1) / 2F, area.Top + (thickness - 1) / 2F, area.Width - thickness, area.Height - thickness);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = CreatePath(middle, radius))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border, thickness))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }

        public static GraphicsPath CreatePath(RectangleF area, float radius)
        {
            float d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(area.Left, area.Top, d, d, 180, 90);
            path.AddArc(area.Right - d, area.Top, d, d, 270, 90);
            path.AddArc(area.Right - d, area.Bottom - d, d, d, 0, 90);
            path.AddArc(area.Left, area.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
