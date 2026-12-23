# GitHub preparation

The local Git repository is rooted at `D:\SeoBrowser` on branch `main`. The detailed project records remain under `Dokumentacija`; the repository root contains a GitHub landing `README.md`, a matching copy of the MIT `LICENSE`, and `.gitignore` because GitHub expects these entry files at the repository root.

## Included

- Visual Studio 2026 solution and C# WPF source under `Code`.
- Inno Setup source and repeatable build script under `Code\Installer`.
- English GitHub README with installation, use, build, uninstall, attribution, and five app screenshots.
- MIT license with Petar Tomašević as copyright holder.
- Project plans, specification, catalog, change log, installer notes, and screenshots under `Dokumentacija`.

## Excluded from Git

- `bin`, `obj`, local build directories, published payloads, and installer output.
- Microsoft WebView2 offline installer; the installer build script downloads and verifies it.
- Local `.dotnet` caches, the `.edge-mockup` browser profile, all `Data` directories, and Visual Studio user settings.

The five screenshots were captured from a clean application preview using starter tools and public landing pages, with no user account sign-in. The installer executable is a separate GitHub Release asset and is not committed to source control.

## Publication steps

1. Review the files you plan to add to Git, especially the screenshots and root README.
2. Push the `main` branch to a GitHub repository owned by Petar Tomašević.
3. Build the installer, verify its hash and publisher status, and upload the `.exe` to a GitHub Release.
4. Test install, launch, upgrade, and uninstall on clean x64 Windows before presenting the release as verified.

The local Git repository has no staged files or commits. No GitHub repository or release has been created by this preparation step.
