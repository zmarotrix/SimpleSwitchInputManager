using System.Runtime.CompilerServices;

namespace Ssim.Tray;

/// <summary>
/// Every user-visible string of the tray app, in English and Chinese. The strings are read when a
/// window (or menu) is built, so switching the language rebuilds the window. English is the default.
/// Format properties ("...{0}...") are meant for string.Format.
/// </summary>
public static class Ui
{
    public static string Language { get; private set; } = UiLanguage.Load();

    public static bool Chinese => Language == "zh";

    /// <summary>Raised after the user picked another language.</summary>
    public static event Action? LanguageChanged;

    public static void SetLanguage(string language)
    {
        if ((language != "en" && language != "zh") || language == Language) return;
        Language = language;
        UiLanguage.Save(language);
        LanguageChanged?.Invoke();
    }

    private static string S([CallerMemberName] string? key = null) =>
        Chinese && Zh.TryGetValue(key!, out string? zh) ? zh : En.TryGetValue(key!, out string? en) ? en : key!;

    // ---- Window chrome, tabs, list ----
    public static string AppTitle => S();
    public static string TabControllers => S();
    public static string TabSettings => S();
    public static string SelectedController => S();
    public static string NameLabel => S();
    public static string PlayerLabel => S();
    public static string ShowsUpAs => S();
    public static string RumbleLabel => S();
    public static string ColSlot => S();
    public static string ColController => S();
    public static string ColConn => S();
    public static string ColBattery => S();
    public static string ColMode => S();
    public static string NoControllers => S();
    public static string UnmanagedHint => S();
    public static string RestartNeeded => S();

    // ---- Controller buttons and tooltips ----
    public static string BtnIdentify => S();
    public static string BtnRecenter => S();
    public static string BtnDisconnect => S();
    public static string BtnRelease => S();
    public static string BtnSplit => S();
    public static string BtnPair => S();
    public static string BtnEnable => S();
    public static string BtnSimpleMode => S();
    public static string BtnFullMode => S();
    public static string BtnClose => S();
    public static string BtnRestartEngine => S();
    public static string BtnApply => S();
    public static string TipIdentify => S();
    public static string TipRecenter => S();
    public static string TipDisconnect => S();
    public static string TipRelease => S();
    public static string TipSplit => S();
    public static string TipPair => S();
    public static string TipEnable => S();
    public static string TipSimpleMode => S();
    public static string TipFullMode => S();

    // ---- Settings tab ----
    public static string GrpNewControllers => S();
    public static string GrpButtons => S();
    public static string GrpBluetooth => S();
    public static string GrpJoyCons => S();
    public static string GrpMotionRumble => S();
    public static string GrpSteam => S();
    public static string GrpStartup => S();
    public static string GrpLanguage => S();
    public static string ChkSwapFaceButtons => S();
    public static string SwapFaceButtonsHint => S();
    public static string ChkBluetooth => S();
    public static string ChkPairBluetooth => S();
    public static string PairBluetoothHint => S();
    public static string ChkCombineJoyCons => S();
    public static string CombineJoyConsHint => S();
    public static string ChkDsu => S();
    public static string RumbleSafetyBefore => S();
    public static string RumbleSafetyAfter => S();
    public static string ChkSteam => S();
    public static string ChkAutostart => S();
    public static string LanguageLabel => S();
    public static string LanguageHint => S();

    // ---- Dialogs and status texts ----
    public static string SteamNotFound => S();
    public static string SteamApplyRestarts => S();
    public static string SteamCloseConfirm => S();
    public static string Applying => S();
    public static string SteamDidNotClose => S();
    public static string SteamSettingNotFound => S();
    public static string SteamOn => S();
    public static string SteamOff => S();
    public static string SomethingWentWrong => S();
    public static string PairJoyConHint => S();
    public static string EngineNotRunning => S();
    public static string NoEngineReply => S();
    public static string EnginePipeGone => S();

