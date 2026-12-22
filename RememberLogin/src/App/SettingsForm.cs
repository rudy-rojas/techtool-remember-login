using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RememberLogin
{
    // Settings of this program. The login preferences are in MainForm.
    class SettingsForm : LocalizedForm
    {
        // Result when the original login has been restored.
        public const DialogResult LoginRestored = DialogResult.Abort;

        readonly ComboBox languageBox;
        readonly TextBox folderBox;
        readonly Button restoreButton, okButton;
        readonly int currentLanguage;
        readonly string currentFolder;
        readonly bool canRestore;

        // The restore action returns false if it was cancelled or it failed.
        public SettingsForm(string languageCode, string folder, bool canRestore, Func<bool> restore)
        {
            currentFolder = folder;
            this.canRestore = canRestore;
            Text = Texts.Get("Settings");
            ClientSize = new Size(Dpi.Px(580), Dpi.Px(186));
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;

            Label languageLabel = CreateLabel("Language", 19), folderLabel = CreateLabel("TechToolFolder", 55), restoreLabel = CreateLabel("OriginalLogin", 91);
            int right = ClientSize.Width - Gap;
            int left = Gap + Dpi.Px(8) + new[] { languageLabel, folderLabel, restoreLabel }.Max(l => TextRenderer.MeasureText(l.Text, l.Font).Width);

            languageBox = new RoundedComboBox(Font) { Name = "languageBox", AccessibleName = languageLabel.Text, MaxDropDownItems = 17, Left = left, Top = Dpi.Px(15), Width = right - left };
            languageBox.Items.Add(Texts.Get("SystemLanguage", Texts.NameOf(Texts.SystemCode)));
            languageBox.Items.AddRange(Texts.Languages.Select(l => (object)l.Value).ToArray());
            languageBox.SelectedIndex = 1 + Texts.Languages.ToList().FindIndex(l => l.Key == languageCode);
            currentLanguage = languageBox.SelectedIndex;

            // The folder is chosen with the button. Paths are always written from left to right.
            var changeButton = new BlueButton(Texts.Get("Change"), Font, false) { Name = "changeButton", Height = Dpi.Px(26), Top = Dpi.Px(51) };
            changeButton.Left = right - changeButton.Width;
            changeButton.Click += delegate { ChooseFolder(); };
            folderBox = new TextBox { Name = "folderBox", AccessibleName = folderLabel.Text, Text = folder, Font = Font, ReadOnly = true, BackColor = SystemColors.Window, RightToLeft = RightToLeft.No };
            var folderField = new TextField(folderBox) { Left = left, Top = Dpi.Px(51), Width = changeButton.Left - Dpi.Px(8) - left };
            var folderTip = new ToolTip();
            folderTip.SetToolTip(folderBox, folder);
            folderBox.TextChanged += delegate { folderTip.SetToolTip(folderBox, folderBox.Text); UpdateButtons(); };
            Disposed += delegate { folderTip.Dispose(); };

            restoreButton = new BlueButton(Texts.Get("Restore"), Font, false) { Name = "restoreButton", Height = Dpi.Px(26), Left = left, Top = Dpi.Px(87) };
            restoreButton.Click += delegate { if (restore()) DialogResult = LoginRestored; };

            var aboutButton = new BlueButton(Texts.Get("About"), Font, false) { Name = "aboutButton" };
            aboutButton.Click += delegate { using (var form = new AboutForm()) form.ShowDialog(this); };
            okButton = new BlueButton(Texts.Get("Ok"), Font, true) { Name = "okButton" };
            var cancelButton = new BlueButton(Texts.Get("Cancel"), Font, false) { Name = "cancelButton" };
            okButton.DialogResult = DialogResult.OK;
            cancelButton.DialogResult = DialogResult.Cancel;
            PlaceButtons(Dpi.Px(140), aboutButton, okButton, cancelButton);
            Controls.AddRange(new Control[] { languageLabel, languageBox, folderLabel, folderField, changeButton, restoreLabel, restoreButton, aboutButton, okButton, cancelButton });
            languageBox.SelectedIndexChanged += delegate { UpdateButtons(); };
            UpdateButtons();
            AcceptButton = okButton;
            CancelButton = cancelButton;
        }

        // Empty when the language of Windows is selected.
        public string LanguageCode
        {
            get { return languageBox.SelectedIndex <= 0 ? "" : Texts.Languages[languageBox.SelectedIndex - 1].Key; }
        }

        public string Folder { get { return folderBox.Text; } }

        Label CreateLabel(string key, int top)
        {
            return new Label { Text = Texts.Get(key), Font = new Font(Font, FontStyle.Bold), AutoSize = true, Left = Gap, Top = Dpi.Px(top) };
        }

        void ChooseFolder()
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = Texts.Get("SelectFolder", LoginInstaller.ProcessName + ".exe");
                dialog.ShowNewFolderButton = false;
                dialog.SelectedPath = Folder;
                if (dialog.ShowDialog(this) == DialogResult.OK) SetFolder(dialog.SelectedPath);
            }
        }

        // Only a folder that contains Tech Tool is accepted.
        void SetFolder(string folder)
        {
            if (LoginInstaller.IsTechToolFolder(folder)) folderBox.Text = folder.TrimEnd('\\');
            else ShowMessage(Texts.Get("FileNotFound", Path.Combine(folder, LoginInstaller.ConfigFileName)), MessageKind.Warning);
        }

        // There is something to accept only if a setting is different.
        // The folder in use is the one restored, so that is not available while another one is waiting to be accepted.
        void UpdateButtons()
        {
            bool sameFolder = Folder == currentFolder;
            okButton.Enabled = !sameFolder || languageBox.SelectedIndex != currentLanguage;
            restoreButton.Enabled = canRestore && sameFolder;
        }
    }
}
