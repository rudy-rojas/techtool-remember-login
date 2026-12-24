using System;
using System.IO;

namespace RememberLogin
{
    // Settings of this program, each one in its own file. An empty value means automatic.
    // They are kept apart from the login preferences, so restoring the login does not change them.
    class ProgramSetting
    {
        public static readonly ProgramSetting Language = new ProgramSetting("language.txt");
        public static readonly ProgramSetting TechToolFolder = new ProgramSetting("folder.txt");

        readonly string filePath;

        ProgramSetting(string fileName)
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            filePath = Path.Combine(appData, "RememberLogin", fileName);
        }

        public string Load()
        {
            return File.Exists(filePath) ? File.ReadAllText(filePath).Trim() : "";
        }

        public void Save(string value)
        {
            if (value == "")
            {
                UserSettings.DeleteWithFolder(filePath);
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            File.WriteAllText(filePath, value);
        }
    }
}
