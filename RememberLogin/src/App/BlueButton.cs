using System;
using System.Drawing;
using System.Windows.Forms;

namespace RememberLogin
{
    // Button with slightly rounded corners: solid blue for the main action, white with blue text for the others.
    class BlueButton : Button
    {
        static readonly Color Blue = Color.FromArgb(0x1A, 0x73, 0xE8);
        static readonly Color BlueHovered = Color.FromArgb(0x18, 0x5A, 0xBC);
        static readonly Color BluePressed = Color.FromArgb(0x17, 0x4E, 0xA6);
        static readonly Color LightHovered = Color.FromArgb(0xF1, 0xF6, 0xFE);
        static readonly Color LightPressed = Color.FromArgb(0xD2, 0xE3, 0xFC);
        static readonly Color LightBorder = Color.FromArgb(0xDA, 0xDC, 0xE0);

        static readonly Color DisabledFill = Color.FromArgb(0xF1, 0xF3, 0xF4);
        static readonly Color DisabledText = Color.FromArgb(0x9A, 0xA0, 0xA6);

        readonly bool primary;
        bool hovered, pressed;

        // The button grows with its text.
        public BlueButton(string text, Font font, bool primary)
        {
            this.primary = primary;
            Text = text;
            Font = CreateSemibold(font);
            Cursor = Cursors.Hand;
            Size = new Size(Math.Max(Dpi.Px(84), TextRenderer.MeasureText(text, Font).Width + Dpi.Px(24)), Dpi.Px(32));
        }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = e.Button == MouseButtons.Left; base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            // The high contrast mode of Windows keeps its own colors.
            if (SystemInformation.HighContrast) { base.OnPaint(e); return; }

            Color fill = !Enabled ? DisabledFill : pressed ? PressedColor : hovered ? HoveredColor : primary ? Blue : Color.White;
            Color text = Enabled ? TextColor : DisabledText;
            Graphics g = e.Graphics;
            g.Clear(Parent.BackColor);
            RoundedBox.Draw(g, ClientRectangle, RoundedBox.Radius, fill, primary || !Enabled ? fill : LightBorder);
            if (Focused && ShowFocusCues) RoundedBox.Draw(g, Rectangle.Inflate(ClientRectangle, -Dpi.Px(3), -Dpi.Px(3)), RoundedBox.Radius - 1, fill, text);

            DrawContent(g, text);
        }

        protected virtual Color HoveredColor { get { return primary ? BlueHovered : LightHovered; } }
        protected virtual Color PressedColor { get { return primary ? BluePressed : LightPressed; } }
        protected virtual Color TextColor { get { return primary ? Color.White : Blue; } }

        protected virtual void DrawContent(Graphics g, Color color)
        {
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            if (RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, color, flags);
        }

        // Fonts without a semibold variant use the normal one.
        public static Font CreateSemibold(Font font)
        {
            string family = font.FontFamily.Name + " Semibold";
            var semibold = new Font(family, font.Size, font.Unit);
            if (semibold.FontFamily.Name == family) return semibold;
            semibold.Dispose();
            return font;
        }
    }
}
