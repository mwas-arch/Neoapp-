#define MyAppName "StoreOperations Admin"
#define MyAppVersion "1.0.0"
#define MyAppExeName "StoreOperations.Admin.exe"

[Setup]
AppId={{B62D7A91-5E43-4C87-9F21-6D8E3A4B102C}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={autopf}\StoreOperations Admin
DefaultGroupName={#MyAppName}
OutputDir=publish/installer
OutputBaseFilename=StoreOperations-Admin-Setup
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"

[Files]
Source: "publish\admin\win-x64\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch StoreOperations Admin"; Flags: postinstall nowait skipifsilent
