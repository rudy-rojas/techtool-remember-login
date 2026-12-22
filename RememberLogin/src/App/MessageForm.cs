using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Windows.Forms;

namespace RememberLogin
{
    enum MessageKind { Information, Success, Warning, Question }

    // Message with the look of the other windows. With an action it asks for confirmation.
    class MessageForm : LocalizedForm
    {
        readonly MessageKind kind;
        readonly Button defaultButton;

        public MessageForm(string text, MessageKind kind, string action)
        {
            this.kind = kind;
            Text = Texts.Title;
            AccessibleDescription = text;

            var symbol = new MessageSymbol(kind) { Left = Dpi.Px(18), Top = Dpi.Px(20) };
            var message = new MessageText(text, Font, Dpi.Px(340)) { Name = "message", Left = symbol.Right + Dpi.Px(14) };
            // A short text is centered with the symbol.
            message.Top = symbol.Top + Math.Max(0, (symbol.Height - message.Height) / 2);

            var okButton = new BlueButton(action ?? Texts.Get("Ok"), Font, true) { Name = "okButton", DialogResult = DialogResult.OK };
            var cancelButton = new BlueButton(Texts.Get("Cancel"), Font, false) { Name = "cancelButton", DialogResult = DialogResult.Cancel };
            int buttonTop = Math.Max(symbol.Bottom, message.Bottom) + Dpi.Px(22);
            ClientSize = new Size(Math.Max(Dpi.Px(300), message.Right + Dpi.Px(18)), buttonTop + okButton.Height + Gap);
            int right = ClientSize.Width - Gap;
            Controls.AddRange(new Control[] { symbol, message, okButton });
            if (action != null)
            {
                cancelButton.Location = new Point(right - cancelButton.Width, buttonTop);
                right = cancelButton.Left - Dpi.Px(8);
                Controls.Add(cancelButton);
            }
            else cancelButton.Dispose();
            okButton.Location = new Point(right - okButton.Width, buttonTop);
            AcceptButton = defaultButton = action == null ? okButton : cancelButton;
            CancelButton = defaultButton;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ActiveControl = defaultButton;
        }

        // The same sounds as the messages of Windows.
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (kind == MessageKind.Warning) SystemSounds.Exclamation.Play();
            else if (kind == MessageKind.Question) SystemSounds.Question.Play();
            else SystemSounds.Asterisk.Play();
        }

        // Text of several lines. It also breaks the paths that do not fit in one.
        class MessageText : Label
        {
            const TextFormatFlags Flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

            public MessageText(string text, Font font, int maximumWidth)
            {
                Text = text;
                Font = font;
                Size = TextRenderer.MeasureText(text, font, new Size(maximumWidth, int.MaxValue), Flags) + new Size(2, 0);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                TextFormatFlags flags = Flags;
                if (RightToLeft == RightToLeft.Yes) flags |= TextFormatFlags.RightToLeft | TextFormatFlags.Right;
                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, flags);
            }
        }

        // Colored circle with a sign.
        class MessageSymbol : Control
        {
            const int GridSize = 32;
            readonly MessageKind kind;

            public MessageSymbol(MessageKind kind)
            {
                this.kind = kind;
                Size = new Size(Dpi.Px(GridSize), Dpi.Px(GridSize));
                TabStop = false;
                SetStyle(ControlStyles.Selectable, false);
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.ScaleTransform(Dpi.Factor, Dpi.Factor);
                using (var brush = new SolidBrush(CircleColor)) g.FillEllipse(brush, 0.5F, 0.5F, GridSize - 2, GridSize - 2);
                using (var pen = new Pen(Color.White, 2.8F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                {
                    switch (kind)
                    {
                        case MessageKind.Success:
                            g.DrawLines(pen, new[] { new PointF(9.5F, 16), new PointF(13.8F, 20.3F), new PointF(21.7F, 11.3F) });
                            break;
                        case MessageKind.Warning:
                            g.DrawLine(pen, 15.5F, 8.5F, 15.5F, 16.5F);
                            DrawDot(g, 22);
                            break;
                        case MessageKind.Question:
                            g.DrawArc(pen, 11.2F, 7.8F, 8.6F, 8.6F, 180, 225);
                            g.DrawLines(pen, new[] { new PointF(18.6F, 15.1F), new PointF(15.9F, 17.1F), new PointF(15.5F, 18.2F) });
                            DrawDot(g, 23);
                            break;
                        default:
                            DrawDot(g, 9.5F);
                            g.DrawLine(pen, 15.5F, 14.5F, 15.5F, 22.5F);
                            break;
                    }
                }
            }

            static void DrawDot(Graphics g, float y)
            {
                g.FillEllipse(Brushes.White, 13.7F, y - 1.8F, 3.6F, 3.6F);
            }

            Color CircleColor
            {
                get
                {
                    if (kind == MessageKind.Success) return Color.FromArgb(0x1E, 0x8E, 0x3E);
                    return kind == MessageKind.Warning ? Color.FromArgb(0xE3, 0x74, 0x00) : Color.FromArgb(0x1A, 0x73, 0xE8);
                }
            }
        }
    }
}
