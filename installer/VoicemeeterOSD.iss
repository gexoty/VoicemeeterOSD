#if VER < EncodeVer(6, 4, 0) || VER >= EncodeVer(7, 0, 0)
  #error Inno Setup 6.4 or newer in the 6.x series is required
#endif
; All release inputs come from build.ps1. No runtime is embedded in this installer.
#ifndef AppVersion
  #error AppVersion is required
#endif
#ifndef NumericVersion
  #error NumericVersion is required
#endif
#ifndef PublishDir
  #error PublishDir is required
#endif
#ifndef OutputDir
  #error OutputDir is required
#endif
#ifndef DesktopRuntimeUrl
  #error DesktopRuntimeUrl is required
#endif
#ifndef DesktopRuntimeSHA256
  #error DesktopRuntimeSHA256 is required
#endif
#ifndef MinimumRuntimePatch
  #error MinimumRuntimePatch is required
#endif

[Setup]
AppId={{BAE60B44-E82C-4D05-B299-724737BB346B}
AppName=VoicemeeterOSD
AppVersion={#AppVersion}
AppVerName=VoicemeeterOSD {#AppVersion}
AppPublisher=gexoty
AppPublisherURL=https://github.com/gexoty
AppSupportURL=https://github.com/gexoty/VoicemeeterOSD/issues
AppUpdatesURL=https://github.com/gexoty/VoicemeeterOSD/releases
VersionInfoVersion={#NumericVersion}
VersionInfoProductVersion={#NumericVersion}
VersionInfoTextVersion={#AppVersion}
VersionInfoProductTextVersion={#AppVersion}
VersionInfoDescription=VoicemeeterOSD Setup - Windows 10/11 x64
DefaultDirName={localappdata}\Programs\VoicemeeterOSD
DefaultGroupName=VoicemeeterOSD
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
MinVersion=10.0.19045
AppMutex=Local\VoicemeeterOSD.Singleton
CloseApplications=no
RestartApplications=no
SetupIconFile=..\src\Assets\App.ico
UninstallDisplayIcon={app}\VoicemeeterOSD.exe
LicenseFile=..\LICENSE
OutputDir={#OutputDir}
OutputBaseFilename=VoicemeeterOSD-{#AppVersion}-win-x64-setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName=VoicemeeterOSD {#AppVersion}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[CustomMessages]
english.DesktopIcon=Create a desktop shortcut
russian.DesktopIcon=Создать ярлык на рабочем столе
english.RuntimePrompt=VoicemeeterOSD needs Microsoft .NET 10 Desktop Runtime x64. Download and install it now? This separate Microsoft component may request administrator permission.%n%nFor manual installation: https://dotnet.microsoft.com/download/dotnet/10.0
russian.RuntimePrompt=Для VoicemeeterOSD нужен Microsoft .NET 10 Desktop Runtime x64. Скачать и установить его сейчас? Отдельный компонент Microsoft может запросить права администратора.%n%nРучная установка: https://dotnet.microsoft.com/download/dotnet/10.0
english.RuntimeRequired=Install Microsoft .NET 10 Desktop Runtime x64, then run Setup again: https://dotnet.microsoft.com/download/dotnet/10.0
russian.RuntimeRequired=Установите Microsoft .NET 10 Desktop Runtime x64 и повторите запуск: https://dotnet.microsoft.com/download/dotnet/10.0
english.RuntimeSilent=Desktop Runtime x64 is missing. Install it first, or explicitly pass /INSTALLRUNTIME=1 to allow download and elevation in silent mode.
russian.RuntimeSilent=Desktop Runtime x64 отсутствует. Установите его отдельно или явно укажите /INSTALLRUNTIME=1 для разрешения загрузки и повышения прав в тихом режиме.
english.RuntimeDownload=Downloading Microsoft .NET 10 Desktop Runtime x64
russian.RuntimeDownload=Загрузка Microsoft .NET 10 Desktop Runtime x64
english.RuntimeVerify=The download is verified against the hash fixed when this installer was built.
russian.RuntimeVerify=Загрузка проверяется по хешу, зафиксированному при сборке установщика.
english.RuntimeFailure=The Runtime could not be installed. No application files were replaced. Error: %1%n%n%2
russian.RuntimeFailure=Не удалось установить Runtime. Файлы приложения не заменены. Ошибка: %1%n%n%2
english.CloseApp=Exit VoicemeeterOSD using its tray menu, then run Setup again. Voicemeeter itself can stay running.
russian.CloseApp=Завершите VoicemeeterOSD через меню трея и повторите установку. Сам Voicemeeter можно оставить работающим.

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "portable.flag,config.json*,*.log,*.jsonl,*.pdb,VoicemeeterRemote*.dll"

[Icons]
Name: "{autoprograms}\VoicemeeterOSD"; Filename: "{app}\VoicemeeterOSD.exe"
Name: "{autodesktop}\VoicemeeterOSD"; Filename: "{app}\VoicemeeterOSD.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\VoicemeeterOSD.exe"; Description: "{cm:LaunchProgram,VoicemeeterOSD}"; Flags: nowait postinstall skipifsilent; Check: CanLaunchApp

[Code]
var
  DownloadPage: TDownloadWizardPage;
  RuntimeRestartRequired: Boolean;

function CompatibleRuntimeDirectory(const Root, Framework: String): Boolean;
var
  FindRec: TFindRec;
  Tail, FileName: String;
  Patch: Integer;
begin
  Result := False;
  if FindFirst(AddBackslash(Root) + 'shared\' + Framework + '\10.0.*', FindRec) then
  try
    repeat
      Tail := Copy(FindRec.Name, 6, MaxInt);
      Patch := StrToIntDef(Tail, -1);
      if (FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY <> 0) and
         (Patch >= {#MinimumRuntimePatch}) and (IntToStr(Patch) = Tail) then
      begin
        if Framework = 'Microsoft.WindowsDesktop.App' then FileName := 'PresentationFramework.dll'
        else FileName := 'coreclr.dll';
        if FileExists(AddBackslash(Root) + 'shared\' + Framework + '\' + FindRec.Name + '\' + FileName) then
        begin
          Result := True;
          Exit;
        end;
      end;
    until not FindNext(FindRec);
  finally
    FindClose(FindRec);
  end;
end;

function GetBinaryType(const ApplicationName: String; var BinaryType: LongWord): Boolean;
  external 'GetBinaryTypeW@kernel32.dll stdcall';

function CompatibleRuntimeAt(const Root: String): Boolean;
var
  BinaryType: LongWord;
begin
  BinaryType := 0;
  Result := (Root <> '') and FileExists(AddBackslash(Root) + 'dotnet.exe') and
    GetBinaryType(AddBackslash(Root) + 'dotnet.exe', BinaryType) and (BinaryType = 6) and
    CompatibleRuntimeDirectory(Root, 'Microsoft.WindowsDesktop.App') and
    CompatibleRuntimeDirectory(Root, 'Microsoft.NETCore.App');
end;

function HasDesktopRuntime: Boolean;
var
  Root: String;
begin
  { Native x64 installation only. An SDK name or the x86 registry view is insufficient. }
  Result := False;
  Root := GetEnv('DOTNET_ROOT_X64');
  if Root = '' then Root := GetEnv('DOTNET_ROOT');
  if Root <> '' then
  begin
    { An explicit apphost override takes precedence over registered installations. }
    Result := CompatibleRuntimeAt(Root);
    Exit;
  end;
  if RegQueryStringValue(HKLM64, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64', 'InstallLocation', Root) and (Root <> '') then
  begin
    Result := CompatibleRuntimeAt(Root);
    Exit;
  end;
  Result := CompatibleRuntimeAt(ExpandConstant('{pf64}\dotnet'));
end;

procedure InitializeWizard;
begin
  DownloadPage := CreateDownloadPage(CustomMessage('RuntimeDownload'), CustomMessage('RuntimeVerify'), nil);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ExitCode: Integer;
  RuntimeFile: String;
begin
  Result := '';
  if CheckForMutexes('Local\VoicemeeterOSD.Singleton') then
  begin
    Result := CustomMessage('CloseApp');
    Exit;
  end;
  if HasDesktopRuntime then Exit;
  if WizardSilent then
  begin
    if ExpandConstant('{param:INSTALLRUNTIME|0}') <> '1' then
    begin
      Result := CustomMessage('RuntimeSilent');
      Exit;
    end;
  end
  else if MsgBox(CustomMessage('RuntimePrompt'), mbConfirmation, MB_YESNO) <> IDYES then
  begin
    Result := CustomMessage('RuntimeRequired');
    Exit;
  end;
  try
    DownloadPage.Clear;
    DownloadPage.Add('{#DesktopRuntimeUrl}', 'windowsdesktop-runtime-win-x64.exe', '{#DesktopRuntimeSHA256}');
    DownloadPage.Show;
    try
      DownloadPage.Download;
    finally
      DownloadPage.Hide;
    end;
    RuntimeFile := ExpandConstant('{tmp}\windowsdesktop-runtime-win-x64.exe');
    { A hash mismatch raises an exception before this point. Only this pinned Microsoft binary is executed. }
    if not ShellExec('runas', RuntimeFile, '/install /quiet /norestart', '', SW_HIDE, ewWaitUntilTerminated, ExitCode) then
      RaiseException('Runtime elevation or execution failed: ' + IntToStr(ExitCode));
    if (ExitCode <> 0) and (ExitCode <> 3010) and (ExitCode <> 1641) then
      RaiseException('Runtime installer exit code: ' + IntToStr(ExitCode));
    RuntimeRestartRequired := (ExitCode = 3010) or (ExitCode = 1641);
    NeedsRestart := RuntimeRestartRequired;
    if not HasDesktopRuntime then
      RaiseException('Compatible Desktop Runtime is still unavailable. Restart Windows if requested and retry.');
  except
    Result := FmtMessage(CustomMessage('RuntimeFailure'), [GetExceptionMessage, CustomMessage('RuntimeRequired')]);
  end;
end;

function NeedRestart: Boolean;
begin
  Result := RuntimeRestartRequired;
end;

function CanLaunchApp: Boolean;
begin
  Result := not RuntimeRestartRequired;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Command, InstalledExe: String;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    InstalledExe := ExpandConstant('{app}\VoicemeeterOSD.exe');
    if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'VoicemeeterOSD', Command) then
      if (CompareText(Command, InstalledExe) = 0) or (CompareText(Command, '"' + InstalledExe + '"') = 0) then
        RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'VoicemeeterOSD');
  end;
end;
