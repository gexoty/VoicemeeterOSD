using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
namespace VoicemeeterOSD;
public static class ThemeManager {
 sealed class State {public string Requested="System";}
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Window,State> states=new();
 public static string Requested(Window window)=>states.TryGetValue(window,out var state)?state.Requested:"System";
 public static void Apply(Window window,string requested){if(!states.TryGetValue(window,out var state)){state=new();states.Add(window,state);UserPreferenceChangedEventHandler handler=(_,_)=>{if(Requested(window)=="System")window.Dispatcher.BeginInvoke(()=>Palette(window));};SystemEvents.UserPreferenceChanged+=handler;window.Closed+=(_,_)=>SystemEvents.UserPreferenceChanged-=handler;}state.Requested=requested;Palette(window);}
 static void Palette(Window window){bool dark=Requested(window)=="Dark";if(Requested(window)=="System"){using var key=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");dark=(int?)(key?.GetValue("AppsUseLightTheme"))==0;}string[] keys={"Window","Surface","Input","Text","Border","Hover","Selected","Focus"};string[] values=dark?new[]{"#20242B","#29313D","#252C36","#EEF1F5","#536071","#354153","#405773","#9CBCE5"}:new[]{"#F4F6F9","#E9EEF4","#FFFFFF","#17212D","#AAB5C4","#DFE8F2","#CDDDF0","#3F6D9E"};for(int i=0;i<keys.Length;i++)window.Resources["Theme."+keys[i]]=(Brush)new BrushConverter().ConvertFromString(values[i])!;window.Resources["BodyForeground"]=window.Resources["Theme.Text"];window.SetResourceReference(Window.BackgroundProperty,"Theme.Window");window.SetResourceReference(Window.ForegroundProperty,"Theme.Text");}
}
