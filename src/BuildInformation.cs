using System.Reflection;
namespace VoicemeeterOSD;

public static class BuildInformation
{
    public static string Version => typeof(BuildInformation).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0-dev";
    public static string AboutText => $"Voicemeeter OSD {Version}\n.NET 10 · WPF · Read-only Remote API";
}
