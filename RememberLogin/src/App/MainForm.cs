using System;
using System.Drawing;
using System.Windows.Forms;

namespace RememberLogin
{
    // The user ID and password are optional: whatever is left empty is simply not remembered.
    class MainForm : LocalizedForm
    {
        // Result when the language or the folder changes: the form must be created again to use them.
        public const DialogResult SettingsChanged = DialogResult.Retry;
        // Result when the original login has been restored from the settings.
        public const DialogResult LoginRestored = DialogResult.Abort;

        public string TechToolFolder = "";
        public Func<bool> CanRestore = () => false;
        public Func<bool> Restore = () => false;

        // Tells whether there is something to save. The Save button is disabled otherwise.
        public Func<UserSettings, bool> HasChanges = settings => true;

        // Tells whether Tech Tool has to be closed before saving.
        public Func<bool> MustCloseTechTool = () => false;

        readonly TextBox userIdBox, passwordBox;
        readonly RadioButton centralButton, offlineButton;
        readonly CheckBox synchronizeBox;
        readonly Button saveButton;

        public MainForm(UserSettings settings)
        {
            Text = Texts.Title;
            ClientSize = new Size(Dpi.Px(400), Dpi.Px(264 + Header.DefaultHeight));
            StartPosition = FormStartPosition.CenterScreen;
            int right = ClientSize.Width - Gap;

            var bold = new Font(Font, FontStyle.Bold);
            var userIdLabel = new Label { Text = Texts.Get("UserId"), Font = bold, AutoSize = true, Left = Gap, Top = Dpi.Px(18) };
            var passwordLabel = new Label { Text = Texts.Get("Password"), Font = bold, AutoSize = true, Left = Gap, Top = Dpi.Px(51) };
            int left = Gap + Dpi.Px(8) + Math.Max(
                TextRenderer.MeasureText(userIdLabel.Text, bold).Width, TextRenderer.MeasureText(passwordLabel.Text, bold).Width);

            // User IDs and passwords are always written from left to right.
            userIdBox = new TextBox { Name = "userIdBox", Text = settings.UserId, Font = Font, RightToLeft = RightToLeft.No };
            passwordBox = new TextBox { Name = "passwordBox", Text = settings.Password, Font = Font, RightToLeft = RightToLeft.No, UseSystemPasswordChar = true };
            var showPasswordToggle = new EyeToggle(passwordBox) { Name = "showPasswordToggle", AccessibleName = Texts.Get("ShowPassword") };

            var userIdField = new TextField(userIdBox) { Left = left, Top = Dpi.Px(14), Width = right - left };
            var passwordField = new TextField(passwordBox, showPasswordToggle) { Left = left, Top = Dpi.Px(47), Width = right - left };

            var group = new GroupBox { Text = Texts.Get("ConnectivityOptions"), Font = bold, Left = Gap, Top = Dpi.Px(84), Width = right - Gap, Height = Dpi.Px(112) };
            centralButton = new BlueRadioButton { Name = "centralButton", Font = Font, Text = Texts.Get("CentralSystems"), Left = Dpi.Px(12), Top = Dpi.Px(22), Width = group.Width - Dpi.Px(24) };
            synchronizeBox = new BlueCheckBox { Name = "synchronizeBox", Font = Font, Text = Texts.Get("SynchronizeProfile"), Left = Dpi.Px(32), Top = Dpi.Px(50), Width = group.Width - Dpi.Px(44) };
            offlineButton = new BlueRadioButton { Name = "offlineButton", Font = Font, Text = Texts.Get("WorkOffline"), Left = Dpi.Px(12), Top = Dpi.Px(77), Width = group.Width - Dpi.Px(24) };
            // Windows Forms mirrors the form in right-to-left languages, but not what is inside a group.
            if (Texts.IsRightToLeft) synchronizeBox.Left = Dpi.Px(12);
            group.Controls.AddRange(new Control[] { centralButton, synchronizeBox, offlineButton });

            var settingsButton = new SettingsButton(Texts.Get("Settings"), Font) { Name = "settingsButton" };
            saveButton = new BlueButton(Texts.Get("Save"), Font, true) { Name = "saveButton" };
            var cancelButton = new BlueButton(Texts.Get("Cancel"), Font, false) { Name = "cancelButton" };
            cancelButton.DialogResult = DialogResult.Cancel;
            PlaceButtons(Dpi.Px(218), settingsButton, saveButton, cancelButton);
            Controls.AddRange(new Control[] { userIdLabel, userIdField, passwordLabel, passwordField, group, saveButton, cancelButton, settingsButton });
            foreach (Control control in Controls) control.Top += Dpi.Px(Header.DefaultHeight);
            Controls.Add(new Header(LoadIcon("app.ico", new Size(96, 96))) { Name = "header", Width = ClientSize.Width });
            AcceptButton = saveButton;
            CancelButton = cancelButton;

            synchronizeBox.Enabled = false;
            passwordBox.Enabled = showPasswordToggle.Enabled = false;
            centralButton.CheckedChanged += delegate
            {
                // Working offline needs no password: it is kept but cannot be edited or shown.
                bool central = centralButton.Checked;
                synchronizeBox.Enabled = passwordBox.Enabled = showPasswordToggle.Enabled = central;
                if (!central) showPasswordToggle.Checked = false;
            };
            // Only for the mouse: the keyboard must be able to move through the options.
            centralButton.MouseClick += delegate { FocusAtEnd(passwordBox); };
            synchronizeBox.MouseClick += delegate { FocusAtEnd(passwordBox); };
            saveButton.Click += delegate { Accept(); };
            settingsButton.Click += delegate { OpenSettings(); };

            synchronizeBox.Checked = settings.SynchronizeProfile;
            centralButton.Checked = settings.Connectivity == Connectivity.CentralSystems;
            offlineButton.Checked = settings.Connectivity == Connectivity.Offline;

            EventHandler update = delegate { UpdateSaveButton(); };
            userIdBox.TextChanged += update;
            passwordBox.TextChanged += update;
            synchronizeBox.CheckedChanged += update;
            centralButton.CheckedChanged += update;
            offlineButton.CheckedChanged += update;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateSaveButton();
        }

