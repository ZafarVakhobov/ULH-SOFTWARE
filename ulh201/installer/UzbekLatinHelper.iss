; Inno Setup packaging template — enable after a successful Release publish.
#define AppName "Uzbek Latin Helper"
#define AppVersion "2.0.1"
#define Publisher "Zafar Vakhobov"
#ifndef PublishDir
  #define PublishDir "..\src\ULH.Desktop\bin\Release\net10.0-windows\win-x64\publish"
#endif

[Setup]
AppId={{E4F5F7C2-6C18-4BA8-8B30-201000000001}}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#Publisher}
DefaultDirName={autopf}\Uzbek Latin Helper
DefaultGroupName=Uzbek Latin Helper
OutputDir=Output
OutputBaseFilename=UzbekLatinHelper-Setup-2.0.1
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=lowest
WizardStyle=modern
UninstallDisplayIcon={app}\ULH.Desktop.exe

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\Uzbek Latin Helper"; Filename: "{app}\ULH.Desktop.exe"
Name: "{autodesktop}\Uzbek Latin Helper"; Filename: "{app}\ULH.Desktop.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked
Name: "startup"; Description: "Start Uzbek Latin Helper when Windows starts"; GroupDescription: "Windows startup:"; Flags: unchecked

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "UzbekLatinHelper"; ValueData: '"{app}\ULH.Desktop.exe"'; Tasks: startup; Flags: uninsdeletevalue
