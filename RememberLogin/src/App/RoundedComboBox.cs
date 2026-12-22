using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RememberLogin
{
    // Drop-down list with the look of the text fields.
    class RoundedComboBox : ComboBox
    {
        static readonly int TextMargin = Dpi.Px(5), ArrowSpace = Dpi.Px(26);
        static readonly Color ArrowColor = Color.FromArgb(0x5F, 0x63, 0x68);
        static readonly Color SelectedItemColor = Color.FromArgb(0xE8, 0xF0, 0xFE);

        public RoundedComboBox(Font font)
        {
            Font = font;
            DropDownStyle = ComboBoxStyle.DropDownList;
            IntegralHeight = false;   // otherwise Windows ignores MaxDropDownItems
            // The high contrast mode of Windows keeps its own look.
            if (SystemInformation.HighContrast) return;
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = Dpi.Px(26) - 6;   // the control is 6 pixels higher, like the text fields
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }

        // Closed list.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            bool mirrored = RightToLeft == RightToLeft.Yes;
            g.Clear(Parent.BackColor);
            RoundedBox.Draw(g, ClientRectangle, RoundedBox.Radius, SystemColors.Window, Focused ? TextField.FocusedBorder : TextField.NormalBorder);
            DrawText(g, Text, new Rectangle(mirrored ? ArrowSpace : TextMargin - 1, 0, Width - ArrowSpace - TextMargin + 1, Height));

            float k = Dpi.Factor;
            float x = mirrored ? ArrowSpace / 2F : Width - ArrowSpace / 2F, y = Height / 2F;
            using (var pen = new Pen(ArrowColor, 1.6F * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pen, new[] { new PointF(x - 4 * k, y - 2.5F * k), new PointF(x, y + 1.5F * k), new PointF(x + 4 * k, y - 2.5F * k) });
        }

        // Each language of the open list.
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (var brush = new SolidBrush(selected ? SelectedItemColor : SystemColors.Window))
                e.Graphics.FillRectangle(brush, e.Bounds);
            DrawText(e.Graphics, GetItemText(Items[e.Index]), Rectangle.Inflate(e.Bounds, 1 - TextMargin, 0));
        }

        void DrawText(Graphics g, string text, Rectangle area)
        {
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            if (RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.Right | TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(g, text, Font, area, SystemColors.WindowText, flags);
        }
    }
}
