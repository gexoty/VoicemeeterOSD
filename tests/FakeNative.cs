using VoicemeeterOSD;
public sealed class FakeNative : IRemoteNative
{
    public int LoginResult, EditionResult, DirtyResult; public int Logins, Logouts, Frees; public bool ThrowEdition; public ManualResetEventSlim? Entered, Release;
    public int Login() { Logins++; return LoginResult; }
    public int Logout() { Logouts++; return 0; }
    public int Dirty() { Entered?.Set(); Release?.Wait(); return DirtyResult; }
    public int Read(string n, out float v) { v = 0; return 0; }
    public int Label(string n, out string v) { v = ""; return 0; }
    public int GetEdition(out int e) { e = 3; if (ThrowEdition) throw new IOException("metadata failure"); return EditionResult; }
    public int GetVersion(out int v) { v = 0x03010109; return 0; }
    public void Dispose() { Frees++; }
}
