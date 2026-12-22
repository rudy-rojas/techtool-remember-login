using System;
using System.Drawing;

namespace RememberLogin
{
    // Size of the screen elements: all the measures of the windows are written for 100 % and converted here.
    static class Dpi
    {
        public static readonly float Factor = GetFactor();

        public static int Px(float size)
        {
            return (int)Math.Round(size * Factor);
        }

        static float GetFactor()
        {
            using (Graphics screen = Graphics.FromHwnd(IntPtr.Zero)) return screen.DpiX / 96F;
        }
    }
}
