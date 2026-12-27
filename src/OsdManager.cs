using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using Forms = System.Windows.Forms;
namespace VoicemeeterOSD;

public sealed class OsdManager(Func<Config> config)
{
    readonly Dictionary<string, OsdWindow> active = [];
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT p); [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow(); [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [StructLayout(LayoutKind.Sequential)] struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }
    public void RefreshAppearance(){foreach(var w in active.Values.ToArray())w.RefreshAppearance(config());}
    public void Clear() { foreach (var w in active.Values.ToArray()) w.Close(); active.Clear(); }
    public void Show(Change change)
    {
        var c = config(); if (c.Visual?.LatestOnly == true) foreach (var old in active.Where(x => !x.Key.EndsWith(change.Rule.Parameter)).Select(x => x.Value).ToArray()) old.Close(); IEnumerable<Forms.Screen> screens = Forms.Screen.AllScreens; switch (c.DisplayMode) { case DisplayMode.Primary: screens = screens.Where(s => s.Primary); break; case DisplayMode.Selected: screens = screens.Where(s => c.Monitors.Any(m => m.Device == s.DeviceName && m.Selected)); break; case DisplayMode.Cursor: GetCursorPos(out var p); screens = [Forms.Screen.FromPoint(new System.Drawing.Point(p.X, p.Y))]; break; case DisplayMode.ActiveWindow: GetWindowRect(GetForegroundWindow(), out var r); screens = [Forms.Screen.FromRectangle(new System.Drawing.Rectangle(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top))]; break; }
        foreach (var screen in screens) { string key = screen.DeviceName + change.Rule.Parameter; if (!active.TryGetValue(key, out var w)) { w = new OsdWindow(c, screen, c.Monitors.FirstOrDefault(m => m.Device == screen.DeviceName)?.Position ?? c.Position); active[key] = w; w.Closed += (_, _) => { if (active.GetValueOrDefault(key) == w) active.Remove(key); Reflow(screen.DeviceName); }; w.LayoutRequested += () => Reflow(screen.DeviceName); w.Show(); } w.Update(change, c); Reflow(screen.DeviceName); }
    }
    bool layingOut;
    void Reflow(string device) { if (layingOut) return; layingOut = true; try { var c = config(); var screen = Forms.Screen.AllScreens.FirstOrDefault(s => s.DeviceName == device); if (screen == null) return; double x = 0, y = 0, line = 0; var v = c.Visual ?? new();var positions=new List<(OsdWindow Window,double X,double Y,double Width)>(); foreach (var w in active.Where(p => p.Key.StartsWith(device)).Select(p => p.Value).ToArray()) { var size = w.PhysicalSize; if (v.HorizontalGroup) { if (x + size.Width > screen.WorkingArea.Width - 2 * c.Margin) { x = 0; y += line + v.Gap; line = 0; } if (y + size.Height > screen.WorkingArea.Height - 2 * c.Margin) { w.Close(); continue; } positions.Add((w,x,y,size.Width)); x += size.Width + v.Gap; line = Math.Max(line, size.Height); } else { if (y + size.Height > screen.WorkingArea.Height - 2 * c.Margin) { y = 0; x += line + v.Gap; line = 0; } if (x + size.Width > screen.WorkingArea.Width - 2 * c.Margin) { w.Close(); continue; } positions.Add((w,x,y,size.Width)); y += size.Height + v.Gap; line = Math.Max(line, size.Width); } }double groupWidth=positions.Count==0?0:positions.Max(p=>p.X+p.Width);foreach(var item in positions)item.Window.PlaceAt(item.X,item.Y,groupWidth); } finally { layingOut = false; } }
}
public class OsdWindow : Window
{
    readonly DispatcherTimer timer = new(); readonly DispatcherTimer moveTimer = new() { Interval = TimeSpan.FromMilliseconds(16) }; bool placed; readonly Forms.Screen screen; readonly Position position; readonly OsdView view = new(); Config config; int slot; public event Action? LayoutRequested;
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetStyle(IntPtr h, int n); [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern IntPtr SetStyle(IntPtr h, int n, IntPtr v); [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int width, int height, uint flags);
    public OsdWindow(Config c, Forms.Screen screen, Position position) { this.screen = screen; this.position = position; config = c; SizeToContent = SizeToContent.WidthAndHeight; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; Topmost = true; ShowActivated = false; ShowInTaskbar = false; ResizeMode = ResizeMode.NoResize; Focusable = false; Content = view; SourceInitialized += (_, _) => { var h = new System.Windows.Interop.WindowInteropHelper(this).Handle; SetStyle(h, -20, new IntPtr(GetStyle(h, -20).ToInt64() | 0x08000000 | 0x80 | 0x20)); }; timer.Tick += (_, _) => { timer.Stop(); var fade = new DoubleAnimation(0, TimeSpan.FromMilliseconds(config.FadeOutMs)); fade.Completed += (_, _) => Close(); BeginAnimation(OpacityProperty, fade); }; DpiChanged += (_, _) => LayoutRequested?.Invoke(); Closed += (_, _) => { timer.Stop(); moveTimer.Stop(); }; }
    public static Brush Brush(string text) { try { return (Brush)new BrushConverter().ConvertFromString(text)!; } catch { return Brushes.DodgerBlue; } }
    Change? lastChange;public void RefreshAppearance(Config c){config=c;if(lastChange!=null)view.Update(lastChange,c);LayoutRequested?.Invoke();}public void Update(Change change, Config c) {lastChange=change; config = c; bool first = view.Content == null; view.Update(change, c); BeginAnimation(OpacityProperty, null); Opacity = 1; timer.Stop(); timer.Interval = TimeSpan.FromMilliseconds(c.DurationMs); timer.Start(); if (first) BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(c.FadeInMs))); UpdateLayout(); LayoutRequested?.Invoke(); }
    public Size PhysicalSize { get { view.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); var dpi = VisualTreeHelper.GetDpi(this); return new Size(Math.Ceiling(view.DesiredSize.Width * dpi.DpiScaleX), Math.Ceiling(view.DesiredSize.Height * dpi.DpiScaleY)); } }
    public void Place(int index) { slot = index; PlaceAt(0, 0); }
    public void PlaceAt(double offsetX, double offsetY,double groupWidth=0) { var area = screen.WorkingArea; var size = PhysicalSize; int width = (int)Math.Min(size.Width, area.Width), height = (int)Math.Min(size.Height, area.Height), margin = config.Margin; bool left = position is Position.BottomLeft or Position.TopLeft; bool center = position is Position.BottomCenter or Position.TopCenter; bool top = position is Position.TopLeft or Position.TopRight or Position.TopCenter; int x = center ? area.Left + (area.Width - (int)(groupWidth>0?groupWidth:width)) / 2 + (int)offsetX : left ? area.Left + margin + (int)offsetX : area.Right - width - margin - (int)offsetX; int y = top ? area.Top + margin + (int)offsetY : area.Bottom - margin - height - (int)offsetY; x = Math.Clamp(x, area.Left, Math.Max(area.Left, area.Right - width)); y = Math.Clamp(y, area.Top, Math.Max(area.Top, area.Bottom - height)); Move(x, y, width, height); }
    [StructLayout(LayoutKind.Sequential)] struct WindowRect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out WindowRect rect);
    (int X,int Y,int Width,int Height)? moveTarget;EventHandler? moveTick;
    void Move(int x, int y, int width, int height) {if(moveTarget==(x,y,width,height))return;moveTarget=(x,y,width,height); var h = new System.Windows.Interop.WindowInteropHelper(this).Handle; moveTimer.Stop(); if (moveTick != null) moveTimer.Tick -= moveTick; if (!placed || !GetWindowRect(h, out var old)) { SetWindowPos(h, new IntPtr(-1), x, y, width, height, 0x10 | 0x40); placed = true; return; } if (old.Left == x && old.Top == y) { SetWindowPos(h, new IntPtr(-1), x, y, width, height, 0x10 | 0x40); return; } var watch = System.Diagnostics.Stopwatch.StartNew(); moveTick = (_, _) => { double t = Math.Min(1, watch.Elapsed.TotalMilliseconds / 150), ease = 1 - Math.Pow(1 - t, 3); SetWindowPos(h, new IntPtr(-1), (int)(old.Left + (x - old.Left) * ease), (int)(old.Top + (y - old.Top) * ease), width, height, 0x10 | 0x40); if (t >= 1) moveTimer.Stop(); }; moveTimer.Tick += moveTick; moveTimer.Start(); }
}