    // ---- Tray icon ----
    public static string TrayEngineOff => S();
    public static string TrayNoControllers => S();
    public static string TrayIdentifyTip => S();
    public static string TrayOpen => S();
    public static string TrayQuit => S();
    public static string TooltipNoControllers => S();
    public static string TooltipEngineOff => S();
    public static string TooltipPrefix => S();
    public static string TooltipListSeparator => S();
    public static string TooltipPlayerFmt => S();
    public static string NotifyConnectedFmt => S();
    public static string NotifyBatteryLowFmt => S();
    public static string NotifyBatteryAtFmt => S();
    public static string NotifyDisconnectedFmt => S();

    // ---- View-model labels ----
    public static string ModeDirectInput => S();
    public static string ModeXInput => S();
    public static string ModeDualSense => S();
    public static string TransportUsb => S();
    public static string TransportBluetooth => S();
    public static string TransportBtShort => S();
    public static string BatteryDash => S();
    public static string BatteryFmt => S();
    public static string ChargingSuffix => S();
    public static string PlayerFmt => S();
    public static string NoPlayerSlot => S();
    public static string NotManaged => S();
    public static string EngineRunning => S();
    public static string EngineNotRunningLabel => S();
    public static string SummaryFmt => S();

    private static readonly Dictionary<string, string> En = new()
    {
        [nameof(AppTitle)] = "Simple Switch Input Manager",
        [nameof(TabControllers)] = "Controllers",
        [nameof(TabSettings)] = "Settings",
        [nameof(SelectedController)] = "Selected controller",
        [nameof(NameLabel)] = "Name:",
        [nameof(PlayerLabel)] = "Player:",
        [nameof(ShowsUpAs)] = "Shows up as:",
        [nameof(RumbleLabel)] = "Rumble:",
        [nameof(ColSlot)] = "P",
        [nameof(ColController)] = "Controller",
        [nameof(ColConn)] = "Conn",
        [nameof(ColBattery)] = "Battery",
        [nameof(ColMode)] = "Mode",
        [nameof(NoControllers)] = "No controllers. Press a button on a paired controller, hold sync to pair one, or plug it in with USB.",
        [nameof(UnmanagedHint)] = "SSIM is leaving this controller alone, so Windows and games see it as it is. Enable it to give it a player light, rumble and your choice of mode.",
        [nameof(RestartNeeded)] = "Restart the SSIM engine for this change to take effect.",
        [nameof(BtnIdentify)] = "Identify",
        [nameof(BtnRecenter)] = "Recenter",
        [nameof(BtnDisconnect)] = "Disconnect",
        [nameof(BtnRelease)] = "Release",
        [nameof(BtnSplit)] = "Split",
        [nameof(BtnPair)] = "Pair",
        [nameof(BtnEnable)] = "Enable",
        [nameof(BtnSimpleMode)] = "Simple mode",
        [nameof(BtnFullMode)] = "Full mode",
        [nameof(BtnClose)] = "Close",
        [nameof(BtnRestartEngine)] = "Restart engine",
        [nameof(BtnApply)] = "Apply",
        [nameof(TipIdentify)] = "Sweep its lights and buzz it",
        [nameof(TipRecenter)] = "Let go of both sticks, then click: their resting position becomes center (until it reconnects)",
        [nameof(TipDisconnect)] = "Drop this controller's Bluetooth link (a lone Joy-Con takes its partner with it); press any button on it to reconnect",
        [nameof(TipRelease)] = "Stop managing this Switch 1 controller and hand it back to Windows",
        [nameof(TipSplit)] = "Use these Joy-Cons as two separate sideways controllers",
        [nameof(TipPair)] = "Combine with a Joy-Con of the other side into one controller",
        [nameof(TipEnable)] = "Let SSIM manage it: player lights, rumble, motion, your choice of mode",
        [nameof(TipSimpleMode)] = "Fix a controller another app left in full mode (all buttons lit in joy.cpl)",
        [nameof(TipFullMode)] = "The mode Steam and SDL emulators use for gyro",
        [nameof(GrpNewControllers)] = "New controllers",
        [nameof(GrpButtons)] = "Buttons",
        [nameof(GrpBluetooth)] = "Bluetooth",
        [nameof(GrpJoyCons)] = "Joy-Cons",
        [nameof(GrpMotionRumble)] = "Motion and rumble",
        [nameof(GrpSteam)] = "Steam",
        [nameof(GrpStartup)] = "Startup",
        [nameof(GrpLanguage)] = "Language",
        [nameof(ChkSwapFaceButtons)] = "Swap A/B and X/Y",
        [nameof(SwapFaceButtonsHint)] = "Off: buttons match by position, so Nintendo B is Xbox A. On: they match by label, so Nintendo A is Xbox A. Applies to all controllers.",
        [nameof(ChkBluetooth)] = "Connect Switch 2 controllers over Bluetooth",
        [nameof(ChkPairBluetooth)] = "Pair them to this PC (a button press reconnects them)",
        [nameof(PairBluetoothHint)] = "Pairing may replace the controller's pairing with a Switch console. Plug it into the console once to pair it back.",
        [nameof(ChkCombineJoyCons)] = "Pair a left and a right Joy-Con into one controller automatically",
        [nameof(CombineJoyConsHint)] = "A Joy-Con on its own works held sideways. Use Pair / Split on the Controllers tab to change one pair.",
        [nameof(ChkDsu)] = "Motion server for emulators (DSU), port",
        [nameof(RumbleSafetyBefore)] = "Stop rumble a game leaves running after",
        [nameof(RumbleSafetyAfter)] = "seconds (0 = never)",
        [nameof(ChkSteam)] = "Let Steam Input take over Switch controllers",
        [nameof(ChkAutostart)] = "Show the tray icon when I sign in",
        [nameof(LanguageLabel)] = "Interface language:",
        [nameof(LanguageHint)] = "Takes effect immediately.",
        [nameof(SteamNotFound)] = "Steam not found.",
        [nameof(SteamApplyRestarts)] = "Applying restarts Steam.",
        [nameof(SteamCloseConfirm)] = "Steam has to close to change this. Close Steam now and reopen it afterwards?",
        [nameof(Applying)] = "Applying…",
        [nameof(SteamDidNotClose)] = "Steam did not close, so nothing was changed.",
        [nameof(SteamSettingNotFound)] = "Steam's Switch controller setting was not found.",
        [nameof(SteamOn)] = "Steam Input for Switch controllers is on.",
        [nameof(SteamOff)] = "Steam will leave Switch controllers alone.",
        [nameof(SomethingWentWrong)] = "Something went wrong.",
        [nameof(PairJoyConHint)] = "Turn on automatic Joy-Con pairing in Settings so it pairs with a Joy-Con of the other side.",
        [nameof(EngineNotRunning)] = "SSIM engine is not running",
        [nameof(NoEngineReply)] = "no reply from the engine",
        [nameof(EnginePipeGone)] = "engine disconnected",
        [nameof(TrayEngineOff)] = "Engine not running",
        [nameof(TrayNoControllers)] = "No controllers connected",
        [nameof(TrayIdentifyTip)] = "Click to identify (lights + buzz)",
        [nameof(TrayOpen)] = "Open Simple Switch Input Manager",
        [nameof(TrayQuit)] = "Quit tray icon",
        [nameof(TooltipNoControllers)] = "SSIM: no controllers",
        [nameof(TooltipEngineOff)] = "SSIM: engine not running",
        [nameof(TooltipPrefix)] = "SSIM: ",
        [nameof(TooltipListSeparator)] = ", ",
        [nameof(TooltipPlayerFmt)] = "P{0} {1}%",
        [nameof(NotifyConnectedFmt)] = "Player {0} connected",
        [nameof(NotifyBatteryLowFmt)] = "Player {0} battery low",
        [nameof(NotifyBatteryAtFmt)] = "{0} is at {1}%",
        [nameof(NotifyDisconnectedFmt)] = "Player {0} disconnected",
        [nameof(ModeDirectInput)] = "DirectInput",
        [nameof(ModeXInput)] = "XInput (Xbox)",
        [nameof(ModeDualSense)] = "DualSense (PS5, gyro)",
        [nameof(TransportUsb)] = "USB",
        [nameof(TransportBluetooth)] = "Bluetooth",
        [nameof(TransportBtShort)] = "BT",
        [nameof(BatteryDash)] = "Battery —",
        [nameof(BatteryFmt)] = "Battery {0}%",
        [nameof(ChargingSuffix)] = ", charging",
        [nameof(PlayerFmt)] = "Player {0}",
        [nameof(NoPlayerSlot)] = "No player slot",
        [nameof(NotManaged)] = "Not managed",
        [nameof(EngineRunning)] = "Engine running",
        [nameof(EngineNotRunningLabel)] = "Engine not running — is the SSIM service installed?",
        [nameof(SummaryFmt)] = "P{0} {1} · {2}% · {3}",
    };

