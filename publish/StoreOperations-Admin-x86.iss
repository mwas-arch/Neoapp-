#define MyAppName "StoreOperations Admin"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "StoreOperations"
#define MyAppExeName "StoreOperations.Admin.exe"

[Setup]
AppId={{A8C62E71-9D34-4EAF-9A12-7B52F0C83D61}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\StoreOperations Admin
DefaultGroupName=StoreOperations Admin
OutputDir=installer
OutputBaseFilename=StoreOperations-Setup-Win32
PrivilegesRequired=admin
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma
SolidCompression=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"

[Files]
Source: "windows-admin-x86\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\StoreOperations Admin"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\StoreOperations Admin"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch StoreOperations Admin"; Flags: postinstall nowait skipifsilent
