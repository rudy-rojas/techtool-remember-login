using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace RememberLogin
{
    // Installs or removes the login DLL in the Tech Tool folder.
    // The only existing file it modifies is VolvoIt.Baf.Core.Ui.exe.config (a .backup of the original is kept until it is restored).
    class LoginInstaller
    {
        public const string ProcessName = "VolvoIt.Baf.Core.Ui";
        public const string ConfigFileName = ProcessName + ".exe.config";

        const string LoginDllName = "TechToolUser.Login.dll";
        const string OriginalLogin = @"Login\VolvoIt.Waf.Login.Ui.dll#VolvoIt.Waf.Login.Ui.Views.LoginWindow";
        const string CustomLogin = @"Login\TechToolUser.Login.dll#TechToolUser.RememberedLoginWindow";
        // Version 1.0 used Spanish names; it is detected so it can be upgraded or removed.
        const string LegacyLogin = @"Login\TechToolUsuario.Login.dll#TechToolUsuario.LoginWindow";

        static readonly Regex LoginSetting = new Regex(
            @"(<setting\s+name=""ExternalLoginWindow""[^>]*>\s*<value>)([^<]*)(</value>)");

        readonly string configFile, backupFile, loginFolder, originalDll, loginDll, previousUserFile, legacyDll, legacyUserFile;

        public LoginInstaller(string folder)
        {
            Folder = folder.TrimEnd('\\');
            loginFolder = Path.Combine(folder, "Login");
            configFile = Path.Combine(folder, ConfigFileName);
            backupFile = configFile + ".backup";
            originalDll = Path.Combine(loginFolder, "VolvoIt.Waf.Login.Ui.dll");
            loginDll = Path.Combine(loginFolder, LoginDllName);
            previousUserFile = Path.Combine(loginFolder, "TechToolUser.txt");
            legacyDll = Path.Combine(loginFolder, "TechToolUsuario.Login.dll");
            legacyUserFile = Path.Combine(loginFolder, "TechToolUsuario.txt");
            if (!File.Exists(configFile)) throw new Exception(Texts.Get("FileNotFound", configFile));
        }

        public string Folder { get; private set; }

        public static bool IsTechToolFolder(string folder)
        {
            return File.Exists(Path.Combine(folder, ConfigFileName));
        }

        // True if anything of ours, from any version, is present in the Tech Tool folder.
        public bool IsInstalled
        {
            get
            {
                return ReadLoginSetting() != OriginalLogin
                    || new[] { loginDll, backupFile, previousUserFile, legacyDll, legacyUserFile }.Any(File.Exists)
                    || DatedBackups.Any();
            }
        }

        public bool IsUpToDate
        {
            get
            {
                return ReadLoginSetting() == CustomLogin && File.Exists(loginDll) && File.Exists(SourceDll)
                    && File.ReadAllBytes(loginDll).SequenceEqual(ReadSourceDll());
            }
        }

        public bool CanWrite
        {
            get
            {
                try
                {
                    string probe = Path.Combine(loginFolder, Path.GetRandomFileName());
                    using (File.Create(probe, 1, FileOptions.DeleteOnClose)) { }
                    using (File.Open(configFile, FileMode.Open, FileAccess.ReadWrite)) { }
                    return true;
                }
                catch (UnauthorizedAccessException) { return false; }
            }
        }

        // Versions 1.0 and 1.1 kept the user ID next to the DLL.
        public string ReadPreviousUserId()
        {
            string file = File.Exists(previousUserFile) ? previousUserFile : legacyUserFile;
            return File.Exists(file) ? File.ReadAllText(file, Encoding.UTF8).Trim() : "";
        }

        public void Install()
        {
            EnsureTechToolIsClosed();
            if (!File.Exists(originalDll))
                throw new Exception(Texts.Get("LoginDllMissing", originalDll));
            byte[] source = ReadSourceDll();
            string current = ReadLoginSetting();

            // The config is changed last: if anything fails before that, Tech Tool keeps working as it was.
            File.WriteAllBytes(loginDll, source);
            if (current == OriginalLogin) BackUpConfig();
            WriteLoginSetting(current, CustomLogin);
            DeletePreviousFiles();
        }

        public void Uninstall()
        {
            EnsureTechToolIsClosed();
            // Only the changed line is reverted, so settings changed after the backup are kept.
            WriteLoginSetting(ReadLoginSetting(), OriginalLogin);
            File.Delete(loginDll);
            DeletePreviousFiles();
            File.Delete(backupFile);
        }

        // The DLL is distributed next to this program.
        static string SourceDll
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LoginDllName); }
        }

        static byte[] ReadSourceDll()
        {
            if (!File.Exists(SourceDll)) throw new Exception(Texts.Get("LoginDllMissing", SourceDll));
            return File.ReadAllBytes(SourceDll);
        }

        public static bool IsTechToolRunning
        {
            get { return Process.GetProcessesByName(ProcessName).Length > 0; }
        }

        static void EnsureTechToolIsClosed()
        {
            if (IsTechToolRunning)
                throw new Exception(Texts.Get("TechToolRunning"));
        }

        void DeletePreviousFiles()
        {
            File.Delete(previousUserFile);
            File.Delete(legacyDll);
            File.Delete(legacyUserFile);
            foreach (string file in DatedBackups) File.Delete(file);
        }

        // Before version 2.7.7 an additional backup, with its date, was kept after each update of Tech Tool.
        string[] DatedBackups
        {
            get
            {
                return Directory.GetFiles(Folder, ConfigFileName + ".backup.*")
                    .Where(file => Regex.IsMatch(file, @"\.backup\.[0-9]{14}$")).ToArray();
            }
        }

        string ReadLoginSetting()
        {
            MatchCollection matches = LoginSetting.Matches(File.ReadAllText(configFile, Encoding.UTF8));
            string value = matches.Count == 1 ? matches[0].Groups[2].Value.Trim() : null;
            if (value != OriginalLogin && value != CustomLogin && value != LegacyLogin)
                throw new Exception(Texts.Get("UnexpectedSetting", "ExternalLoginWindow"));
            return value;
        }

        void WriteLoginSetting(string current, string replacement)
        {
            if (current == replacement) return;
            byte[] previous = File.ReadAllBytes(configFile);
            bool hasBom = previous.Take(3).SequenceEqual(new byte[] { 0xEF, 0xBB, 0xBF });
            string text = LoginSetting.Replace(
                File.ReadAllText(configFile, Encoding.UTF8),
                m => m.Groups[1].Value + m.Groups[2].Value.Replace(current, replacement) + m.Groups[3].Value);
            try
            {
                File.WriteAllText(configFile, text, new UTF8Encoding(hasBom));
            }
            catch
            {
                File.WriteAllBytes(configFile, previous);
                throw;
            }
        }

        // Only called with the original config. After an update of Tech Tool it replaces the older backup.
        void BackUpConfig()
        {
            File.Copy(configFile, backupFile, true);
        }
    }
}
