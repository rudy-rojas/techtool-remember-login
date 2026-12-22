// Shows the ORIGINAL Tech Tool login window with the saved preferences already applied.
// It never submits the login. Everything else is delegated to the original window.
using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using RememberLogin;
using VolvoIt.Baf.Utility.Interfaces.Login;

[assembly: AssemblyTitle("Tech Tool - Remember Login (login window)")]

// Installed copies refer to this class by its full name in the Tech Tool .config: do not rename it.
namespace TechToolUser
{
    public class RememberedLoginWindow : ILoginWindow
    {
        const string OriginalAssembly = "VolvoIt.Waf.Login.Ui";
        const string OriginalType = "VolvoIt.Waf.Login.Ui.Views.LoginWindow";

        static readonly MethodInfo OnClick =
            typeof(ButtonBase).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly PropertyInfo AlwaysShowFocusVisual =
            typeof(KeyboardNavigation).GetProperty("AlwaysShowFocusVisual", BindingFlags.Static | BindingFlags.NonPublic);

        readonly ILoginWindow original;
        readonly Window window;
        UserSettings settings;
        bool userInteracted;

        public RememberedLoginWindow()
        {
            Type type = Assembly.Load(OriginalAssembly).GetType(OriginalType, true);
            original = (ILoginWindow)Activator.CreateInstance(type, true);
            window = original as Window;
        }

        public Window Owner { get { return original.Owner; } set { original.Owner = value; } }
        public bool Topmost { get { return original.Topmost; } set { original.Topmost = value; } }

        public void PrepareToLogin(ILoginManager loginManager, bool flag)
        {
            original.PrepareToLogin(loginManager, flag);
            if (window == null) return;
            window.PreviewMouseDown += delegate { userInteracted = true; };
            window.PreviewKeyDown += delegate { userInteracted = true; };
            window.Loaded += delegate { Schedule(ApplySettings); };
        }

        // Tech Tool already supplies the user ID here, so nothing is filled in.
        public void PrepareToConnectUser(ILoginManager loginManager, string userId)
        {
            original.PrepareToConnectUser(loginManager, userId);
        }

        public bool? ShowDialog() { return original.ShowDialog(); }

        // Connectivity goes first because it can enable or disable the other fields.
        void ApplySettings()
        {
            if (!UserSettings.Exists) return;   // this Windows account has not saved any preferences
            settings = UserSettings.Load();
            bool central = settings.Connectivity == Connectivity.CentralSystems;
            string option = central ? "centralLoginRadioButton" : "localLoginRadioButton";
            SetChecked(option, true);
            if (central)
            {
                Schedule(delegate { SetChecked("SynchronizeLocalUserStoreCheckBox", settings.SynchronizeProfile); });
            }
            Schedule(FillUserId);
            Schedule(delegate { FocusOption(option); });
        }

        void SetChecked(string name, bool value)
        {
            var button = window.FindName(name) as ToggleButton;
            if (button == null) return;
            WhenEnabled(button, delegate
            {
                // A real click is raised so that Tech Tool runs its own logic for the option.
                if (!userInteracted && button.IsVisible && button.IsChecked != value) OnClick.Invoke(button, null);
            });
        }

        void FocusOption(string name)
        {
            var option = window.FindName(name) as RadioButton;
            if (option == null) return;
            WhenEnabled(option, delegate
            {
                if (!userInteracted && option.IsChecked == true) FocusVisibly(option);
            });
        }

        // WPF hides the focus rectangle until the keyboard is used, so it is enabled just for this change.
        static void FocusVisibly(UIElement element)
        {
            if (AlwaysShowFocusVisual == null)
            {
                element.Focus();
                return;
            }
            object previous = AlwaysShowFocusVisual.GetValue(null, null);
            AlwaysShowFocusVisual.SetValue(null, true, null);
            try { element.Focus(); }
            finally { AlwaysShowFocusVisual.SetValue(null, previous, null); }
        }

        void FillUserId()
        {
            var userIdBox = window.FindName("userIdTextBox") as TextBox;
            if (userIdBox == null) return;
            WhenEnabled(userIdBox, delegate
            {
                if (userIdBox.Text == "") userIdBox.Text = settings.UserId;   // never overwrite an existing value
                // Working offline needs no password, so the field is left empty.
                if (settings.Connectivity != Connectivity.Offline) FillPassword(userIdBox);
            });
        }

        void FillPassword(TextBox userIdBox)
        {
            var passwordBox = window.FindName("passwordTextBox") as PasswordBox;
            if (passwordBox == null || settings.UserId == "") return;
            WhenEnabled(passwordBox, delegate
            {
                // The password is only used with the user ID it was saved for.
                if (!userIdBox.Text.Trim().Equals(settings.UserId, StringComparison.OrdinalIgnoreCase)) return;
                if (passwordBox.Password == "") passwordBox.Password = settings.Password;
            });
        }

        void WhenEnabled(UIElement element, Action action)
        {
            if (element.IsEnabled)
            {
                action();
                return;
            }
            DependencyPropertyChangedEventHandler handler = null;
            handler = delegate
            {
                element.IsEnabledChanged -= handler;
                Schedule(action);
            };
            element.IsEnabledChanged += handler;
        }

        // A failure here must never prevent the user from logging in.
        void Schedule(Action action)
        {
            window.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate
            {
                try { action(); }
                catch (Exception) { }
            }));
        }
    }
}
