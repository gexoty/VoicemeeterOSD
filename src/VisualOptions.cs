namespace VoicemeeterOSD;

public enum OsdStyle { FluentCompact, DynamicPill, UltraMinimal, VerticalHud, BorderlessHud }
public class VisualOptions
{
    public OsdStyle Style { get; set; } = OsdStyle.FluentCompact; public bool ShowTitle { get; set; } = true; public bool ShowTechnical { get; set; } = false; public bool ShowIcon { get; set; } = true; public bool ShowValue { get; set; } = true; public bool ShowBar { get; set; } = true; public bool ShowMuteText { get; set; } = true; public bool ShowBackground { get; set; } = true; public bool ShowBorder { get; set; } = true; public bool ShowShadow { get; set; } = false;
    public double BackgroundOpacity { get; set; } = .96; public double ContentOpacity { get; set; } = 1; public double Padding { get; set; } = 12; public double IconSize { get; set; } = 24; public double FontSize { get; set; } = 17; public double BarThickness { get; set; } = 3; public double MinWidth { get; set; } = 120; public double MaxWidth { get; set; } = 320; public double Radius { get; set; } = 12; public double Gap { get; set; } = 8; public bool HorizontalGroup { get; set; } = false; public bool LatestOnly { get; set; } = false; public Dictionary<OsdStyle,string> AccentOverrides {get;set;}=[];public string ActiveColor { get; set; } = ""; public string MutedColor { get; set; } = "#EF8585";
    public void Validate() { if(!string.IsNullOrWhiteSpace(ActiveColor))ActiveColor=AccentColors.Normalize(ActiveColor);MutedColor=AccentColors.Normalize(MutedColor);foreach(var key in AccentOverrides.Keys.ToArray())if(!string.IsNullOrWhiteSpace(AccentOverrides[key]))AccentOverrides[key]=AccentColors.Normalize(AccentOverrides[key]); if(!Enum.IsDefined(Style))Style=OsdStyle.FluentCompact; BackgroundOpacity = Math.Clamp(BackgroundOpacity, 0, 1); ContentOpacity = Math.Clamp(ContentOpacity, .1, 1); Padding = Math.Clamp(Padding, 0, 40); IconSize = Math.Clamp(IconSize, 12, 64); FontSize = Math.Clamp(FontSize, 10, 40); BarThickness = Math.Clamp(BarThickness, 1, 16); MinWidth = Math.Clamp(MinWidth, 60, 600); MaxWidth = Math.Clamp(MaxWidth, MinWidth, 900); Radius = Math.Clamp(Radius, 0, 100); Gap = Math.Clamp(Gap, 0, 60); }
    public static VisualOptions Defaults(OsdStyle style) => style switch
    {
        OsdStyle.DynamicPill => new() { Style = style, Radius = 48, Padding = 10, ShowTitle = false, MinWidth = 180, MaxWidth = 320 },
        OsdStyle.UltraMinimal => new() { Style = style, Padding = 8, ShowTitle = false, ShowBar = false, ShowMuteText = false, MinWidth = 64, MaxWidth = 180, IconSize = 20 },
        OsdStyle.VerticalHud => new() { Style = style, ShowTitle = false, MinWidth = 70, MaxWidth = 120, Padding = 12 },
        OsdStyle.BorderlessHud => new() { Style = style, ShowTitle = false, ShowBackground = false, ShowBorder = false, ShowShadow = true, Padding = 8, MinWidth = 140, MaxWidth = 280 },
        _ => new()
    };
}


