using System.Text.Json;
namespace VoicemeeterOSD;

public enum DisplayMode { Primary, All, Selected, Cursor, ActiveWindow }
public enum Position { BottomRight, BottomLeft, TopRight, TopLeft, BottomCenter, TopCenter }
public class Rule:System.ComponentModel.INotifyPropertyChanged {
 public string Id {get;set;}=Guid.NewGuid().ToString("N");
 string parameter="Bus[0].Gain",title="",icon="Speaker",color="";bool enabled=true;OsdStyle? style;
 public string Parameter{get=>parameter;set=>Set(ref parameter,value);}public string Title{get=>title;set=>Set(ref title,value);}public string Icon{get=>icon;set=>Set(ref icon,value);}public string Color{get=>color;set=>Set(ref color,value);}public bool Enabled{get=>enabled;set=>Set(ref enabled,value);}public OsdStyle? Style{get=>style;set=>Set(ref style,value);}
 public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
 void Set<T>(ref T field,T value,[System.Runtime.CompilerServices.CallerMemberName]string? name=null){if(EqualityComparer<T>.Default.Equals(field,value))return;field=value;PropertyChanged?.Invoke(this,new(name));}
 public Rule(){}public Rule(string parameter,string title){this.parameter=parameter;this.title=title;}
}public class MonitorPreference { public string Device { get; set; } = ""; public bool Selected { get; set; } = true; public Position Position { get; set; } = Position.BottomRight; }
public class Config
{
    [System.Text.Json.Serialization.JsonConverter(typeof(BlendConverter))]public double BalancedBlend {get;set;}=.4;public GainDisplayMode GainDisplay {get;set;}=GainDisplayMode.Percent;public int ColorInheritanceVersion {get;set;}=1;public VisualOptions? Visual { get; set; }
    public bool Enabled { get; set; } = true; public bool StartMinimized { get; set; } = false; public bool AutoStart { get; set; } = false; public string Language { get; set; } = "ru-RU"; public string Theme { get; set; } = "System"; public int PollMs { get; set; } = 40; public double Width { get; set; } = 360; public double Opacity { get; set; } = .96; public string Background { get; set; } = "#191D24"; public string Accent { get; set; } = "#39B8EF"; public double Radius { get; set; } = 16; public int DurationMs { get; set; } = 1500; public int FadeInMs { get; set; } = 150; public int FadeOutMs { get; set; } = 220; public int Margin { get; set; } = 24; public Position Position { get; set; } = Position.BottomRight; public DisplayMode DisplayMode { get; set; } = DisplayMode.Primary; public List<MonitorPreference> Monitors { get; set; } = [];
    public System.Collections.ObjectModel.ObservableCollection<Rule> Rules { get; set; } = [new("Bus[0].Gain", "Громкость наушников · A1"), new("Bus[1].Mute", "Передача звука · A2"), new("Bus[5].Mute", "Виртуальный микрофон · B1"), new("Strip[1].Mute", "SoundPAD")];
    public void Validate() {BalancedBlend=VoicemeeterOSD.GainDisplay.ValidateBlend(BalancedBlend); Accent=AccentColors.Normalize(Accent);foreach(var rule in Rules??[])if(!string.IsNullOrWhiteSpace(rule.Color))rule.Color=AccentColors.Normalize(rule.Color); Visual ??= new VisualOptions { BackgroundOpacity = Opacity, Radius = Radius, MaxWidth = Width }; Visual.Validate(); PollMs = Math.Clamp(PollMs, 20, 1000); Width = Math.Clamp(Width, 240, 640); Opacity = Math.Clamp(Opacity, .2, 1); Radius = Math.Clamp(Radius, 0, 50); DurationMs = Math.Clamp(DurationMs, 200, 30000); FadeInMs = Math.Clamp(FadeInMs, 0, 2000); FadeOutMs = Math.Clamp(FadeOutMs, 0, 2000); Margin = Math.Clamp(Margin, 0, 300); Rules ??= []; Monitors ??= []; foreach (var r in Rules) { if (!System.Text.RegularExpressions.Regex.IsMatch(r.Parameter ?? "", @"^(Bus|Strip)\[[0-7]\]\.(Gain|Mute|Label)$")) throw new InvalidDataException("Invalid parameter"); } }
}
public class ConfigurationManager
{
    public ConfigurationManager(string? path=null){if(path!=null)Path=path;}
    public string Path { get; } = System.IO.Path.Combine(System.IO.File.Exists(System.IO.Path.Combine(AppContext.BaseDirectory, "portable.flag")) ? AppContext.BaseDirectory : System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VoicemeeterOSD"), "config.json");
    public Config Load() { try { var c = File.Exists(Path) ? JsonSerializer.Deserialize<Config>(File.ReadAllText(Path)) ?? new() : new(); if(File.Exists(Path)&&!File.ReadAllText(Path).Contains("ColorInheritanceVersion"))AccentColors.MigrateLegacy(c);c.Validate(); return c; } catch { try { if (File.Exists(Path)) File.Copy(Path, Path + ".invalid-" + DateTime.Now.ToString("yyyyMMddHHmmss"), true); } catch { } return new(); } }
    public void Save(Config c) { c.Validate(); Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!); File.WriteAllText(Path + ".tmp", JsonSerializer.Serialize(c, new JsonSerializerOptions { WriteIndented = true })); File.Move(Path + ".tmp", Path, true); }
}
public record Change(Rule Rule, float Value, string Label);
public sealed class StateTracker
{
    readonly Dictionary<string, (float Value, string Label)> previous = [];
    public string KnownLabel(string channel){foreach(var property in new[]{"Gain","Mute","Label"})if(previous.TryGetValue(channel+"."+property,out var state))return state.Label;return "";}
    public void Reset() => previous.Clear();
    public List<Change> Update(IEnumerable<Rule> rules, IRemoteApi api) { List<Change> changes = []; foreach (var r in rules.Where(r => r.Enabled)) { bool labelOnly = r.Parameter.EndsWith(".Label"); float value = 0; if (!labelOnly && !api.Read(r.Parameter, out value)) continue; string label = api.Label(r.Parameter.Split('.')[0]); if (previous.TryGetValue(r.Parameter, out var old) && (Math.Abs(old.Value - value) > .01f || old.Label != label)) changes.Add(new(r, value, label)); previous[r.Parameter] = (value, label); } return changes; }
}
public interface IRemoteApi : IDisposable { int Dirty(); bool Read(string parameter, out float value); string Label(string channel); int Edition { get; } string Version { get; } }
public sealed class TestRemote : IRemoteApi { public Dictionary<string, float> Values { get; } = []; public int Edition => 3; public string Version => "Test"; public bool Connected { get; set; } = true; public int Dirty() => Connected ? 1 : -2; public bool Read(string p, out float v) => Values.TryGetValue(p, out v); public string Label(string c) => c; public void Dispose() { } }











