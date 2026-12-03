using System.Diagnostics;
using System.Text;

namespace DirectRouting
{
    internal sealed partial class MainWindow : Form
    {
        private readonly RouteManager manager = null!;
        private readonly bool isAdministrator;
        private RoutePlan? plan;
        private bool busy;
        private bool hasPendingCleanup;

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(RouteManager manager, bool isAdministrator, string restoredTarget)
            : this()
        {
            this.manager = manager;
            this.isAdministrator = isAdministrator;
            StyleTable(preview);
            StyleTable(rules);
            var applyColor = applyButton.BackColor;
            applyButton.EnabledChanged += (_, _) => applyButton.BackColor = applyButton.Enabled
                ? applyColor
                : Color.FromArgb(230, 237, 248);

            input.TextChanged += (_, _) => ClearPreview();
            rules.SelectedIndexChanged += (_, _) => UpdateControls();
            previewButton.Click += async (_, _) => await ShowPreview();
            applyButton.Click += async (_, _) => await Apply();
            refreshButton.Click += async (_, _) =>
            {
                if (SelectedRule is { } selected)
                {
                    input.Text = selected.Target;
                    await ShowPreview();
                }
            };
            deleteButton.Click += async (_, _) =>
            {
                if (SelectedRule is { } selected && EnsureAdministrator())
                {
                    await RunAction("Удаление правила…", async () =>
                        status.Text = await Task.Run(() => manager.Delete(selected.Target)), reload: true);
                }
            };
            cleanupButton.Click += async (_, _) =>
            {
                if (EnsureAdministrator())
                {
                    await RunAction("Очистка маршрутов…", async () =>
                        status.Text = await Task.Run(manager.RetryCleanup), reload: true);
                }
            };
            FormClosing += (_, args) => args.Cancel = busy;

            Shown += async (_, _) =>
            {
                ReloadRules();
                if (restoredTarget.Length > 0)
                {
                    input.Text = restoredTarget;
                    await ShowPreview();
                }
                else if (status.Text.Length == 0)
                {
                    status.Text = "Введите URL или подсеть в формате CIDR, например 178.130.128.0/24.";
                }
            };
            UpdateControls();
        }

        private RoutingRule? SelectedRule => rules.SelectedItems.Count == 1
            ? (RoutingRule)rules.SelectedItems[0].Tag : null;