    private static readonly Dictionary<string, string> Zh = new()
    {
        [nameof(AppTitle)] = "Switch 手柄管理器（SSIM）",
        [nameof(TabControllers)] = "手柄",
        [nameof(TabSettings)] = "设置",
        [nameof(SelectedController)] = "选中的手柄",
        [nameof(NameLabel)] = "名称：",
        [nameof(PlayerLabel)] = "玩家：",
        [nameof(ShowsUpAs)] = "识别为：",
        [nameof(RumbleLabel)] = "震动：",
        [nameof(ColSlot)] = "玩家",
        [nameof(ColController)] = "手柄",
        [nameof(ColConn)] = "连接",
        [nameof(ColBattery)] = "电量",
        [nameof(ColMode)] = "模式",
        [nameof(NoControllers)] = "没有手柄。按一下已配对手柄上的任意按键、长按同步键配对，或用 USB 线连接。",
        [nameof(UnmanagedHint)] = "SSIM 未管理此手柄，Windows 和游戏将按原样识别它。启用后即可拥有玩家灯、震动和自选模式。",
        [nameof(RestartNeeded)] = "需要重启 SSIM 引擎，此更改才会生效。",
        [nameof(BtnIdentify)] = "识别",
        [nameof(BtnRecenter)] = "重新校准",
        [nameof(BtnDisconnect)] = "断开连接",
        [nameof(BtnRelease)] = "停止管理",
        [nameof(BtnSplit)] = "分离",
        [nameof(BtnPair)] = "配对",
        [nameof(BtnEnable)] = "启用",
        [nameof(BtnSimpleMode)] = "简单模式",
        [nameof(BtnFullMode)] = "完整模式",
        [nameof(BtnClose)] = "关闭",
        [nameof(BtnRestartEngine)] = "重启引擎",
        [nameof(BtnApply)] = "应用",
        [nameof(TipIdentify)] = "让手柄闪灯并震动一下，便于确认是哪一只",
        [nameof(TipRecenter)] = "先松开两个摇杆再点击：当前摇杆位置将作为中心（直到手柄重新连接）",
        [nameof(TipDisconnect)] = "断开此手柄的蓝牙连接（单只 Joy-Con 会连同另一只一起断开）；之后按手柄上的任意按键即可重新连接",
        [nameof(TipRelease)] = "停止管理这个 Switch 1 手柄，把它交还给 Windows",
        [nameof(TipSplit)] = "把这对 Joy-Con 当作两只独立的横握手柄使用",
        [nameof(TipPair)] = "与另一侧的 Joy-Con 组合成一个手柄",
        [nameof(TipEnable)] = "让 SSIM 管理它：玩家灯、震动、体感以及你选择的模式",
        [nameof(TipSimpleMode)] = "修复被其他程序设置成完整模式的手柄（joy.cpl 中所有按键灯常亮）",
        [nameof(TipFullMode)] = "Steam 和 SDL 模拟器用于陀螺仪的模式",
        [nameof(GrpNewControllers)] = "新手柄",
        [nameof(GrpButtons)] = "按键",
        [nameof(GrpBluetooth)] = "蓝牙",
        [nameof(GrpJoyCons)] = "Joy-Con",
        [nameof(GrpMotionRumble)] = "体感与震动",
        [nameof(GrpSteam)] = "Steam",
        [nameof(GrpStartup)] = "开机启动",
        [nameof(GrpLanguage)] = "界面语言",
        [nameof(ChkSwapFaceButtons)] = "交换 A/B 和 X/Y",
        [nameof(SwapFaceButtonsHint)] = "关：按位置对应，任天堂 B = Xbox A。开：按标签对应，任天堂 A = Xbox A。适用于所有手柄。",
        [nameof(ChkBluetooth)] = "通过蓝牙连接 Switch 2 手柄",
        [nameof(ChkPairBluetooth)] = "将手柄配对到此电脑（按任意按键即可重新连接）",
        [nameof(PairBluetoothHint)] = "配对可能会替换手柄与 Switch 主机的配对信息。在主机上插一次即可重新配对回去。",
        [nameof(ChkCombineJoyCons)] = "自动将左、右 Joy-Con 组合成一个手柄",
        [nameof(CombineJoyConsHint)] = "单个 Joy-Con 可横握使用。使用“手柄”页的 分离/配对 可更改某一组。",
        [nameof(ChkDsu)] = "模拟器体感服务器（DSU），端口",
        [nameof(RumbleSafetyBefore)] = "游戏遗留的持续震动在",
        [nameof(RumbleSafetyAfter)] = "秒后停止（0 = 从不）",
        [nameof(ChkSteam)] = "允许 Steam Input 接管 Switch 手柄",
        [nameof(ChkAutostart)] = "登录 Windows 时显示托盘图标",
        [nameof(LanguageLabel)] = "界面语言：",
        [nameof(LanguageHint)] = "立即生效。",
        [nameof(SteamNotFound)] = "未找到 Steam。",
        [nameof(SteamApplyRestarts)] = "应用后会重启 Steam。",
        [nameof(SteamCloseConfirm)] = "更改此设置需要关闭 Steam。现在关闭 Steam，稍后再重新打开？",
        [nameof(Applying)] = "正在应用…",
        [nameof(SteamDidNotClose)] = "Steam 没有关闭，未做任何更改。",
        [nameof(SteamSettingNotFound)] = "未找到 Steam 的 Switch 手柄设置。",
        [nameof(SteamOn)] = "已开启 Steam Input 对 Switch 手柄的支持。",
        [nameof(SteamOff)] = "Steam 将不再接管 Switch 手柄。",
        [nameof(SomethingWentWrong)] = "出错了。",
        [nameof(PairJoyConHint)] = "请在“设置”中开启自动组合 Joy-Con，它才能与另一侧的 Joy-Con 配对。",
        [nameof(EngineNotRunning)] = "SSIM 引擎未运行",
        [nameof(NoEngineReply)] = "引擎没有响应",
        [nameof(EnginePipeGone)] = "与引擎的连接已断开",
        [nameof(TrayEngineOff)] = "引擎未运行",
        [nameof(TrayNoControllers)] = "没有已连接的手柄",
        [nameof(TrayIdentifyTip)] = "点击识别（闪灯 + 震动）",
        [nameof(TrayOpen)] = "打开 Switch 手柄管理器",
        [nameof(TrayQuit)] = "退出托盘程序",
        [nameof(TooltipNoControllers)] = "SSIM：没有手柄",
        [nameof(TooltipEngineOff)] = "SSIM：引擎未运行",
        [nameof(TooltipPrefix)] = "SSIM：",
        [nameof(TooltipListSeparator)] = "，",
        [nameof(TooltipPlayerFmt)] = "玩家{0} {1}%",
        [nameof(NotifyConnectedFmt)] = "玩家 {0} 已连接",
        [nameof(NotifyBatteryLowFmt)] = "玩家 {0} 电量低",
        [nameof(NotifyBatteryAtFmt)] = "{0} 电量 {1}%",
        [nameof(NotifyDisconnectedFmt)] = "玩家 {0} 已断开连接",
        [nameof(ModeDirectInput)] = "DirectInput",
        [nameof(ModeXInput)] = "XInput（Xbox）",
        [nameof(ModeDualSense)] = "DualSense（PS5，带陀螺仪）",
        [nameof(TransportUsb)] = "USB",
        [nameof(TransportBluetooth)] = "蓝牙",
        [nameof(TransportBtShort)] = "蓝牙",
        [nameof(BatteryDash)] = "电量 —",
        [nameof(BatteryFmt)] = "电量 {0}%",
        [nameof(ChargingSuffix)] = "，充电中",
        [nameof(PlayerFmt)] = "玩家 {0}",
        [nameof(NoPlayerSlot)] = "无玩家位",
        [nameof(NotManaged)] = "未管理",
        [nameof(EngineRunning)] = "引擎运行中",
        [nameof(EngineNotRunningLabel)] = "引擎未运行 —— SSIM 服务是否已安装？",
        [nameof(SummaryFmt)] = "玩家{0} {1} · {2}% · {3}",
    };
}
