// Login preferences of the current Windows account. Shared by Remember Login.exe and the login DLL.
// The password is encrypted with Windows DPAPI: only this Windows account can decrypt it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RememberLogin
{
    public enum Connectivity { CentralSystems, Offline }

    public class UserSettings
    {
        public string UserId = "";
        public string Password = "";
        public Connectivity Connectivity = Connectivity.CentralSystems;
        public bool SynchronizeProfile = false;

        static readonly string FilePath = GetFilePath("RememberLogin");
        // Location used before version 2.0. It is still read, and removed on the next save.
        static readonly string PreviousFilePath = GetFilePath("TechToolUser");

        static string GetFilePath(string folder)
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(appData, folder, "settings.txt");
        }

        public static bool Exists { get { return File.Exists(FilePath) || File.Exists(PreviousFilePath); } }

        public static UserSettings Load()
        {
            var settings = new UserSettings();
            if (!Exists) return settings;

            var values = new Dictionary<string, string>();
            string file = File.Exists(FilePath) ? FilePath : PreviousFilePath;
            foreach (string line in File.ReadAllLines(file, Encoding.UTF8))
            {
                int separator = line.IndexOf('=');
                if (separator > 0) values[line.Substring(0, separator)] = line.Substring(separator + 1);
            }

            string value;
            if (values.TryGetValue("UserId", out value)) settings.UserId = value;
            if (values.TryGetValue("Password", out value)) settings.Password = Decrypt(value);
            if (values.TryGetValue("Connectivity", out value)) Enum.TryParse(value, out settings.Connectivity);
            if (values.TryGetValue("SynchronizeProfile", out value)) bool.TryParse(value, out settings.SynchronizeProfile);
            return settings;
        }

        public bool IsSameAs(UserSettings other)
        {
            return UserId == other.UserId && Password == other.Password
                && Connectivity == other.Connectivity && SynchronizeProfile == other.SynchronizeProfile;
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllLines(FilePath, new[]
            {
                "UserId=" + UserId,
                "Password=" + Encrypt(Password),
                "Connectivity=" + Connectivity,
                "SynchronizeProfile=" + SynchronizeProfile
            }, new UTF8Encoding(false));
            DeleteWithFolder(PreviousFilePath);
        }

        public static void Delete()
        {
            DeleteWithFolder(FilePath);
            DeleteWithFolder(PreviousFilePath);
        }

        // The folder is also deleted if nothing else is left in it.
        internal static void DeleteWithFolder(string file)
        {
            if (!File.Exists(file)) return;
            File.Delete(file);
            string folder = Path.GetDirectoryName(file);
            if (Directory.GetFileSystemEntries(folder).Length == 0) Directory.Delete(folder);
        }

        static string Encrypt(string text)
        {
            if (text == "") return "";
            return Convert.ToBase64String(
                ProtectedData.Protect(Encoding.UTF8.GetBytes(text), null, DataProtectionScope.CurrentUser));
        }

        // Unreadable data (for example, copied from another computer) is treated as "no password saved".
        static string Decrypt(string text)
        {
            if (text == "") return "";
            try
            {
                return Encoding.UTF8.GetString(
                    ProtectedData.Unprotect(Convert.FromBase64String(text), null, DataProtectionScope.CurrentUser));
            }
            catch (CryptographicException) { return ""; }
            catch (FormatException) { return ""; }
        }
    }
}
