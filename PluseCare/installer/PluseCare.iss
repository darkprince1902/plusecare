#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif

[Setup]
AppId={{F9F70DCE-EE42-4A16-B1B8-73D94C4B6D7A}
AppName=PluseCare
AppVersion={#AppVersion}
AppPublisher=PluseCare
DefaultDirName={localappdata}\Programs\PluseCare
DefaultGroupName=PluseCare
PrivilegesRequired=lowest
OutputDir=..\..\dist
OutputBaseFilename=PluseCare-Setup-{#AppVersion}-win-x64
ArchitecturesInstallIn64BitMode=x64
Compression=lzma
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\PluseCare.exe

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\..\publish\PluseCare.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\PluseCare"; Filename: "{app}\PluseCare.exe"
Name: "{autodesktop}\PluseCare"; Filename: "{app}\PluseCare.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\PluseCare.exe"; Description: "Launch PluseCare"; Flags: nowait postinstall skipifsilent
