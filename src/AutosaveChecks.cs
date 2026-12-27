using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
namespace VoicemeeterOSD;
public static class AutosaveChecks {
 static IEnumerable<DependencyObject> Nodes(DependencyObject root){for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++){var node=VisualTreeHelper.GetChild(root,i);yield return node;foreach(var child in Nodes(node))yield return child;}}
 static void Wait(){var frame=new DispatcherFrame();var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(650)};timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};timer.Start();Dispatcher.PushFrame(frame);}
 public static void Run(){var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");int saves=0;try{var store=new ConfigurationManager(path);var window=new SettingsWindow((App)Application.Current,new Config(),c=>{store.Save(c);saves++;});window.Show();window.UpdateLayout();Nodes(window).OfType<Button>().Single(b=>Equals(b.Content,"Внешний вид")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));window.UpdateLayout();var panel=Nodes(window).OfType<AppearancePanel>().Single();var accent=Nodes(panel).OfType<TextBox>().First();accent.Text="#B7";Wait();if(File.Exists(path))throw new Exception("Partial HEX was saved");accent.Text="#B763CB";accent.Text="#A763CB";accent.Text="#B763CB";Wait();if(saves!=1||store.Load().Accent!="#B763CB")throw new Exception("Debounce failed");accent.Text="#";Wait();if(saves!=1||store.Load().Accent!="#B763CB")throw new Exception("Invalid edit replaced saved config");accent.Text="#123456";window.Close();if(saves!=2||store.Load().Accent!="#123456")throw new Exception("Close did not flush valid edit");File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"autosave-check.txt"),"PASS partial HEX blocked; debounce; last valid file preserved; valid close flushed");}finally{File.Delete(path);}}
}
