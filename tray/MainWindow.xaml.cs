using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;

namespace Ssim.Tray;

public partial class MainWindow : Window
{
    // Name of the engine's Windows service.
    private const string ServiceName = "SSIM";

    private bool _loading;
    // Set while the app rebuilds this window for a language change: the close is wanted then.
    public bool AllowClose { get; set; }

    public MainWindow(MainVm vm)
    {
        InitializeComponent();
        DataContext = vm;
        LoadLocalSettings();
    }

    private void LoadLocalSettings()
    {
        _loading = true;
        AutostartCheck.IsChecked = Autostart.Enabled;
        var steam = SteamInput.Read();
        SteamCheck.IsChecked = steam == true;
        SteamCheck.IsEnabled = SteamApply.IsEnabled = steam != null;
        SteamStatus.Text = steam == null
            ? Ui.SteamNotFound
            : SteamInput.IsRunning ? Ui.SteamApplyRestarts : "";
        LanguageCombo.SelectedIndex = Ui.Chinese ? 1 : 0;
        _loading = false;
    }

    // Closing the window keeps SSIM in the notification area.
    protected override void OnClosing(CancelEventArgs e)
    {
        if (!AllowClose)
        {
            e.Cancel = true;
            Hide();
        }
    }

    private static T? Item<T>(object sender) where T : class => (sender as FrameworkElement)?.DataContext as T;

    private async void Identify_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is { } c) Show(await App.Engine.IdentifyAsync(c.Serial));
    }

    private async void Recenter_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is { } c) Show(await App.Engine.RecenterAsync(c.Serial));
    }

    private async void Disconnect_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is { } c) Show(await App.Engine.DisconnectAsync(c.Serial));
    }

    private async void Release_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is { } c) Show(await App.Engine.SetControllerAsync(c.Serial, "managed", false));
    }

    private async void Split_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is not { } c) return;
        foreach (var id in c.Members) Show(await App.Engine.SetControllerAsync(id, "joyconSingle", true));
    }

    private async void Pair_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is not { } c) return;
        // Clear "single" on every lone Joy-Con, so this one has a partner to pair with.
        var vm = (MainVm)DataContext;
        var ids = vm.Controllers.Where(x => x.IsSingleJoyCon).SelectMany(x => x.Members).Union(c.Members).ToList();
        foreach (var id in ids) Show(await App.Engine.SetControllerAsync(id, "joyconSingle", false));
        if (!((MainVm)DataContext).CombineJoyCons)
            MessageBox.Show(this, Ui.PairJoyConHint, Title, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void Enable_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is { } c) Show(await App.Engine.SetControllerAsync(c.Serial, "managed", true));
    }

    private async void SimpleMode_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is { } c)
            Show(await App.Engine.SendAsync(new JsonObject { ["cmd"] = "switch1Mode", ["id"] = c.Serial, ["mode"] = "simple" }));
    }

    private async void FullMode_Click(object sender, RoutedEventArgs e)
    {
        if (Item<ControllerVm>(sender) is { } c)
            Show(await App.Engine.SendAsync(new JsonObject { ["cmd"] = "switch1Mode", ["id"] = c.Serial, ["mode"] = "full" }));
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Hide();

    // The strings in the XAML are read when the window is built, so switching
    // language saves the choice and rebuilds the window (App does that).
    private void Language_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_loading) return;
        Ui.SetLanguage(LanguageCombo.SelectedIndex == 1 ? "zh" : "en");
    }

    private void Show(JsonObject reply)
    {
        if ((bool?)reply["ok"] != true)
            MessageBox.Show(this, (string?)reply["error"] ?? Ui.SomethingWentWrong, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private async void SteamApply_Click(object sender, RoutedEventArgs e)
    {
        bool want = SteamCheck.IsChecked == true;
        if (SteamInput.IsRunning &&
            MessageBox.Show(this, Ui.SteamCloseConfirm, Title,
                MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
        {
            LoadLocalSettings();
            return;
        }
        SteamApply.IsEnabled = false;
        SteamStatus.Text = Ui.Applying;
        SteamStatus.Text = await SteamInput.WriteAsync(want);
        SteamApply.IsEnabled = true;
    }

    private void Autostart_Changed(object sender, RoutedEventArgs e)
    {
        if (!_loading) Autostart.Enabled = AutostartCheck.IsChecked == true;
    }

    private void RestartEngine_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Restarting a service needs administrator rights, so this asks via UAC.
            Process.Start(new ProcessStartInfo("powershell.exe",
                $"-NoProfile -WindowStyle Hidden -Command Restart-Service {ServiceName}")
            {
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden,
            });
            ((MainVm)DataContext).RestartNeeded = false;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // The user declined the UAC prompt.
        }
    }
}
