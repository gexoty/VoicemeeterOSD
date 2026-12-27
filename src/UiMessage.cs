using System.Windows;
using System.Windows.Controls;
namespace VoicemeeterOSD;
public static class UiMessage {
 public static void Show(Window? owner,string title,string message,bool ru){var dialog=new Window{Title=title,Icon=AppBrand.WindowIcon(),Width=410,SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=owner==null?WindowStartupLocation.CenterScreen:WindowStartupLocation.CenterOwner};if(owner?.IsVisible==true)dialog.Owner=owner;var panel=new StackPanel{Margin=new Thickness(22)};dialog.Content=panel;panel.Children.Add(new TextBlock{Text=message,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,18)});var close=new Button{Content=ru?"Закрыть":"Close",IsDefault=true,HorizontalAlignment=HorizontalAlignment.Right};close.Click+=(_,_)=>dialog.Close();panel.Children.Add(close);ThemeManager.Apply(dialog,owner==null?"System":ThemeManager.Requested(owner));dialog.ShowDialog();}
}
