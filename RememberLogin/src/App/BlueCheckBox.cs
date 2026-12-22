using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RememberLogin
{
    // Check box with rounded corners: solid blue when it is checked and with a gray border when it is not.
    class BlueCheckBox : CheckBox
    {
        public BlueCheckBox() { Height = Dpi.Px(24); }

        protected override void OnPaint(PaintEventArgs e)
        {
            // The high contrast mode of Windows keeps its own colors.
            if (SystemInformation.HighContrast) { base.OnPaint(e); return; }

            Color color = OptionPainter.Prepare(e.Graphics, this, Checked, Focused && ShowFocusCues);
            using (GraphicsPath box = RoundedBox.CreatePath(new RectangleF(1, 1, 12, 12), 2))
            using (var border = new Pen(color, 1.8F))
            using (var fill = new SolidBrush(color))
            using (var check = new Pen(Color.White, 1.8F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                if (Checked) e.Graphics.FillPath(fill, box);
                e.Graphics.DrawPath(border, box);
                if (Checked) e.Graphics.DrawLines(check, new[] { new PointF(3.8F, 7.2F), new PointF(6, 9.4F), new PointF(10.3F, 4.8F) });
            }
        }
    }
}
