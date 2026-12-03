using System.Security.Principal;
using System.Text;

namespace DirectRouting;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var stateFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "DirectRouting", "rules.json");

        using var identity = WindowsIdentity.GetCurrent();
        var isAdministrator = new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
        var manager = new RouteManager(new WindowsRoutes(), stateFile);
        var restoredTarget = "";
        if (args.Length == 2 && args[0] == "--preview")
        {
            try
            {
                restoredTarget = Encoding.UTF8.GetString(Convert.FromBase64String(args[1]));
            }
            catch (FormatException)
            {
                // Запускаем окно с пустым полем при некорректном аргументе.
            }
        }

        Application.Run(new MainWindow(manager, isAdministrator, restoredTarget));
    }
}
