using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RememberLogin
{
    // Eye-shaped toggle button of a password field. The eye is crossed out while the password is visible.
    class EyeToggle : CheckBox
    {
        const int WM_LBUTTONDOWN = 0x201, WM_LBUTTONDBLCLK = 0x203;

        public EyeToggle(TextBox passwordBox)
        {
            AutoSize = false;
            Cursor = Cursors.Hand;
            Width = Dpi.Px(28);
            CheckedChanged += delegate
            {
                // The box is created again by this change: the caret must stay where it was.
                int start = passwordBox.SelectionStart, length = passwordBox.SelectionLength;
                passwordBox.UseSystemPasswordChar = !Checked;
                passwordBox.Select(start, length);
            };
        }

        // A click does not take the focus from the text box. The keyboard can still reach the button.
        protected override void WndProc(ref Message m)
        {
            bool click = m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONDBLCLK;
            if (click) SetStyle(ControlStyles.Selectable, false);
            base.WndProc(ref m);
            if (click) SetStyle(ControlStyles.Selectable, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Enabled ? SystemColors.Window : SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Designed on a 16x16 grid and scaled to the control, so it stays sharp at any DPI.
            float scale = (Height - 2) / 16F;
            g.TranslateTransform(Width / 2F, Height / 2F);
            g.ScaleTransform(scale, scale);
            Color color = Enabled && !SystemInformation.HighContrast ? Color.FromArgb(0x5F, 0x63, 0x68) : Enabled ? SystemColors.WindowText : SystemColors.GrayText;
            using (var pen = new Pen(color, 1.4F))
            using (var brush = new SolidBrush(color))
            {
                g.DrawBezier(pen, -7.5F, 0, -4, -6, 4, -6, 7.5F, 0);
                g.DrawBezier(pen, -7.5F, 0, -4, 6, 4, 6, 7.5F, 0);
                g.FillEllipse(brush, -2.3F, -2.3F, 4.6F, 4.6F);
                if (Checked) g.DrawLine(pen, -6, 6, 6, -6);
            }
            g.ResetTransform();

            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -1, -1));
        }
    }
}
