using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace RememberLogin
{
    // Lets only one copy of the program run at a time for each Windows session.
    class SingleInstance : IDisposable
    {
        const int SW_RESTORE = 9;
        readonly Mutex mutex;

        public SingleInstance()
        {
            bool isFirst;
            mutex = new Mutex(false, @"Local\RememberLogin.SingleInstance", out isFirst);
            IsFirst = isFirst;
        }

        public bool IsFirst { get; private set; }

        // Brings the window that is already open to the front, or the message it is showing.
        public static void ShowExisting()
        {
            // The main window and the messages have the same title in all the languages.
            IntPtr window = FindWindow(null, Texts.Title);
            if (window == IntPtr.Zero) return;
            if (IsIconic(window)) ShowWindow(window, SW_RESTORE);
            SetForegroundWindow(GetLastActivePopup(window));
        }

        public void Dispose() { mutex.Dispose(); }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string className, string title);

        [DllImport("user32.dll")]
        static extern IntPtr GetLastActivePopup(IntPtr window);

        [DllImport("user32.dll")]
        static extern bool IsIconic(IntPtr window);

        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr window, int command);

        [DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr window);
    }
}
