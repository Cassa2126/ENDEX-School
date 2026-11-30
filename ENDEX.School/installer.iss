[Setup]
AppName=ENDEX School
AppVersion=1.0
AppPublisher=ENDEX - Écosystème Numérique pour le Développement de l'Éducation d'Excellence
DefaultDirName={autopf}\ENDEX School
DefaultGroupName=ENDEX School
OutputDir=Output
OutputBaseFilename=ENDEX_School_Setup_v1.0
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "publish\ENDEX.School.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\ENDEX School"; Filename: "{app}\ENDEX.School.exe"
Name: "{autodesktop}\ENDEX School"; Filename: "{app}\ENDEX.School.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\ENDEX.School.exe"; Description: "{cm:LaunchProgram,ENDEX School}"; Flags: nowait postinstall skipifsilent
