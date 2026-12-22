using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace RememberLogin
{
    // Texts of the user interface, in the languages that Tech Tool supports.
    // Each language is an embedded file, src/App/Languages/<code>.txt, listed in src/App/resources.rsp.
    // A regional file such as es-MX.txt only contains what differs from es.txt.
    static class Texts
    {
        public const string Title = "Tech Tool - Remember Login";
        const string DefaultCode = "en";

        // Code and own name of each language, sorted by name.
        public static readonly KeyValuePair<string, string>[] Languages = FindLanguages();

        static Dictionary<string, string> texts;

        // Code of the language in use.
        public static string Code { get; private set; }

        public static bool IsRightToLeft { get { return new CultureInfo(Code).TextInfo.IsRightToLeft; } }

        // Language of Windows, or English if it is not available.
        public static string SystemCode
        {
            get
            {
                for (CultureInfo culture = CultureInfo.CurrentUICulture; culture.Name != ""; culture = culture.Parent)
                {
                    if (IsAvailable(culture.Name)) return culture.Name;
                    if (culture.Name == "zh-Hant") return "zh-HK";   // traditional Chinese: Taiwan, Macao
                }
                return DefaultCode;
            }
        }

        // An empty or unknown code selects the language of Windows.
        public static void Use(string code)
        {
            Code = IsAvailable(code) ? code : SystemCode;
            texts = Read(DefaultCode);
            string baseCode = Code.Split('-')[0];
            if (baseCode != Code && IsAvailable(baseCode)) AddTexts(baseCode);
            AddTexts(Code);
        }

        static void AddTexts(string code)
        {
            foreach (var text in Read(code)) texts[text.Key] = text.Value;
        }

        public static string Get(string key, params object[] values)
        {
            return values.Length == 0 ? texts[key] : string.Format(texts[key], values);
        }

        public static string NameOf(string code)
        {
            return Languages.First(l => l.Key == code).Value;
        }

        public static Font CreateFont()
        {
            Font system = SystemFonts.MessageBoxFont;
            string family;
            switch (Code)
            {
                case "zh": family = "Microsoft YaHei UI"; break;
                case "zh-HK": family = "Microsoft JhengHei UI"; break;
                case "ja": family = "Yu Gothic UI"; break;
                case "ko": family = "Malgun Gothic"; break;
                case "th": family = "Leelawadee UI"; break;
                case "hi": family = "Nirmala UI"; break;
                default: family = system.FontFamily.Name; break;
            }
            return new Font(family, Dpi.Px((system.SizeInPoints + 0.75F) * 96 / 72), GraphicsUnit.Pixel);
        }

        static bool IsAvailable(string code) { return Languages.Any(l => l.Key == code); }

        static KeyValuePair<string, string>[] FindLanguages()
        {
            return Assembly.GetExecutingAssembly().GetManifestResourceNames()
                .Where(name => name.EndsWith(".txt"))
                .Select(name => Path.GetFileNameWithoutExtension(name))
                .Select(code => new KeyValuePair<string, string>(code, Read(code)["LanguageName"]))
                .OrderBy(language => language.Value, StringComparer.InvariantCultureIgnoreCase)
                .ToArray();
        }

        static Dictionary<string, string> Read(string code)
        {
            var result = new Dictionary<string, string>();
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(code + ".txt"))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int separator = line.IndexOf('=');
                    if (separator > 0) result[line.Substring(0, separator)] = line.Substring(separator + 1).Replace("\\n", "\n");
                }
            }
            return result;
        }
    }
}
