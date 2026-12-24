using System.Reflection;

// Shared by Remember Login.exe and the login DLL.
[assembly: AssemblyProduct("Tech Tool - Remember Login")]
[assembly: AssemblyCompany(RememberLogin.Product.Author)]
[assembly: AssemblyCopyright("Copyright \u00A9 2026 " + RememberLogin.Product.Author + " - " + RememberLogin.Product.Url)]
[assembly: AssemblyDescription("Unofficial add-on that fills in the Tech Tool login window. Not affiliated with Volvo. Source code: " + RememberLogin.Product.Url)]
[assembly: AssemblyVersion("2.7.7.0")]

namespace RememberLogin
{
    static class Product
    {
        public const string Author = "rudy-rojas";
        public const string Url = "https://github.com/rudy-rojas/techtool-remember-login";
    }
}
