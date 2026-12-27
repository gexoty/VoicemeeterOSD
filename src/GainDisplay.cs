namespace VoicemeeterOSD;
public enum GainDisplayMode { Percent=0, Decibels=1, Balanced=2 }
public static class GainDisplay {
 public static double ValidateBlend(double blend)=>double.IsFinite(blend)?Math.Clamp(blend,0,1):.4;
 public static double Percent(double gain)=> (Math.Clamp(gain,-60,12)+60d)/60d*100d;
 public static double BalancedPercent(double gain,double blend=.4){gain=Math.Clamp(gain,-60,12);blend=ValidateBlend(blend);const double minimum=1d/64d;double perceptual=(Math.Pow(2,gain/10d)-minimum)/(1-minimum)*100d;return Percent(gain)*(1-blend)+perceptual*blend;}
 public static double DisplayPercent(double gain,GainDisplayMode mode,double blend=.4)=>mode==GainDisplayMode.Balanced?BalancedPercent(gain,blend):Percent(gain);
 public static bool IsBoost(float gain)=>gain>0;
 public static string Format(float gain,GainDisplayMode mode,double blend=.4)=>mode==GainDisplayMode.Decibels?$"{gain:+0.0;-0.0;0.0} dB":$"{Math.Round(DisplayPercent(gain,mode,blend),0,MidpointRounding.AwayFromZero):0}%"; public const string BoostColor="#F5A442";
}
public static class DeviceIcons {
 public static readonly string[] Names=["Speaker","Headphones","Microphone","AudioStream","AudioTransit","AudioRouting","VirtualCable","Mixer","SystemAudio"];
 public static string Glyph(string name,bool muted=false)=>name switch {"Microphone"=>"\uE720","Headphones"=>"\uE7F6","AudioTransit"=>"\uE8AB","AudioRouting"=>"\uE8EE",_=>muted?"\uE74F":"\uE767"};
 public static string Label(string name,bool ru)=>name switch {"Speaker"=>ru?"Динамики":"Speakers","Headphones"=>ru?"Наушники":"Headphones","Microphone"=>ru?"Микрофон":"Microphone","AudioStream"=>ru?"Аудиопоток":"Audio stream","AudioTransit"=>ru?"Транзит":"Transit","AudioRouting"=>ru?"Маршрутизация":"Routing","VirtualCable"=>ru?"Виртуальный кабель":"Virtual cable","Mixer"=>ru?"Микшер":"Mixer","SystemAudio"=>ru?"Системный звук":"System audio",_=>name};
 public static string GeometryData(string name)=>name switch {
 "Speaker"=>"M 5,2 L 19,2 L 19,22 L 5,22 Z M 13,7 A 1,1 0 1 1 11,7 A 1,1 0 1 1 13,7 M 16,15 A 4,4 0 1 1 8,15 A 4,4 0 1 1 16,15",
 "Headphones"=>"M 3,16 L 3,11 A 9,9 0 0 1 21,11 L 21,16 M 3,12 L 7,12 L 7,21 L 3,21 Z M 17,12 L 21,12 L 21,21 L 17,21 Z",
 "Microphone"=>"M 8,6 A 4,4 0 0 1 16,6 L 16,12 A 4,4 0 0 1 8,12 Z M 5,11 L 5,12 A 7,7 0 0 0 19,12 L 19,11 M 12,19 L 12,23 M 8,23 L 16,23",
 "AudioStream"=>"M 2,10 L 2,14 M 6,6 L 6,18 M 10,2 L 10,22 M 14,7 L 14,17 M 18,5 L 18,19 M 22,10 L 22,14",
 "AudioTransit"=>"M 3,6 L 21,6 M 8,1 L 3,6 L 8,11 M 3,18 L 21,18 M 16,13 L 21,18 L 16,23",
 "AudioRouting"=>"M 2,2 L 10,2 L 10,10 L 2,10 Z M 14,14 L 22,14 L 22,22 L 14,22 Z M 6,10 L 6,15 L 14,18",
 "VirtualCable"=>"M 2,2 L 2,6 M 7,2 L 7,6 M 1,6 L 8,6 L 8,10 L 1,10 Z M 4,10 L 4,18 A 4,4 0 0 0 12,18 L 12,7 A 4,4 0 0 1 20,7 L 20,14 M 17,14 L 23,14 L 23,18 L 17,18 Z M 18,18 L 18,22 M 22,18 L 22,22",
 "Mixer"=>"M 2,5 L 22,5 M 2,12 L 22,12 M 2,19 L 22,19 M 8,2 L 8,8 M 16,9 L 16,15 M 10,16 L 10,22",
 "SystemAudio"=>"M 10,6 L 3,6 L 3,18 L 10,18 M 11,10 L 11,14 M 14,2 L 23,2 L 23,22 L 14,22 Z M 20,7 A 1,1 0 1 1 18,7 A 1,1 0 1 1 20,7 M 21,16 A 2,2 0 1 1 17,16 A 2,2 0 1 1 21,16",
 _=>GeometryData("Speaker")};}