        private static void StyleTable(ListView table)
        {
            var widths = table.Columns.Cast<ColumnHeader>().Select(column => column.Width).ToArray();
            var totalWidth = widths.Sum();

            void FitColumns()
            {
                var availableWidth = table.ClientSize.Width;
                if (availableWidth <= 0)
                    return;

                for (var index = 0; index < widths.Length - 1; index++)
                    table.Columns[index].Width = availableWidth * widths[index] / totalWidth;

                // Значение -2 растягивает последний столбец на оставшееся место.
                table.Columns[widths.Length - 1].Width = -2;
            }

            table.ClientSizeChanged += (_, _) => FitColumns();
            table.HandleCreated += (_, _) => FitColumns();

            if (SystemInformation.HighContrast)
                return;

            table.DrawItem += (_, args) => args.DrawDefault = true;
            table.DrawSubItem += (_, args) => args.DrawDefault = true;
            table.DrawColumnHeader += (_, args) =>
            {
                using var background = new SolidBrush(Color.FromArgb(235, 241, 250));
                args.Graphics.FillRectangle(background, args.Bounds);
                var textBounds = Rectangle.Inflate(args.Bounds, -6, 0);
                TextRenderer.DrawText(args.Graphics, args.Header.Text, args.Font, textBounds,
                    Color.FromArgb(51, 71, 102),
                    TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            };
            table.OwnerDraw = true;
        }

        private async Task ShowPreview()
        {
            ClearPreview();
            var target = input.Text;
            await RunAction("Поиск адресов и шлюза Wi-Fi…", async () =>
            {
                var prepared = await Task.Run(() => RoutePlan.Create(target));
                plan = prepared;
                foreach (var route in prepared.Routes)
                {
                    var name = prepared.InterfaceNames[route.InterfaceIndex];
                    preview.Items.Add(new ListViewItem(new[] { route.Prefix, route.Gateway, $"{name} ({route.InterfaceIndex})" }));
                }

                foreach (var prefix in prepared.Unrouted)
                    preview.Items.Add(new ListViewItem(new[] { prefix, "Нет шлюза", "" }) { ForeColor = Color.DarkRed });

                status.Text = prepared.Routes.Count == 0 ? "Подключитесь к Wi-Fi с доступным шлюзом."
                    : prepared.Unrouted.Count > 0 ? "Применение добавит маршруты для строк со шлюзом. Остальные адреса могут идти через VPN."
                    : "Проверьте адреса и шлюз, затем нажмите «Применить».";
            });
        }

        private async Task Apply()
        {
            if (plan is not { } prepared || !EnsureAdministrator(prepared.Target))
                return;

            await RunAction("Сохранение маршрутов…", async () =>
            {
                // Повторяем выбор шлюза, если Wi-Fi поменялся со времени предпросмотра.
                var current = await Task.Run(prepared.RecheckGateways);
                if (!current.Routes.Select(route => route.Key).ToHashSet().SetEquals(prepared.Routes.Select(route => route.Key)) ||
                    !current.Unrouted.ToHashSet().SetEquals(prepared.Unrouted))
                {
                    ClearPreview();
                    status.Text = "Шлюз Wi-Fi изменился. Откройте предпросмотр заново.";
                    return;
                }

                status.Text = await Task.Run(() => manager.Apply(prepared));
            }, reload: true);
        }

        private bool EnsureAdministrator(string target = "")
        {
            if (isAdministrator)
                return true;

            try
            {
                var argument = target.Length == 0 ? "" : $"--preview {Convert.ToBase64String(Encoding.UTF8.GetBytes(target))}";
                using var elevated = Process.Start(new ProcessStartInfo
                {
                    FileName = Application.ExecutablePath,
                    Arguments = argument,
                    UseShellExecute = true,
                    Verb = "runas"
                });
                Close();
            }
            catch (System.ComponentModel.Win32Exception error)
            {
                status.Text = error.NativeErrorCode == 1223 ? "Для изменения маршрутов нужны права администратора."
                    : $"Не удалось открыть окно администратора. {error.Message}";
            }

            return false;
        }

        private async Task RunAction(string progress, Func<Task> action, bool reload = false)
        {
            busy = true;
            status.Text = progress;
            UpdateControls();
            try
            {
                await action();
            }
            catch (Exception error)
            {
                status.Text = error.Message;
            }
            finally
            {
                if (reload)
                    ReloadRules();
                busy = false;
                UpdateControls();
            }
        }

        private void ClearPreview()
        {
            plan = null;
            preview.Items.Clear();
            UpdateControls();
        }

        private void ReloadRules()
        {
            try
            {
                var selected = SelectedRule?.Target;
                var state = manager.Load();
                rules.Items.Clear();
                foreach (var rule in state.Rules.OrderBy(item => item.Target, StringComparer.Ordinal))
                {
                    var prefixes = string.Join(", ", rule.Routes.Select(route => route.Prefix));
                    var row = new ListViewItem(new[] { rule.Target, prefixes }) { Tag = rule, ToolTipText = prefixes };
                    rules.Items.Add(row);
                    row.Selected = rule.Target == selected;
                }

                hasPendingCleanup = state.UnusedRoutes().Count > 0;
            }
            catch (Exception error)
            {
                status.Text = $"Не удалось прочитать сохранённые правила. {error.Message}";
            }

            UpdateControls();
        }

        private void UpdateControls()
        {
            input.Enabled = !busy;
            previewButton.Enabled = !busy && input.Text.Trim().Length > 0;
            applyButton.Enabled = !busy && plan?.Routes.Count > 0;
            refreshButton.Enabled = !busy && SelectedRule != null;
            deleteButton.Enabled = !busy && SelectedRule != null;
            cleanupButton.Visible = hasPendingCleanup;
            cleanupButton.Enabled = !busy;
            UseWaitCursor = busy;
        }
    }
}
