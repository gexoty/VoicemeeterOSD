using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace VoicemeeterOSD;

public static class VisualChecks
{
    public static void Run() { VolumeModelChecks.Run();UiAcceptanceChecks.Run();InteractionChecks.Run();AutosaveChecks.Run();AccentChecks.Run();UiChecks.Run();foreach (int dpi in new[] { 96, 144, 192 }) { var grid = new Grid { Background = OsdWindow.Brush("#303640"), Margin = new Thickness(10) }; for (int i = 0; i < 5; i++) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) }); for (int row = 0; row < 5; row++) grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(240) }); foreach (var style in Enum.GetValues<OsdStyle>()) { int col = (int)style; var label = new TextBlock { Text = style.ToString(), Foreground = Brushes.White, Margin = new Thickness(8) }; Grid.SetColumn(label, col); grid.Children.Add(label); int row = 1; foreach (var change in new[] { new Change(new Rule("Bus[0].Gain", "Очень длинное название наушников для проверки обрезки") { Icon = "Headphones" }, -60, "A1"), new Change(new Rule("Bus[0].Gain", "Headphones"), 12, "A1"), new Change(new Rule("Strip[1].Mute", "Microphone") { Icon = "Microphone" }, 1, "Mic"), new Change(new Rule("Strip[1].Mute", "Microphone") { Icon = "Microphone" }, 0, "Mic") }) { var c = new Config { Visual = VisualOptions.Defaults(style) }; c.Visual.MaxWidth = 230; var view = new OsdView { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(5) }; view.Update(change, c); view.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));if(view.DesiredSize.Width>246||view.DesiredSize.Height>(style==OsdStyle.VerticalHud?280:170))throw new Exception($"Unexpected template size: {style} {view.DesiredSize}");Grid.SetColumn(view, col); Grid.SetRow(view, row++); grid.Children.Add(view); } } grid.Measure(new Size(1270, 1220)); grid.Arrange(new Rect(0, 0, 1270, 1220)); grid.UpdateLayout(); var bitmap = new RenderTargetBitmap((int)(1270 * dpi / 96d), (int)(1220 * dpi / 96d), dpi, dpi, PixelFormats.Pbgra32); bitmap.Render(grid); var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap)); using var file = File.Create(Path.Combine(AppContext.BaseDirectory, $"visual-{dpi}.png")); encoder.Save(file); } }
}








