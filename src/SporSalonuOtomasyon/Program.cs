using System.Globalization;
using SporSalonuOtomasyon.Forms;

namespace SporSalonuOtomasyon;

internal static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası. Önce bağlantı ekranı (LoginForm) gösterilir;
    /// App.config'teki bağlantı dizesiyle SQL Server'a bağlanılamazsa uygulama açılmaz.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        CultureInfo kultur = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = kultur;
        CultureInfo.DefaultThreadCurrentUICulture = kultur;
        Thread.CurrentThread.CurrentCulture = kultur;
        Thread.CurrentThread.CurrentUICulture = kultur;

        ApplicationConfiguration.Initialize();

        using (LoginForm login = new())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;
        }

        Application.Run(new MainForm());
    }
}
