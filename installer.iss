[Setup]
AppName=MyGameStory
AppVersion=1.0.0
AppId={{D9E42C33-8E5A-4B2E-9C3F-7A1B5D6E8F02}}
DefaultDirName={autopf}\MyGameStory
DefaultGroupName=MyGameStory
OutputDir=installer
OutputBaseFilename=MyGameStory-Setup
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
DisableProgramGroupPage=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\MyGameStory"; Filename: "{app}\MyGameStory.UI.exe"
Name: "{group}\{cm:UninstallProgram,MyGameStory}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\MyGameStory"; Filename: "{app}\MyGameStory.UI.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\MyGameStory.UI.exe"; Description: "{cm:LaunchProgram,MyGameStory}"; Flags: nowait postinstall skipifsilent
