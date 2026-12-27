namespace VoicemeeterOSD;
public record ParameterChoice(string Api,string Name){public override string ToString()=>Name;}
public static class ChannelCatalog {
 public static IEnumerable<ParameterChoice> Parameters(int edition,bool ru){if(edition is not(1 or 2 or 3))edition=3;int strips=edition==1?3:edition==2?5:8,buses=edition==1?2:edition==2?5:8;foreach(var kind in new[]{"Strip","Bus"})for(int i=0;i<(kind=="Strip"?strips:buses);i++)foreach(string property in new[]{"Gain","Mute","Label"}){string api=$"{kind}[{i}].{property}";yield return new(api,Describe(api,edition,ru));}}
 public static string Describe(string api,int edition,bool ru){var match=System.Text.RegularExpressions.Regex.Match(api,@"^(Strip|Bus)\[(\d+)\]\.(Gain|Mute|Label)$");if(!match.Success)return api;int index=int.Parse(match.Groups[2].Value);string property=match.Groups[3].Value;int hardwareInputs=edition==1?2:edition==2?3:5,hardwareOutputs=edition==1?1:edition==2?3:5;string name;int max=match.Groups[1].Value=="Strip"?(edition==1?3:edition==2?5:8):(edition==1?2:edition==2?5:8);if(index>=max)return (ru?"Канал недоступен в текущей редакции":"Channel unavailable in this edition")+" — "+(property=="Gain"?(ru?"Громкость":"Gain"):property=="Mute"?(ru?"Отключение звука":"Mute"):(ru?"Название канала":"Channel name"));if(match.Groups[1].Value=="Strip")name=index<hardwareInputs?$"Hardware Input {index+1}":"Virtual Input "+new[]{"VAIO","AUX","VAIO3"}[Math.Clamp(index-hardwareInputs,0,2)];else name=index<hardwareOutputs?$"Hardware Out A{index+1}":$"Virtual Out B{index-hardwareOutputs+1}";return name+" — "+(property=="Gain"?(ru?"Громкость":"Gain"):property=="Mute"?(ru?"Отключение звука":"Mute"):(ru?"Название канала":"Channel name"));}
}
public static class UiNames {
 public static string Of(string value,bool ru)=>value switch {
 "Primary"=>ru?"Основной монитор":"Primary monitor","All"=>ru?"Все мониторы":"All monitors","Selected"=>ru?"Выбранные мониторы":"Selected monitors","Cursor"=>ru?"Монитор курсора":"Cursor monitor","ActiveWindow"=>ru?"Монитор активного окна":"Active window monitor",
 "BottomRight"=>ru?"Справа внизу":"Bottom right","BottomLeft"=>ru?"Слева внизу":"Bottom left","TopRight"=>ru?"Справа вверху":"Top right","TopLeft"=>ru?"Слева вверху":"Top left","BottomCenter"=>ru?"Снизу по центру":"Bottom center","TopCenter"=>ru?"Сверху по центру":"Top center",
 "System"=>ru?"Как в Windows":"Windows setting","Light"=>ru?"Светлая":"Light","Dark"=>ru?"Тёмная":"Dark","ru-RU"=>"Русский","en-US"=>"English","FluentCompact"=>"Fluent Compact","DynamicPill"=>"Dynamic Pill","UltraMinimal"=>"Ultra Minimal","VerticalHud"=>ru?"Вертикальный HUD":"Vertical HUD","BorderlessHud"=>ru?"HUD без рамки":"Borderless HUD",_=>value};
}


