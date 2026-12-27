using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
namespace VoicemeeterOSD;

public sealed class OsdPresentation
{
    public Geometry? DeviceGeometry {get;init;}public Visibility GlyphVisibility {get;init;}public Visibility VectorVisibility {get;init;}public string Title { get; init; } = ""; public string Technical { get; init; } = ""; public string Value { get; init; } = ""; public string Icon { get; init; } = ""; public Brush Accent { get; init; } = Brushes.SkyBlue; public double Gain { get; init; }
    public double ValueMinWidth {get;init;}public double FontSize { get; init; }
    public double IconSize { get; init; }
    public double TextWidth { get; init; }
    public double BarThickness { get; init; }
    public Visibility MicSlashVisibility { get; init; }
    public Visibility TitleVisibility { get; init; }
    public Visibility TechnicalVisibility { get; init; }
    public Visibility ValueVisibility { get; init; }
    public Visibility IconVisibility { get; init; }
    public Visibility BarVisibility { get; init; }
    public static OsdPresentation From(Change change, Config c, VisualOptions v, OsdStyle style)
    {
        bool mute = change.Rule.Parameter.EndsWith("Mute"), label = change.Rule.Parameter.EndsWith("Label"), off = mute && change.Value > 0; bool mic = change.Rule.Icon == "Microphone"; Visibility Visible(bool b) => b ? Visibility.Visible : Visibility.Collapsed;
        string? routing=DeviceIcons.GeometryData(change.Rule.Icon);return new() {DeviceGeometry=routing==null?null:Geometry.Parse(routing),GlyphVisibility=Visible(routing==null),VectorVisibility=Visible(routing!=null), Title = string.IsNullOrWhiteSpace(change.Rule.Title) ? change.Label : change.Rule.Title, Technical = change.Rule.Parameter, Value = label ? change.Label : mute ? (c.Language == "en-US" ? (off ? "Muted" : "Unmuted") : (off ? "Отключён" : "Включён")) : GainDisplay.Format(change.Value,c.GainDisplay,c.BalancedBlend), MicSlashVisibility = Visible(mic && off), Icon = DeviceIcons.Glyph(change.Rule.Icon,off), Accent = OsdWindow.Brush(!mute&&!label&&GainDisplay.IsBoost(change.Value)?GainDisplay.BoostColor:AccentColors.Resolve(c,change.Rule,style,off)), ValueMinWidth=(!mute&&!label)?Math.Min(Math.Max(30,v.MaxWidth-2*v.Padding-(style==OsdStyle.VerticalHud?0:v.IconSize+16)),v.FontSize*(c.GainDisplay==GainDisplayMode.Decibels?5.8:4.6)):0, Gain = change.Value, FontSize = v.FontSize, IconSize = v.IconSize, TextWidth = Math.Max(30, v.MaxWidth - 2 * v.Padding - (style==OsdStyle.VerticalHud?0:v.IconSize+16)), BarThickness = v.BarThickness, TitleVisibility = Visible(v.ShowTitle), TechnicalVisibility = Visible(v.ShowTechnical), ValueVisibility = Visible(mute ? v.ShowMuteText : v.ShowValue), IconVisibility = Visible(v.ShowIcon), BarVisibility = Visible(!mute && !label && v.ShowBar) };
    }
}
public sealed class OsdView : ContentControl
{
    static readonly ResourceDictionary Templates = new() { Source = new Uri("/VoicemeeterOSD;component/OsdTemplates.xaml", UriKind.Relative) };
    string? layoutKey;ContentControl? liveBody;public void Update(Change change, Config c) { var v = c.Visual ?? new(); var style = change.Rule.Style ?? v.Style; var model = OsdPresentation.From(change, c, v, style);string key=System.Text.Json.JsonSerializer.Serialize(new{v,c.Background,c.GainDisplay,style,Kind=change.Rule.Parameter.Substring(change.Rule.Parameter.LastIndexOf((char)46)+1)});if(key==layoutKey&&liveBody!=null){liveBody.Content=model;return;}layoutKey=key; var body = new ContentControl { Content = model, ContentTemplate = (DataTemplate)Templates[style.ToString()], Margin = new Thickness(v.Padding), Opacity = v.ContentOpacity }; liveBody=body;var grid = new Grid { MinWidth = v.MinWidth, MaxWidth = v.MaxWidth }; grid.Children.Add(new Border { Background = OsdWindow.Brush(c.Background), Opacity = v.ShowBackground ? v.BackgroundOpacity : 0, CornerRadius = new CornerRadius(style == OsdStyle.DynamicPill ? 100 : v.Radius) }); grid.Children.Add(new Border { BorderBrush = new SolidColorBrush(Color.FromArgb(70, 200, 215, 230)), BorderThickness = new Thickness(v.ShowBorder ? 1 : 0), CornerRadius = new CornerRadius(style == OsdStyle.DynamicPill ? 100 : v.Radius) }); grid.Children.Add(body); if (v.ShowShadow) grid.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 8, ShadowDepth = 1, Opacity = .8 }; if (style == OsdStyle.DynamicPill) { body.Measure(new Size(v.MaxWidth, double.PositiveInfinity)); double radius = body.DesiredSize.Height / 2; foreach (var b in grid.Children.OfType<Border>()) b.CornerRadius = new CornerRadius(radius); } Content = new Border { Padding = new Thickness(v.ShowShadow ? 8 : 0), Child = grid }; }
}








