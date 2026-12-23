# Windows installer

## Release artifact

- Installer: `D:\SeoBrowser\Code\Installer\Output\SeoBrowser-Setup-0.1.0-win-x64.exe`
- Architecture: x64 Windows. The bundled offline WebView2 installer is the x64 edition.
- Build: self-contained .NET 10 WPF application; users do not need to install .NET separately.
- Installer technology: Inno Setup 7.1.1. The source script and build script are under `Code\Installer`.

## Installation and removal

Run the setup executable and approve Windows administrator elevation. The default destination is `C:\Program Files\SeoBrowser` (or the system's equivalent Program Files directory). Setup creates a Start menu shortcut and can optionally create a desktop shortcut. It registers SeoBrowser in Windows **Installed apps**. Use **Installed apps → SeoBrowser → Uninstall** or the Start menu's uninstall entry to remove it.

The installed app stores links, categories, and the WebView2 browser profile under `%LOCALAPPDATA%\SeoBrowser\Data`. Uninstall removes program files and shortcuts but intentionally leaves this user data for a later reinstall. To remove personal data as well, close SeoBrowser and delete `%LOCALAPPDATA%\SeoBrowser` manually. Development builds continue to use their adjacent `Data` directory under `Code`; installing this package starts with a separate user profile. The existing development profile is not automatically copied.

The setup executable bundles Microsoft's x64 **WebView2 Evergreen Standalone Installer**. Setup checks the WebView2 Runtime registry version before installing it; if the Runtime is missing, setup runs the bundled offline installer silently with administrator rights. It does not remove the shared Microsoft Runtime during SeoBrowser uninstall. Some provider sign-ins may still require **Open in browser**.

## Build and publication

Run `Code\Installer\Build-Installer.ps1` from PowerShell after installing [Inno Setup 7](https://jrsoftware.org/inno-setup/downloads). The script publishes a self-contained win-x64 payload, downloads the official offline WebView2 installer if needed, verifies its Microsoft digital signature, and compiles one setup executable. The runtime installer is excluded from Git source because of its size; the build script retrieves it. Upload the resulting `.exe` as a GitHub Release asset when the repository is ready; this workspace does not publish to GitHub automatically.

The current setup executable is unsigned, so Windows may show a SmartScreen warning. Code signing is a separate release step. The publisher's [Inno Setup license terms](https://jrsoftware.org/inno-setup/purchase) should be reviewed before commercial distribution. The application itself is MIT licensed; the Inno Setup compiler has its own license.

## Verification

- Self-contained `dotnet publish` succeeded.
- Inno Setup compilation succeeded and produced the setup executable.
- Bundled Microsoft Edge WebView2 Runtime installer signature is valid; the downloaded x64 file is 295,200,992 bytes with SHA-256 `3676000D661EF2532B384D985C4E508862F3F7C0426A9E7C66895C28D9F0C8AC`.
- The payload does not include development `Data` or browser profiles.
- The bundled setup executable is 343,612,106 bytes. SHA-256: `913BE93B52B7204C876F813D94B7A493260D789DBB54B1F88CD7E3439613AE6E`.
- A clean-machine install, launch, upgrade, and uninstall have not yet been exercised.
