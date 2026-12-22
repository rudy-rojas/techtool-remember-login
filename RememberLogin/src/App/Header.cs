using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace RememberLogin
{
    // Icon and name of the program over a line, on a very light blue background.
    // The name is embedded as an outline drawn with the Google Sans font (SIL Open Font License),
    // so the font does not have to be installed.
    class Header : Control
    {
        public const int DefaultHeight = 68;

        // Measures for the default height.
        const float SideMargin = 12, IconTop = 14, IconSize = 40, IconGap = 12, TitleSize = 20, TitleSlide = 12, LineHeight = 1;
        const float CapHeight = 0.716F;
        // The blue of the icon: dark for the name and very light for the background.
        static readonly Color TitleColor = Color.FromArgb(0x0A, 0x6C, 0x84);
        static readonly Color BackgroundColor = Color.FromArgb(0xEE, 0xF7, 0xFA);
        static readonly Color LineColor = Color.FromArgb(0x18, 0x91, 0xB0);

        // Opening animation, in milliseconds. It is played only once, not each time the window is created again.
        // It waits a little at the beginning because Windows also animates the window when it opens.
        const int Duration = 2000;
        static bool played;
        readonly Stopwatch clock = new Stopwatch();
        float elapsed = Duration;

        readonly Bitmap icon;
        Bitmap scaledIcon;
        readonly GraphicsPath title = LoadTitle();

        public Header(Icon icon)
        {
            using (icon) this.icon = icon.ToBitmap();
            Height = Dpi.Px(DefaultHeight);
            BackColor = BackgroundColor;
            AccessibleName = "Remember Login";
            AccessibleRole = AccessibleRole.StaticText;
            TabStop = false;
            SetStyle(ControlStyles.Selectable, false);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            if (!played && AnimationsEnabled) elapsed = 0;
            played = true;
        }

        // Asks for a new frame each time the screen is refreshed. It waits in another thread, so the window keeps responding.
        void PlayAnimation()
        {
            clock.Start();
            var thread = new Thread(() =>
            {
                try
                {
                    while (elapsed < Duration)
                    {
                        if (DwmFlush() != 0) Thread.Sleep(15);
                        EndInvoke(BeginInvoke(new Action(ShowFrame)));
                    }
                }
                catch (InvalidOperationException) { }   // the window has been closed
            });
            thread.IsBackground = true;
            thread.Start();
        }

        void ShowFrame()
        {
            elapsed = Math.Min((float)clock.Elapsed.TotalMilliseconds, Duration);
            Invalidate();
            Update();
        }

        // Progress from 0 to 1 of a part of the animation, with a smooth start and end.
        float Progress(int start, int end)
        {
            float time = Math.Max(0, Math.Min(1, (elapsed - start) / (end - start)));
            return time * time * (3 - 2 * time);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // The time starts to count when the window is seen.
            if (elapsed < Duration && !clock.IsRunning) PlayAnimation();

            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float scale = Height / (float)DefaultHeight, width = Width / scale;
            bool mirrored = RightToLeft == RightToLeft.Yes;
            g.ScaleTransform(scale, scale);
            DrawLine(g, width, mirrored, Progress(800, Duration));
            DrawIcon(g, mirrored ? width - SideMargin - IconSize : SideMargin, scale, Progress(300, 1000));
            DrawTitle(g, width, mirrored, Progress(600, 1500));
            base.OnPaint(e);
        }

        // Grows from the side of the icon.
        static void DrawLine(Graphics g, float width, bool mirrored, float progress)
        {
            float length = width * progress;
            using (var brush = new SolidBrush(LineColor))
                g.FillRectangle(brush, mirrored ? width - length : 0, DefaultHeight - LineHeight, length, LineHeight);
        }

        // Only fades in. It is resized once and drawn on whole pixels, because any change of size or position makes it tremble.
        void DrawIcon(Graphics g, float left, float scale, float progress)
        {
            int size = (int)Math.Round(IconSize * scale);
            if (scaledIcon == null || scaledIcon.Width != size)
            {
                if (scaledIcon != null) scaledIcon.Dispose();
                scaledIcon = new Bitmap(size, size);
                using (Graphics canvas = Graphics.FromImage(scaledIcon))
                {
                    canvas.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    canvas.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    canvas.DrawImage(icon, 0, 0, size, size);
                }
            }
            GraphicsState state = g.Save();
            g.ResetTransform();
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            var area = new Rectangle((int)Math.Round(left * scale), (int)Math.Round(IconTop * scale), size, size);
            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(new ColorMatrix { Matrix33 = progress });
                g.DrawImage(scaledIcon, area, 0, 0, size, size, GraphicsUnit.Pixel, attributes);
            }
            g.Restore(state);
        }

        // Appears while it moves away from the icon.
        void DrawTitle(Graphics g, float width, bool mirrored, float progress)
        {
            float start = SideMargin + IconSize + IconGap - TitleSlide * (1 - progress);
            float left = mirrored ? width - start - title.GetBounds().Right * TitleSize : start;
            GraphicsState state = g.Save();
            g.TranslateTransform(left, IconTop + (IconSize + CapHeight * TitleSize) / 2);
            g.ScaleTransform(TitleSize, TitleSize);
            using (var brush = new SolidBrush(Color.FromArgb((int)(255 * progress), TitleColor))) g.FillPath(brush, title);
            g.Restore(state);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) 
            {
                icon.Dispose();
                title.Dispose();
                if (scaledIcon != null) scaledIcon.Dispose();
            }
            base.Dispose(disposing);
        }

        // Windows option "Show animations in Windows".
        static bool AnimationsEnabled
        {
            get
            {
                const int SPI_GETCLIENTAREAANIMATION = 0x1042;
                bool enabled;
                return !SystemParametersInfo(SPI_GETCLIENTAREAANIMATION, 0, out enabled, 0) || enabled;
            }
        }

        // Waits until the screen is refreshed.
        [DllImport("dwmapi.dll")]
        static extern int DwmFlush();

        [DllImport("user32.dll")]
        static extern bool SystemParametersInfo(int action, int parameter, out bool value, int update);

        // Commands: M (move), L (line), C (curve) and Z (close), in thousandths of the font size.
        static GraphicsPath LoadTitle()
        {
            string[] parts;
            using (var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("title.path")))
                parts = reader.ReadToEnd().Trim().Split(' ');

            var path = new GraphicsPath(FillMode.Winding);
            PointF current = PointF.Empty;
            for (int i = 0; i < parts.Length; )
            {
                string command = parts[i++];
                if (command == "Z") { path.CloseFigure(); continue; }
                var points = new PointF[command == "C" ? 3 : 1];
                for (int p = 0; p < points.Length; p++)
                    points[p] = new PointF(Number(parts[i++]), Number(parts[i++]));
                if (command == "M") path.StartFigure();
                if (command == "L") path.AddLine(current, points[0]);
                if (command == "C") path.AddBezier(current, points[0], points[1], points[2]);
                current = points[points.Length - 1];
            }
            return path;
        }

        static float Number(string text)
        {
            return int.Parse(text, CultureInfo.InvariantCulture) / 1000F;
        }
    }
}