        void UpdateSaveButton()
        {
            saveButton.Enabled = HasChanges(Settings);
        }

        public UserSettings Settings
        {
            get
            {
                return new UserSettings
                {
                    UserId = userIdBox.Text.Trim(),
                    Password = passwordBox.Text,
                    Connectivity = offlineButton.Checked ? Connectivity.Offline : Connectivity.CentralSystems,
                    SynchronizeProfile = synchronizeBox.Checked
                };
            }
        }

        // Starts with the caret at the end of the user ID instead of selecting the whole text.
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            FocusAtEnd(userIdBox);
        }

        static void FocusAtEnd(TextBox box)
        {
            box.Focus();
            box.Select(box.TextLength, 0);
        }

        void OpenSettings()
        {
            using (var form = new SettingsForm(ProgramSetting.Language.Load(), TechToolFolder, CanRestore(), Restore))
            {
                DialogResult answer = form.ShowDialog(this);
                if (answer == SettingsForm.LoginRestored) DialogResult = LoginRestored;
                if (answer != DialogResult.OK) return;

                string previousLanguage = Texts.Code, previousFolder = TechToolFolder;
                ProgramSetting.Language.Save(form.LanguageCode);
                Texts.Use(form.LanguageCode);
                if (form.Folder != previousFolder)
                {
                    ProgramSetting.TechToolFolder.Save(form.Folder);
                    TechToolFolder = form.Folder;
                }
                if (Texts.Code != previousLanguage || TechToolFolder != previousFolder) DialogResult = SettingsChanged;
            }
        }

        void Accept()
        {
            if (passwordBox.Enabled && passwordBox.Text != "" && userIdBox.Text.Trim() == "")
            {
                ShowMessage(Texts.Get("UserIdRequired"), MessageKind.Warning);
                userIdBox.Focus();
                return;
            }
            // The form stays open, so nothing has to be typed again after closing Tech Tool.
            if (MustCloseTechTool())
            {
                ShowMessage(Texts.Get("TechToolRunning"), MessageKind.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
