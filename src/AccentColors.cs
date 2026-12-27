using System.Globalization;
namespace VoicemeeterOSD;
public static class AccentColors {
 public static string Normalize(string value){string hex=value.Trim().TrimStart('#');if(hex.Length==3)hex=string.Concat(hex.Select(c=>new string(c,2)));if(hex.Length is not(6 or 8)||!uint.TryParse(hex,NumberStyles.HexNumber,CultureInfo.InvariantCulture,out _))throw new FormatException("Use RGB, #RRGGBB or #AARRGGBB");return "#"+hex.ToUpperInvariant();}
 public static string Resolve(Config c,Rule rule,OsdStyle style,bool muted=false){if(muted)return Normalize(c.Visual?.MutedColor??"#EF8585");if(!string.IsNullOrWhiteSpace(rule.Color))return Normalize(rule.Color);var v=c.Visual;if(v!=null){if(v.AccentOverrides.TryGetValue(style,out var color)&&!string.IsNullOrWhiteSpace(color))return Normalize(color);if(style==v.Style&&!string.IsNullOrWhiteSpace(v.ActiveColor))return Normalize(v.ActiveColor);}return Normalize(c.Accent);}
 public static void MigrateLegacy(Config c){foreach(var r in c.Rules)if(r.Color=="#39B8EF")r.Color="";if(c.Visual?.ActiveColor=="#65C5EF")c.Visual.ActiveColor="";}
}
