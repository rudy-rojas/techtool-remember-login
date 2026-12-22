using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RememberLogin
{
    // Common look of the windows: icons, font and direction of the current language.
    class LocalizedForm : Form
    {
        protected static readonly int Gap = Dpi.Px(12);
        const int WM_SETICON = 0x80;
        static readonly IntPtr ICON_SMALL = IntPtr.Zero;

        readonly Icon titleBarIcon = LoadIcon("titlebar.ico", SystemInformation.SmallIconSize);

        protected LocalizedForm()
        {
            Font = Texts.CreateFont();
            BackColor = SystemColors.Window;
            ForeColor = SystemColors.WindowText;
            RightToLeft = Texts.IsRightToLeft ? RightToLeft.Yes : RightToLeft.No;
            RightToLeftLayout = Texts.IsRightToLeft;
            Icon = LoadIcon("app.ico", SystemInformation.IconSize);
            AutoScaleMode = AutoScaleMode.None;   // done by Dpi
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = MinimizeBox = false;
        }

        // The title bar shows only the disk; the taskbar keeps the full application icon.
        // Done on load because Windows Forms sets both icons while it creates the window.
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SendMessage(Handle, WM_SETICON, ICON_SMALL, titleBarIcon.Handle);
        }

        // Places the first button at the start of the row and the others at the end.
        protected void PlaceButtons(int top, Button first, params Button[] others)
        {
            first.Location = new Point(Gap, top);
            int right = ClientSize.Width - Gap;
            for (int i = others.Length - 1; i >= 0; i--)
            {
                others[i].Location = new Point(right - others[i].Width, top);
                right -= others[i].Width + Dpi.Px(8);
            }
        }

        public static void ShowMessage(string text, MessageKind kind)
        {
            using (var form = new MessageForm(text, kind, null)) ShowOverCurrentWindow(form);
        }

        // The button that accepts has the name of the action. Cancel is the default one.
        public static bool Confirm(string question, string action)
        {
            using (var form = new MessageForm(question, MessageKind.Question, action))
                return ShowOverCurrentWindow(form) == DialogResult.OK;
        }

        // Without other windows, the message is centered on the screen and appears in the taskbar.
        static DialogResult ShowOverCurrentWindow(Form form)
        {
            Form current = Application.OpenForms.Cast<Form>().LastOrDefault(f => f.Visible);
            form.StartPosition = current == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
            form.ShowInTaskbar = current == null;
            return form.ShowDialog(current);
        }

        protected static Icon LoadIcon(string name, Size size)
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
                return new Icon(stream, size);
        }

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
    }
}
