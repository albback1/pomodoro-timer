#define MyAppName "Pomodoro"
#define MyAppVersion "1.0.0"
#define MyAppExeName "PomodoroTimer.exe"
#ifndef PublishDir
  #define PublishDir "artifacts\win-x64"
#endif

[Setup]
AppId={{976A6DB5-6CD1-41DD-85BE-6569981BE693}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=albback1
AppPublisherURL=https://github.com/albback1
DefaultDirName={autopf}\{#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19045
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=artifacts
OutputBaseFilename=Pomodoro-Setup-{#MyAppVersion}-win-x64
SetupIconFile=PomodoroTimer\Images\Tomato-logo-test.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "LICENSE"; DestDir: "{app}\Licenses"; DestName: "Pomodoro-LICENSE.txt"; Flags: ignoreversion
Source: "Licenses\*"; DestDir: "{app}\Licenses"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
