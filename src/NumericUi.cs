using System.Windows;
using System.Windows.Controls;
using System.Globalization;
namespace VoicemeeterOSD;
public static class NumericUi {
 public static FrameworkElement Wrap(TextBox input,double min,double max,double step,bool ru){input.ToolTip=(ru?"Диапазон: ":"Range: ")+$"{min}…{max}";var row=new DockPanel();var buttons=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(buttons,Dock.Right);row.Children.Add(buttons);foreach(int direction in new[]{-1,1}){var button=new Button{Content=direction<0?"−":"+",Padding=new Thickness(9,4,9,4),Margin=new Thickness(3,0,0,0),ToolTip=ru?(direction<0?"Уменьшить":"Увеличить"):(direction<0?"Decrease":"Increase")};button.Click+=(_,_)=>{if(double.TryParse(input.Text,NumberStyles.Float,CultureInfo.InvariantCulture,out double value))input.Text=Math.Clamp(value+direction*step,min,max).ToString("0.##",CultureInfo.InvariantCulture);};buttons.Children.Add(button);}row.Children.Add(input);return row;}
 public static (double Min,double Max,double Step) Range(string name)=>name switch {"BackgroundOpacity"=>(0,1,.05),"ContentOpacity"=>(.1,1,.05),"Padding"=>(0,40,1),"IconSize"=>(12,64,1),"FontSize"=>(10,40,1),"BarThickness"=>(1,16,1),"MinWidth"=>(60,600,10),"MaxWidth"=>(60,900,10),"Radius"=>(0,100,1),"Gap"=>(0,60,1),"PollMs"=>(20,1000,10),"DurationMs"=>(200,30000,100),"Margin"=>(0,300,1),_=>(0,2000,10)};
}
