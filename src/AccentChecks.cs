using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Text.Json;
namespace VoicemeeterOSD;
public static class AccentChecks {
 public static void Run(){var c=new Config{GainDisplay=GainDisplayMode.Decibels,Accent="#B763CB",Visual=new()};var rule=new Rule("Bus[0].Gain","Accent #B763CB");var grid=new StackPanel{Background=Brushes.DimGray};foreach(var style in Enum.GetValues<OsdStyle>()){c.Visual.Style=style;var view=new OsdView();view.Update(new(rule,-24,"A1"),c);grid.Children.Add(view);Assert(OsdPresentation.From(new(rule,-24,"A1"),c,c.Visual,style).Accent.ToString()=="#FFB763CB");}var live=new OsdView();c.Accent="#123456";live.Update(new(rule,-24,"A1"),c);c.Accent="#B763CB";live.Update(new(rule,-24,"A1"),c);grid.Children.Add(live);grid.Measure(new Size(450,1200));grid.Arrange(new Rect(0,0,450,1200));grid.UpdateLayout();foreach(var view in grid.Children.OfType<OsdView>()){var texts=Descendants(view).OfType<TextBlock>().Where(t=>t.Text.Contains("dB")).ToArray();Assert(texts.Length>0&&texts.All(t=>t.Foreground.ToString()=="#FFB763CB"));Assert(Descendants(view).OfType<ProgressBar>().All(b=>b.Foreground.ToString()=="#FFB763CB"));Assert(Descendants(view).OfType<TextBlock>().Where(t=>t.FontFamily.Source=="Segoe MDL2 Assets").All(t=>t.Foreground.ToString()=="#FFB763CB"));}var bitmap=new RenderTargetBitmap(450,1200,96,96,PixelFormats.Pbgra32);bitmap.Render(grid);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using(var f=File.Create(Path.Combine(AppContext.BaseDirectory,"accent-check.png")))encoder.Save(f);File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"accent-check.txt"),"PASS five template bindings and existing-view refresh: #B763CB");}
 static IEnumerable<DependencyObject> Descendants(DependencyObject root){for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++){var child=VisualTreeHelper.GetChild(root,i);yield return child;foreach(var node in Descendants(child))yield return node;}}
 static void Assert(bool value){if(!value)throw new Exception("Accent check failed");}
}


