using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;

namespace DirectRouting;

internal sealed class WindowsRoute
{
    public string Prefix { get; set; } = "";
    public int InterfaceIndex { get; set; }
    public string Gateway { get; set; } = "";
    public string Store { get; set; } = "";
    public int Metric { get; set; }
    public bool IsManagedProtocol { get; set; }

    public (string, int, string) Key => (Prefix, InterfaceIndex, Gateway.Split('%')[0]);
}

internal sealed class RouteAddition
{
    public Route Route { get; }
    public int Metric { get; }
    public bool ActiveOnly { get; }

    public RouteAddition(Route route, int metric, bool activeOnly = false)
    {
        Route = route;
        Metric = metric;
        ActiveOnly = activeOnly;
    }
}

internal interface IWindowsRoutes
{
    WindowsRoute[] List();
    void Add(List<RouteAddition> entries);
    void Remove(List<Route> entries, int metric, bool activeOnly = false);
    string[] Check(List<Route> entries);
}

internal sealed class WindowsRoutes : IWindowsRoutes
{
    public WindowsRoute[] List() => Read<WindowsRoute[]>(new { Action = "List" });
    public void Add(List<RouteAddition> entries) => Run(new { Action = "Add", Entries = entries });
    public void Remove(List<Route> entries, int metric, bool activeOnly = false) =>
        Run(new { Action = "Remove", Entries = entries, Metric = metric, ActiveOnly = activeOnly });

    public string[] Check(List<Route> entries) => Read<string[]>(new { Action = "Check", Entries = entries });

    private static T Read<T>(object request) => new JavaScriptSerializer().Deserialize<T>(Run(request));

    private static string Run(object request)
    {
        using var resource = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("DirectRouting.WindowsRoutes.ps1")!;
        using var reader = new StreamReader(resource);
        var command = Convert.ToBase64String(Encoding.Unicode.GetBytes(reader.ReadToEnd()));
        var powershell = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
        var startInfo = new ProcessStartInfo
        {
            FileName = powershell,
            Arguments = $"-NoLogo -NoProfile -NonInteractive -EncodedCommand {command}",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        startInfo.EnvironmentVariables["DIRECT_ROUTING_REQUEST"] = new JavaScriptSerializer().Serialize(request);
        using var process = Process.Start(startInfo)!;

        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();

        if (!process.WaitForExit(45_000))
        {
            process.Kill();
            process.WaitForExit();
            throw new TimeoutException("Windows не ответила на запрос к таблице маршрутов за 45 секунд.");
        }

        if (process.ExitCode != 0)
            throw new InvalidOperationException($"Ошибка таблицы маршрутов Windows. {error.GetAwaiter().GetResult().Trim()}");

        return output.GetAwaiter().GetResult();
    }
}

internal sealed class RuleState
{
    public List<RoutingRule> Rules { get; set; } = new();
    public List<Route> Owned { get; set; } = new();

    internal List<Route> UnusedRoutes()
    {
        var wanted = Rules.SelectMany(rule => rule.Routes).Select(route => route.Key).ToHashSet();
        return Owned.Where(route => !wanted.Contains(route.Key)).ToList();
    }
}

internal sealed class RouteManager
{
    private const int RouteMetric = 1;
    private readonly IWindowsRoutes windows;
    private readonly string stateFile;

    public RouteManager(IWindowsRoutes windows, string stateFile)
    {
        this.windows = windows;
        this.stateFile = stateFile;
    }

