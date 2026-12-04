using System.Windows;

namespace Ssim.Tray;

public partial class App : System.Windows.Application
{
    public static EngineClient Engine { get; } = new();

    private Mutex? _single;
    private EventWaitHandle? _showSignal;
    private MainVm? _vm;
    private TrayIcon? _tray;
    private MainWindow? _window;
    private bool _primed;  // first status after (re)connecting: remember, don't announce

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // One tray app per user: a second launch just opens the existing window.
        _single = new Mutex(true, @"Local\SSIM.Tray", out bool first);
        _showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\SSIM.Tray.Show");
        if (!first)
        {
            _showSignal.Set();
            Shutdown();
            return;
        }
        new Thread(() =>
        {
            while (_showSignal.WaitOne()) Dispatcher.Invoke(ShowWindow);
        }) { IsBackground = true }.Start();

        _vm = new MainVm(Engine);
        _tray = new TrayIcon(_vm, ShowWindow, Quit);
        // The window's strings are fixed when it is built, so a language switch rebuilds it.
        Ui.LanguageChanged += () => Dispatcher.Invoke(() =>
        {
            RebuildWindow();
            _tray?.UpdateTooltip();
        });

        var known = new Dictionary<string, (int slot, bool low)>();
        Engine.ConnectionChanged += connected => Dispatcher.Invoke(() =>
        {
            _vm.EngineConnected = connected;
            _primed = false;
            if (!connected) _vm.Apply(new System.Text.Json.Nodes.JsonObject());
            _tray.UpdateTooltip();
        });
        Engine.StatusReceived += status => Dispatcher.Invoke(() =>
        {
            _vm.Apply(status);
            _tray.UpdateTooltip();
            NotifyChanges(known);
        });
        Engine.Start();

        if (!e.Args.Contains("--tray")) ShowWindow();
    }

    private const int LowBattery = 15, ClearBattery = 30;

    // Balloon notices for connects, disconnects and low battery.
    private void NotifyChanges(Dictionary<string, (int slot, bool low)> known)
    {
        if (!_primed)
        {
            known.Clear();
            foreach (var c in _vm!.Managed) known[c.Serial] = (c.Slot, c.Battery is >= 0 and <= LowBattery);
            _primed = true;
            return;
        }
        foreach (var c in _vm!.Managed)
        {
            bool isNew = !known.TryGetValue(c.Serial, out var prev);
            if (isNew) _tray!.Notify(string.Format(Ui.NotifyConnectedFmt, c.Slot), $"{c.Name} · {c.TransportLabel}");
            // Warn once when it drops to LowBattery; re-arm only after it climbs past
            // ClearBattery (charging), so a reading hovering at the line stays quiet.
            bool low = isNew ? c.Battery is >= 0 and <= LowBattery : prev.low;
            if (!isNew && !low && c.Battery is >= 0 and <= LowBattery)
            {
                _tray!.Notify(string.Format(Ui.NotifyBatteryLowFmt, c.Slot), string.Format(Ui.NotifyBatteryAtFmt, c.Name, c.Battery));
                low = true;
            }
            else if (low && c.Battery >= ClearBattery)
            {
                low = false;
            }
            known[c.Serial] = (c.Slot, low);
        }
        foreach (var gone in known.Keys.Where(k => _vm.Managed.All(c => c.Serial != k)).ToList())
        {
            _tray!.Notify(string.Format(Ui.NotifyDisconnectedFmt, known[gone].slot), "");
            known.Remove(gone);
        }
    }

    private void ShowWindow()
    {
        if (_window == null)
        {
            _window = new MainWindow(_vm!);
            _window.Closed += (_, _) => _window = null;
        }
        _window.Show();
        if (_window.WindowState == WindowState.Minimized) _window.WindowState = WindowState.Normal;
        _window.Activate();
    }

    private void RebuildWindow()
    {
        if (_window != null)
        {
            _window.AllowClose = true;
            _window.Close();
        }
        ShowWindow();
    }

    private void Quit()
    {
        _tray?.Dispose();
        Engine.Dispose();
        Shutdown();
    }
}
