using System;
using System.Drawing;
using System.Windows.Forms;

namespace RememberLogin
{
    // What the radio buttons and the check boxes have in common: the colors, the text and the place of the mark.
    static class OptionPainter
    {
        public static readonly Color SelectedColor = Color.FromArgb(0x1A, 0x73, 0xE8);
        public static readonly Color NormalColor = Color.FromArgb(0x5F, 0x63, 0x68);
        const int MarkSize = 15;   // the marks are drawn on a grid of this size

        // Draws the text and leaves the graphics ready to draw the mark on its grid. Returns the color of the mark.
        public static Color Prepare(Graphics g, ButtonBase control, bool selected, bool showFocus)
        {
            g.Clear(control.BackColor);
            bool mirrored = control.RightToLeft == RightToLeft.Yes;
            int mark = Dpi.Px(MarkSize), space = mark + Dpi.Px(3);
            var textArea = new Rectangle(mirrored ? 0 : space, 0, control.Width - space, control.Height);
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            if (mirrored) flags |= TextFormatFlags.Right | TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(g, control.Text, control.Font, textArea, control.Enabled ? control.ForeColor : SystemColors.GrayText, flags);
            if (showFocus)
            {
                int width = Math.Min(textArea.Width, TextRenderer.MeasureText(control.Text, control.Font).Width);
                ControlPaint.DrawFocusRectangle(g, new Rectangle(mirrored ? textArea.Right - width : textArea.Left, 2, width, control.Height - 4));
            }

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TranslateTransform(mirrored ? control.Width - mark : 0, (control.Height - mark) / 2);
            g.ScaleTransform(Dpi.Factor, Dpi.Factor);
            return !control.Enabled ? SystemColors.GrayText : selected ? SelectedColor : NormalColor;
        }
    }
}
