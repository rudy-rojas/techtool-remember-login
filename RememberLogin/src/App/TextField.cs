using System.Drawing;
using System.Windows.Forms;

namespace RememberLogin
{
    // Rounded frame around a text box. The border is blue while the user is typing in it.
    class TextField : Panel
    {
        static readonly int TextMargin = Dpi.Px(5);
        public static readonly Color NormalBorder = Color.FromArgb(0xBD, 0xC1, 0xC6);
        public static readonly Color FocusedBorder = Color.FromArgb(0x1A, 0x73, 0xE8);

        readonly TextBox box;
        readonly Control button;

        // The optional button is placed inside the frame, after the text.
        public TextField(TextBox box, Control button = null)
        {
            this.box = box;
            this.button = button;
            Height = Dpi.Px(26);
            DoubleBuffered = true;
            Cursor = Cursors.IBeam;
            box.BorderStyle = BorderStyle.None;
            box.AutoSize = false;   // its automatic height cuts the letters at some screen scales
            Controls.Add(box);
            if (button != null) Controls.Add(button);
            box.GotFocus += delegate { Invalidate(); };
            box.LostFocus += delegate { Invalidate(); };
            box.EnabledChanged += delegate { Invalidate(); };
            Click += delegate { box.Focus(); };
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (box == null) return;
            int right = Width - TextMargin;
            if (button != null)
            {
                button.SetBounds(Width - 2 - button.Width, 2, button.Width, Height - 4);
                right = button.Left - 2;
            }
            int textHeight = TextRenderer.MeasureText("Ag", box.Font).Height;
            box.SetBounds(TextMargin, (Height - textHeight) / 2, right - TextMargin, textHeight);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color border = SystemInformation.HighContrast ? SystemColors.WindowText : box.Focused ? FocusedBorder : NormalBorder;
            e.Graphics.Clear(Parent.BackColor);
            RoundedBox.Draw(e.Graphics, ClientRectangle, RoundedBox.Radius, box.Enabled ? SystemColors.Window : SystemColors.Control, border);
        }
    }
}
