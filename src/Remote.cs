using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Text.Json;
namespace VoicemeeterOSD;

public static class ApiDiagnostics
{
    static readonly object Gate = new();
    public static string LogPath { get; } = Environment.GetEnvironmentVariable("VMOSD_API_LOG") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VoicemeeterOSD", "logs", $"api-{DateTime.UtcNow:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}.jsonl");
    public static void Write(string operation, int? code = null, string? detail = null)
    {
        try { lock (Gate) { Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(LogPath))!); File.AppendAllText(LogPath, JsonSerializer.Serialize(new { utc = DateTime.UtcNow, pid = Environment.ProcessId, operation, code, detail }) + Environment.NewLine); } } catch { /* Diagnostics must not interrupt cleanup. */ }
    }
}
public interface IRemoteNative : IDisposable
{
    int Login(); int Logout(); int Dirty(); int Read(string name, out float value); int Label(string channel, out string value); int GetEdition(out int edition); int GetVersion(out int version);
}
public sealed class Remote : IRemoteApi
{
    readonly object gate = new();
    readonly IRemoteNative native;
    bool session, disposed;
    public int Edition { get; private set; }
    public string Version { get; private set; } = "";
    public Remote() : this(new RemoteNative()) { }
    public Remote(IRemoteNative native)
    {
        this.native = native;
        try
        {
            int result = native.Login(); ApiDiagnostics.Write("Login", result, native.GetType().Name);
            if (result is not (0 or 1)) throw new InvalidOperationException($"VBVMR_Login: {result}");
            session = true;
            // Login=1 owns a session too. Server availability never controls ownership.
            RefreshInformation();
        }
        catch { Dispose(); throw; }
    }
    public bool RefreshInformation()
    {
        lock (gate)
        {
            if (disposed) return false;
            int result = native.GetEdition(out int edition);
            if (result != 0) return false;
            Edition = edition;
            if (native.GetVersion(out int v) == 0) Version = $"{(v >> 24) & 255}.{(v >> 16) & 255}.{(v >> 8) & 255}.{v & 255}";
            return true;
        }
    }
    public int Dirty() { lock (gate) { return disposed ? -1 : native.Dirty(); } }
    public bool Read(string name, out float value) { lock (gate) { value = 0; return !disposed && native.Read(name, out value) == 0; } }
    public string Label(string channel) { lock (gate) { return !disposed && native.Label(channel, out var value) == 0 ? value : ""; } }
    public void Dispose()
    {
        // Acquiring this gate waits for all synchronous native calls to finish.
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            try { if (session) { session = false; int result = native.Logout(); ApiDiagnostics.Write("Logout", result, native.GetType().Name); } }
            finally { native.Dispose(); ApiDiagnostics.Write("SessionDisposed"); }
        }
    }
}
public sealed class RemoteNative : IRemoteNative
{
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Simple();
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int FloatGetter([MarshalAs(UnmanagedType.LPStr)] string name, out float value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int IntGetter(out int value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int StringGetter([MarshalAs(UnmanagedType.LPStr)] string name, [Out] byte[] value);
    static int owner;
    IntPtr library;
    Simple login = null!, logout = null!, dirty = null!;
    FloatGetter read = null!; IntGetter edition = null!, version = null!; StringGetter label = null!;
    bool ownsLease;
    public RemoteNative()
    {
        if (Interlocked.CompareExchange(ref owner, 1, 0) != 0) throw new InvalidOperationException("Only one native Remote API client is allowed per process.");
        ownsLease = true;
        try
        {
            string? path = null;
            foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                using var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
                using var key = root.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\VB:Voicemeeter {17359A74-1236-5467}");
                if (key?.GetValue("UninstallString") is string command)
                {
                    string executable = command.StartsWith('"') ? command.Split('"')[1] : command;
                    string candidate = Path.Combine(Path.GetDirectoryName(executable)!, "VoicemeeterRemote64.dll");
                    if (File.Exists(candidate)) path = candidate;
                }
            }
            path ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "VB", "Voicemeeter", "VoicemeeterRemote64.dll");
            library = NativeLibrary.Load(path); ApiDiagnostics.Write("DllLoaded", detail: path);
            T Bind<T>(string name) where T : Delegate => Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.GetExport(library, name));
            login = Bind<Simple>("VBVMR_Login"); logout = Bind<Simple>("VBVMR_Logout"); dirty = Bind<Simple>("VBVMR_IsParametersDirty");
            read = Bind<FloatGetter>("VBVMR_GetParameterFloat"); label = Bind<StringGetter>("VBVMR_GetParameterStringA");
            edition = Bind<IntGetter>("VBVMR_GetVoicemeeterType"); version = Bind<IntGetter>("VBVMR_GetVoicemeeterVersion");
        }
        catch { Dispose(); throw; }
    }
    public int Login() => login(); public int Logout() => logout(); public int Dirty() => dirty();
    public int Read(string name, out float value) => read(name, out value);
    public int GetEdition(out int value) => edition(out value); public int GetVersion(out int value) => version(out value);
    public int Label(string channel, out string value)
    {
        byte[] bytes = new byte[512]; int result = label(channel + ".Label", bytes); value = "";
        if (result == 0) { IntPtr text = Marshal.AllocHGlobal(513); try { Marshal.Copy(bytes, 0, text, 512); Marshal.WriteByte(text, 512, 0); value = Marshal.PtrToStringAnsi(text) ?? ""; } finally { Marshal.FreeHGlobal(text); } }
        return result;
    }
    public void Dispose()
    {
        if (library != IntPtr.Zero) { NativeLibrary.Free(library); library = IntPtr.Zero; ApiDiagnostics.Write("DllFreed"); }
        if (ownsLease) { ownsLease = false; Interlocked.Exchange(ref owner, 0); }
    }
}