    public RuleState Load()
    {
        try
        {
            using var stream = new FileStream(stateFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            return new JavaScriptSerializer().Deserialize<RuleState>(reader.ReadToEnd());
        }
        catch (FileNotFoundException)
        {
            return new RuleState();
        }
        catch (DirectoryNotFoundException)
        {
            return new RuleState();
        }
    }

    public string Apply(RoutePlan plan) => WithLock(() =>
    {
        if (plan.Routes.Count == 0)
            throw new InvalidOperationException("Для этих адресов нет шлюза Wi-Fi.");

        var state = Load();
        var installed = windows.List().ToLookup(route => route.Key);
        var additions = new List<RouteAddition>();
        var activeToReplace = new List<Route>();

        foreach (var route in plan.Routes)
        {
            var active = installed[route.Key].FirstOrDefault(item => item.Store == "ActiveStore");
            var persistent = installed[route.Key].FirstOrDefault(item => item.Store == "PersistentStore");
            if (persistent != null)
            {
                if (active == null)
                    additions.Add(new RouteAddition(route, persistent.Metric, activeOnly: true));
                continue;
            }

            var owned = state.Owned.Any(item => item.Key == route.Key);
            if (active != null)
            {
                if (!owned || active.Metric != RouteMetric || !active.IsManagedProtocol)
                    throw new InvalidOperationException($"Для {route.Prefix} уже есть временный маршрут Windows с этим шлюзом.");

                activeToReplace.Add(route);
            }

            additions.Add(new RouteAddition(route, RouteMetric));
            if (!owned)
                state.Owned.Add(route);
        }

        // Записываем принадлежность маршрутов до изменения Windows, чтобы восстановиться после прерывания.
        Save(state);
        var desiredByPrefix = plan.Routes.ToDictionary(route => route.Prefix);
        var updated = new RuleState
        {
            Owned = state.Owned.ToList(),
            Rules = state.Rules.Select(rule => rule.Target == plan.Target
                ? new RoutingRule { Target = rule.Target, Routes = plan.Routes }
                : new RoutingRule
                {
                    Target = rule.Target,
                    Routes = rule.Routes.Select(route => desiredByPrefix.TryGetValue(route.Prefix, out var current)
                        ? current : route).ToList()
                }).ToList()
        };
        if (!updated.Rules.Any(rule => rule.Target == plan.Target))
            updated.Rules.Add(new RoutingRule { Target = plan.Target, Routes = plan.Routes });

        try
        {
            if (activeToReplace.Count > 0)
                windows.Remove(activeToReplace, RouteMetric, activeOnly: true);
            if (additions.Count > 0)
            {
                windows.Add(additions);
                var saved = windows.List().ToLookup(route => route.Key);
                foreach (var addition in additions)
                {
                    var stores = saved[addition.Route.Key].Select(route => route.Store).ToHashSet();
                    if (!stores.Contains("ActiveStore") || !stores.Contains("PersistentStore"))
                    {
                        throw new InvalidOperationException(
                            $"Windows не подтвердила активный и постоянный маршрут для {addition.Route.Prefix}.");
                    }
                }
            }

            Save(updated);
        }
        catch (Exception operationError)
        {
            try
            {
                CleanUnused(state);
            }
            catch (Exception cleanupError)
            {
                throw new InvalidOperationException($"{operationError.Message}\nОчистка ожидает повтора. {cleanupError.Message}", operationError);
            }

            throw;
        }

        var cleanup = FinishCleanup(updated);
        var status = $"Правило сохранено. Маршрутов через Wi-Fi: {plan.Routes.Count}.";
        try
        {
            var different = windows.Check(plan.Routes);
            if (different.Length > 0)
                status += $" Windows выбрала другой маршрут или не нашла маршрут для {string.Join(", ", different)}.";
        }
        catch (Exception error)
        {
            status += $" Проверка выбранного маршрута недоступна. {error.Message}";
        }

        if (plan.Unrouted.Count > 0)
            status += $" Адресов без шлюза Wi-Fi: {plan.Unrouted.Count}.";

        return status + cleanup;
    });

    public string Delete(string target) => WithLock(() =>
    {
        var state = Load();
        state.Rules.RemoveAll(rule => rule.Target == target);
        Save(state);
        return "Правило удалено." + FinishCleanup(state);
    });

    public string RetryCleanup() => WithLock(() =>
    {
        CleanUnused(Load());
        return "Очистка завершена.";
    });

    private string FinishCleanup(RuleState state)
    {
        try
        {
            CleanUnused(state);
            return "";
        }
        catch (Exception error)
        {
            return $" Очистка старых маршрутов ожидает повтора. {error.Message}";
        }
    }

    private void CleanUnused(RuleState state)
    {
        var unused = state.UnusedRoutes();
        if (unused.Count == 0)
            return;

        windows.Remove(unused, RouteMetric);
        var unusedKeys = unused.Select(route => route.Key).ToHashSet();
        state.Owned.RemoveAll(route => unusedKeys.Contains(route.Key));
        Save(state);
    }

    private void Save(RuleState state)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(stateFile)!);
        var staging = stateFile + ".tmp";
        using (var stream = File.Create(staging))
        {
            var contents = Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(state));
            stream.Write(contents, 0, contents.Length);
            stream.Flush(flushToDisk: true);
        }

        if (File.Exists(stateFile))
            File.Replace(staging, stateFile, null);
        else
            File.Move(staging, stateFile);
    }

    private static T WithLock<T>(Func<T> action)
    {
        using var mutex = new Mutex(false, @"Global\DirectRouting.RouteChanges");
        try
        {
            if (!mutex.WaitOne(TimeSpan.FromSeconds(5)))
                throw new InvalidOperationException("Другая копия программы меняет маршруты. Повторите действие через несколько секунд.");
        }
        catch (AbandonedMutexException)
        {
            // Незавершённые изменения остаются в сохранённом состоянии.
        }

        try
        {
            return action();
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }
}
