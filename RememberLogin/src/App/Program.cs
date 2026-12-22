// Lets the user choose what the Tech Tool login remembers, and installs or removes the feature.
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Tech Tool - Remember Login")]

namespace RememberLogin
{
    static class Program
    {
        const int Success = 0, Cancelled = 1, Failed = 2;
        const int ErrorElevationDeclined = 1223;
        static bool silent;

        // Options: /restore  /silent  /folder <path>  /language <code>
        // Internal, used for the elevated copy of this program: /install  /uninstall
        [STAThread]
        static int Main(string[] args)
        {
            // The elevated copy runs while the first one waits for it.
            if (args.Contains("/install") || args.Contains("/uninstall")) return Start(args);
            using (var instance = new SingleInstance())
            {
                if (instance.IsFirst) return Start(args);
                SingleInstance.ShowExisting();
                return Cancelled;
            }
        }

        static int Start(string[] args)
        {
            Application.EnableVisualStyles();
            silent = args.Contains("/silent");
            Texts.Use(GetOption(args, "/language") ?? ProgramSetting.Language.Load());
            try
            {
                string folder = GetOption(args, "/folder") ?? FindTechToolFolder();
                if (folder == null) return Cancelled;
                var installer = new LoginInstaller(folder);

                if (args.Contains("/install")) { installer.Install(); return Success; }
                if (args.Contains("/uninstall")) { installer.Uninstall(); return Success; }
                return args.Contains("/restore") ? Restore(installer) : Configure(installer);
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, MessageKind.Warning);
                return Failed;
            }
        }

        static int Configure(LoginInstaller installer)
        {
            UserSettings saved = UserSettings.Load(), settings = UserSettings.Load();
            bool mustInstall = MustInstall(installer);
            if (!UserSettings.Exists) settings.UserId = installer.ReadPreviousUserId();
            DialogResult answer;
            do
            {
                using (var form = new MainForm(settings))
                {
                    // Without changes there is still something to save if the login DLL is missing or outdated.
                    form.HasChanges = current => mustInstall || !current.IsSameAs(saved);
                    form.MustCloseTechTool = () => LoginInstaller.IsTechToolRunning && !installer.IsUpToDate;
                    form.TechToolFolder = installer.Folder;
                    form.CanRestore = () => CanRestore(installer);
                    form.Restore = () => TryRestore(installer);
                    answer = form.ShowDialog();
                    settings = form.Settings;   // also keeps what was typed when the settings change
                    if (form.TechToolFolder != installer.Folder)
                    {
                        installer = new LoginInstaller(form.TechToolFolder);
                        mustInstall = MustInstall(installer);
                    }
                }
            } while (answer == MainForm.SettingsChanged);
            if (answer == MainForm.LoginRestored) return Success;
            if (answer != DialogResult.OK) return Cancelled;

            if (!installer.IsUpToDate)
            {
                int result = installer.CanWrite ? Run(installer.Install) : RunElevated("/install", installer.Folder);
                if (result != Success) return result;
            }
            settings.Save();
            ShowMessage(Texts.Get("PreferencesSaved"), MessageKind.Success);
            return Success;
        }

        // If the installation cannot be checked, saving is allowed so that the problem is reported.
        static bool MustInstall(LoginInstaller installer)
        {
            try { return !installer.IsUpToDate; }
            catch (Exception) { return true; }
        }

        // As above, if it cannot be checked, restoring is allowed so that the problem is reported.
        static bool CanRestore(LoginInstaller installer)
        {
            try { return installer.IsInstalled || UserSettings.Exists; }
            catch (Exception) { return true; }
        }

        // Used from the settings window, which stays open if there is a problem.
        static bool TryRestore(LoginInstaller installer)
        {
            try { return Restore(installer) == Success; }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, MessageKind.Warning);
                return false;
            }
        }

        static int Restore(LoginInstaller installer)
        {
            if (!installer.IsInstalled && !UserSettings.Exists)
            {
                ShowMessage(Texts.Get("NothingToRestore"), MessageKind.Information);
                return Success;
            }
            if (!silent && !LocalizedForm.Confirm(Texts.Get("ConfirmRestore"), Texts.Get("Restore")))
                return Cancelled;
            if (installer.IsInstalled)
            {
                int result = installer.CanWrite ? Run(installer.Uninstall) : RunElevated("/uninstall", installer.Folder);
                if (result != Success) return result;
            }
            UserSettings.Delete();
            ShowMessage(Texts.Get("Restored"), MessageKind.Success);
            return Success;
        }

        static int Run(Action action)
        {
            action();
            return Success;
        }

        // Only the change to the Tech Tool folder is elevated, so the preferences always belong to
        // the current Windows account. The elevated copy reports its own errors.
        static int RunElevated(string action, string folder)
        {
            var start = new ProcessStartInfo(Application.ExecutablePath, action + " /language " + Texts.Code + " /folder \"" + folder + "\"");
            start.Verb = "runas";
            start.UseShellExecute = true;
            try
            {
                using (Process process = Process.Start(start))
                {
                    process.WaitForExit();
                    return process.ExitCode;
                }
            }
            catch (Win32Exception ex)
            {
                if (ex.NativeErrorCode != ErrorElevationDeclined) throw;
                throw new Exception(Texts.Get("AdminRequired"));
            }
        }

        static string GetOption(string[] args, string name)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        static string FindTechToolFolder()
        {
            string saved = ProgramSetting.TechToolFolder.Load();
            if (saved != "" && LoginInstaller.IsTechToolFolder(saved)) return saved;

            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string folder = Path.Combine(programFiles, @"Tech Tool\Tech Tool");
            if (File.Exists(Path.Combine(folder, LoginInstaller.ProcessName + ".exe"))) return folder;

            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = Texts.Get("SelectFolder", LoginInstaller.ProcessName + ".exe");
                if (dialog.ShowDialog() != DialogResult.OK) return null;
                if (LoginInstaller.IsTechToolFolder(dialog.SelectedPath)) ProgramSetting.TechToolFolder.Save(dialog.SelectedPath);
                return dialog.SelectedPath;
            }
        }

        static void ShowMessage(string message, MessageKind kind)
        {
            if (silent) Console.WriteLine(message);
            else LocalizedForm.ShowMessage(message, kind);
        }
    }
}
