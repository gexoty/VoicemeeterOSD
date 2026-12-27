using System.Windows.Media.Imaging;
namespace VoicemeeterOSD;
public static class AppBrand {
 public static BitmapFrame WindowIcon()=>BitmapDecoder.Create(new Uri("pack://application:,,,/VoicemeeterOSD;component/Assets/App.ico"),BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad).Frames.OrderByDescending(f=>f.PixelWidth).First();
 public static System.Drawing.Icon TrayIcon(){using var stream=System.Windows.Application.GetResourceStream(new Uri("pack://application:,,,/VoicemeeterOSD;component/Assets/App.ico")).Stream;using var icon=new System.Drawing.Icon(stream,32,32);return (System.Drawing.Icon)icon.Clone();}
}

