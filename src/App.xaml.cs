using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;
namespace VoicemeeterOSD;

public partial class App : System.Windows.Application
{
    System.Drawing.Icon? brandIcon;Mutex? mutex; System.Windows.Forms.NotifyIcon? tray; readonly DispatcherTimer timer = new(); readonly ConfigurationManager storage = new(); Config config = new(); readonly StateTracker tracker = new(); IRemoteApi? remote; DateTime retry; SettingsWindow? settings; OsdManager osd = null!; public string Connection { get; private set; } = ""; public int Edition => remote?.Edition ?? 3;
    protected override void OnStartup(StartupEventArgs e) { if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19045)) { System.Windows.MessageBox.Show("VoicemeeterOSD requires Windows 10 22H2 (build 19045) or Windows 11, x64.", "VoicemeeterOSD"); Shutdown(1); return; } DispatcherUnhandledException += (_, args) => { File.AppendAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "error.log"), args.Exception.ToString()); }; bool isolated=e.Args.Contains("--smoke")||e.Args.Contains("--visual-test");if(!isolated){mutex = new(true, "Local\\VoicemeeterOSD.Singleton", out bool first); if (!first) { Shutdown(e.Args.Contains("--lifecycle-test")?2:0); return; }} config = storage.Load(); osd = new(() => config); tray = new() { Icon = brandIcon=AppBrand.TrayIcon(), Visible = true, Text = "Voicemeeter OSD" }; BuildMenu(); tray.DoubleClick += (_, _) => Settings(); timer.Interval = TimeSpan.FromMilliseconds(config.PollMs); timer.Tick += (_, _) => Poll(); if (!e.Args.Contains("--smoke") && !e.Args.Contains("--visual-test")) timer.Start(); SystemEvents.PowerModeChanged += Power; SystemEvents.DisplaySettingsChanged += Displays; if (e.Args.Contains("--visual-test")) { Dispatcher.BeginInvoke(() => { try { VisualChecks.Run(); Shutdown(); } catch (Exception ex) { ApiDiagnostics.Write("VisualTestFailed", detail: ex.ToString()); Shutdown(1); } }); } else if (e.Args.Contains("--lifecycle-test")) { timer.Stop(); Dispatcher.BeginInvoke(() => { Poll(); Disconnect(); retry = DateTime.MinValue; Poll(); Shutdown(); }); } else if (e.Args.Contains("--smoke")) { Dispatcher.BeginInvoke(Smoke); } else if (!config.StartMinimized) Dispatcher.BeginInvoke(Settings); }
    public string L(string ru, string en) => config.Language == "en-US" ? en : ru;
    void BuildMenu() { var menu = new System.Windows.Forms.ContextMenuStrip(); menu.Items.Add(L("Настройки", "Settings"), null, (_, _) => Settings()); menu.Items.Add(L("Включить / отключить OSD", "Toggle OSD"), null, (_, _) => { config.Enabled = !config.Enabled; Apply(config); }); menu.Items.Add(L("Тест OSD", "Test OSD"), null, (_, _) => Test()); menu.Items.Add(L("Переподключиться", "Reconnect"), null, (_, _) => Disconnect()); menu.Items.Add(L("О программе", "About"), null, (_, _) => UiMessage.Show(settings,"Voicemeeter OSD",BuildInformation.AboutText,config.Language!="en-US")); menu.Items.Add(L("Выход", "Exit"), null, (_, _) => Shutdown()); tray!.ContextMenuStrip?.Dispose(); tray.ContextMenuStrip = menu; }
    public void Apply(Config next) { next.Validate(); storage.Save(next); config = next; timer.Interval = TimeSpan.FromMilliseconds(config.PollMs); tracker.Reset(); needSnapshot = true; osd.Clear(); using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"); if (config.AutoStart) key.SetValue("VoicemeeterOSD", '"' + Environment.ProcessPath + '"'); else key.DeleteValue("VoicemeeterOSD", false); BuildMenu(); }
    public void PreviewAppearance(Config draft){config.Background=draft.Background;config.DurationMs=draft.DurationMs;config.FadeInMs=draft.FadeInMs;config.FadeOutMs=draft.FadeOutMs;config.Margin=draft.Margin;config.Position=draft.Position;config.GainDisplay=draft.GainDisplay;config.BalancedBlend=draft.BalancedBlend;RefreshAccent(draft);}
    public void RefreshGainDisplay(GainDisplayMode mode){config.GainDisplay=mode;osd.RefreshAppearance();}
    public void RefreshAccent(Config draft){config.Accent=draft.Accent;config.Visual=System.Text.Json.JsonSerializer.Deserialize<VisualOptions>(System.Text.Json.JsonSerializer.Serialize(draft.Visual));osd.RefreshAppearance();}
    public void Test() => osd.Show(new(new Rule("Bus[0].Gain", L("Громкость наушников · A1", "Headphones · A1")), -24, "A1"));
    void Settings() { if (settings != null) { settings.Activate(); return; } settings = new(this, config); var opened=settings;settings.Closed += (_, _) => {if(ReferenceEquals(settings,opened))settings=null;}; settings.Show(); }
    public string KnownChannelLabel(string parameter)=>tracker.KnownLabel(parameter.Split((char)46)[0]);
    public void ReplaceSettingsWindow(SettingsWindow oldWindow,SettingsWindow replacement){if(ReferenceEquals(settings,oldWindow))settings=replacement;replacement.Closed+=(_,_)=>{if(ReferenceEquals(settings,replacement))settings=null;};}
    void Disconnect() { serverAvailable = false; tracker.Reset(); needSnapshot = true; retry = DateTime.UtcNow.AddSeconds(3); Connection = L("Нет подключения; повтор через 3 с", "Disconnected; retry in 3 s"); settings?.UpdateStatus(); }
    bool stopping, serverAvailable, loginFailed;
    void Poll()
    {
        if (stopping || loginFailed || DateTime.UtcNow < retry) return;
        try
        {
            if (remote == null)
            {
                try { remote = new Remote(); }
                catch (Exception ex) { loginFailed = true; Connection = L("Не удалось подключиться к Voicemeeter. Проверьте установку.","Could not connect to Voicemeeter. Check its installation."); settings?.UpdateStatus(); ApiDiagnostics.Write("InitializationFailed", detail: ex.Message); return; }
            }
            int dirty = remote.Dirty();
            if (dirty < 0) { if (serverAvailable) ApiDiagnostics.Write("ServerUnavailable", dirty); serverAvailable = false; Disconnect(); return; }
            if (!serverAvailable)
            {
                if (remote is Remote real) real.RefreshInformation();
                serverAvailable = true; tracker.Reset(); needSnapshot = true;
                Connection = $"{remote.Edition switch { 1 => "Standard", 2 => "Banana", 3 => "Potato", _ => "Voicemeeter" }} {remote.Version}";
                settings?.UpdateStatus(); ApiDiagnostics.Write("ServerAvailable", dirty);
            }
            if (dirty > 0 || needSnapshot) { var changes = tracker.Update(config.Rules, remote); needSnapshot = false; if (config.Enabled) foreach (var change in changes) osd.Show(change); }
        }
        catch (Exception ex) { ApiDiagnostics.Write("PollError", detail: ex.Message); serverAvailable = false; Disconnect(); }
    }
    void Smoke() { timer.Stop(); try { var r = new Rule("Bus[0].Gain", "Smoke"); osd.Show(new(r, -20, "A1")); osd.Show(new(r, -19, "A1")); int count = Windows.OfType<OsdWindow>().Count(); if (count != 1) throw new Exception("Coalescing failed: " + count); var w = Windows.OfType<OsdWindow>().Single(); var h = new System.Windows.Interop.WindowInteropHelper(w).Handle; long style = SmokeStyle(h, -20).ToInt64(); if ((style & 0x080000A0) != 0x080000A0) throw new Exception("Window styles failed"); File.WriteAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "smoke-result.txt"), "PASS window creation, coalescing, NOACTIVATE, TOOLWINDOW, TRANSPARENT\n"); var end = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(config.DurationMs + config.FadeOutMs + 300) }; end.Tick += (_, _) => { end.Stop(); File.AppendAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "smoke-result.txt"), Windows.OfType<OsdWindow>().Any() ? "FAIL expiry" : "PASS expiry"); Shutdown(); }; end.Start(); } catch (Exception ex) { File.WriteAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "smoke-result.txt"), ex.ToString()); Shutdown(1); } }
    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr SmokeStyle(IntPtr h, int n);
    bool needSnapshot = true;
    void Power(object sender, PowerModeChangedEventArgs e) => Dispatcher.BeginInvoke(() => { Disconnect(); needSnapshot = true; }); void Displays(object? sender, EventArgs e) => Dispatcher.BeginInvoke(() => osd.Clear());
    protected override void OnSessionEnding(SessionEndingCancelEventArgs e) { stopping = true; timer.Stop(); ApiDiagnostics.Write("PollingStopped", detail: "SessionEnding"); remote?.Dispose(); base.OnSessionEnding(e); }
    protected override void OnExit(ExitEventArgs e) { stopping = true; timer.Stop(); ApiDiagnostics.Write("PollingStopped"); SystemEvents.PowerModeChanged -= Power; SystemEvents.DisplaySettingsChanged -= Displays; try { osd?.Clear(); } finally { try { remote?.Dispose(); } finally { tray?.Dispose();brandIcon?.Dispose(); mutex?.Dispose(); base.OnExit(e); } } }
}
