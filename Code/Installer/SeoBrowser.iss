#define AppVersion "0.1.0"
#define PublishDir "Payload"

[Setup]
AppId={{AB62B504-A204-4EB4-B893-3F367B604BC2}
AppName=SeoBrowser
AppVersion={#AppVersion}
AppPublisher=Petar Tomašević
AppPublisherURL=https://www.universaldivination.com/
AppSupportURL=https://www.linkedin.com/in/petartomasevic/
AppCopyright=Copyright (c) 2026 Petar Tomašević
DefaultDirName={autopf}\SeoBrowser
DefaultGroupName=SeoBrowser
PrivilegesRequired=admin
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
OutputDir=Output
OutputBaseFilename=SeoBrowser-Setup-{#AppVersion}-win-x64
SetupIconFile=..\SeoBrowser.App\Assets\SeoBrowser.ico
UninstallDisplayIcon={app}\SeoBrowser.App.exe
LicenseFile=..\..\Dokumentacija\LICENSE.md
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
RestartApplications=no

[Files]
Source: "Prerequisites\MicrosoftEdgeWebView2RuntimeInstallerX64.exe"; Flags: dontcopy noencryption
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "installed.marker"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\SeoBrowser"; Filename: "{app}\SeoBrowser.App.exe"
Name: "{group}\Uninstall SeoBrowser"; Filename: "{uninstallexe}"
Name: "{autodesktop}\SeoBrowser"; Filename: "{app}\SeoBrowser.App.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"

[Run]
Filename: "{app}\SeoBrowser.App.exe"; Description: "Launch SeoBrowser"; Flags: nowait postinstall skipifsilent

[Code]
const
  WebView2ClientKey = 'SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';

function HasWebView2Runtime: Boolean;
var
  Version: String;
begin
  Result := False;
  if RegQueryStringValue(HKLM32, WebView2ClientKey, 'pv', Version) then
    Result := (Version <> '') and (Version <> '0.0.0.0');
  if (not Result) and RegQueryStringValue(HKCU, WebView2ClientKey, 'pv', Version) then
    Result := (Version <> '') and (Version <> '0.0.0.0');
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
  RuntimeInstaller: String;
begin
  Result := '';
  if HasWebView2Runtime then
    Exit;

  try
    ExtractTemporaryFile('MicrosoftEdgeWebView2RuntimeInstallerX64.exe');
  except
    Result := 'Could not extract the bundled Microsoft Edge WebView2 Runtime installer.';
    Exit;
  end;

  RuntimeInstaller := ExpandConstant('{tmp}\MicrosoftEdgeWebView2RuntimeInstallerX64.exe');
  if not Exec(RuntimeInstaller, '/silent /install', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
  begin
    Result := 'Could not start the Microsoft Edge WebView2 Runtime installer.';
    Exit;
  end;

  if (ResultCode <> 0) and (not HasWebView2Runtime) then
  begin
    Result := 'Microsoft Edge WebView2 Runtime installation failed. Exit code: ' + IntToStr(ResultCode);
    Exit;
  end;

  if not HasWebView2Runtime then
    Result := 'Microsoft Edge WebView2 Runtime was not detected after installation.';
end;
