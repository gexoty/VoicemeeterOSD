using System.Windows;
using System.Windows.Controls;
using System.Text.Json;
namespace VoicemeeterOSD;
public sealed class DeviceIconPicker:Window {
 public DeviceIconPicker(Config source,Rule target,Action changed):this(source,name=>{target.Icon=name;changed();}){}
 public DeviceIconPicker(Config source,Action<string> choose){bool ru=source.Language!="en-US";Title=ru?"Иконка устройства":"Device icon";Icon=AppBrand.WindowIcon();Width=660;Height=440;ResizeMode=ResizeMode.NoResize;Background=OsdWindow.Brush("#20242B");var grid=new Grid{Margin=new Thickness(16)};Content=grid;for(int i=0;i<3;i++){grid.RowDefinitions.Add(new RowDefinition());grid.ColumnDefinitions.Add(new ColumnDefinition());}Loaded+=(_,_)=>ThemeManager.Apply(this,Owner==null?source.Theme:ThemeManager.Requested(Owner));int index=0;foreach(var name in DeviceIcons.Names){var c=JsonSerializer.Deserialize<Config>(JsonSerializer.Serialize(source))!;c.Visual=new VisualOptions{ShowValue=false,ShowBar=false,ShowTitle=true,ShowBackground=false,ShowBorder=false,MinWidth=120,MaxWidth=190,Padding=8};var tile=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};tile.Children.Add(new System.Windows.Shapes.Path{Data=System.Windows.Media.Geometry.Parse(DeviceIcons.GeometryData(name)),Stroke=OsdWindow.Brush(source.Accent),StrokeThickness=1.7,Width=28,Height=28,Stretch=System.Windows.Media.Stretch.Uniform,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,10)});tile.Children.Add(new TextBlock{Text=DeviceIcons.Label(name,ru),HorizontalAlignment=HorizontalAlignment.Center,FontSize=12});var button=new Button{Tag=name,Content=tile,Margin=new Thickness(5),Padding=new Thickness(8),Background=OsdWindow.Brush("#191D24")};button.SetResourceReference(Control.BackgroundProperty,"Theme.Surface");button.Click+=(_,_)=>{choose(name);Close();};Grid.SetRow(button,index/3);Grid.SetColumn(button,index%3);grid.Children.Add(button);index++;}}
}




