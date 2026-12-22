using System.Drawing;
using System.Windows.Forms;

namespace RememberLogin
{
    // Radio button with a blue mark when it is selected and a gray one when it is not.
    class BlueRadioButton : RadioButton
    {
        public BlueRadioButton() { Height = Dpi.Px(24); }

        protected override void OnPaint(PaintEventArgs e)
        {
            // The high contrast mode of Windows keeps its own colors.
            if (SystemInformation.HighContrast) { base.OnPaint(e); return; }

            Color color = OptionPainter.Prepare(e.Graphics, this, Checked, Focused && ShowFocusCues);
            using (var pen = new Pen(color, 1.8F))
            using (var brush = new SolidBrush(color))
            {
                e.Graphics.DrawEllipse(pen, 1, 1, 12, 12);
                if (Checked) e.Graphics.FillEllipse(brush, 4, 4, 6, 6);
            }
        }
    }
}
