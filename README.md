# SeoBrowser

SeoBrowser is a focused Windows desktop browser for SEO work. It keeps webmaster consoles, diagnostic tools, and research sites in one place, with a grouped sidebar and browser tabs. The application was conceived and created by **Petar Tomašević**.

![SeoBrowser main window](Dokumentacija/Images/main-window.png)

## Features

- Fifteen starter tools grouped into **Webmaster**, **Diagnostics**, and **Research**.
- Add, edit, and remove HTTPS tool links; create categories and move tools between them by drag and drop.
- Open tools in tabs, use Back, Forward, and Refresh, or open the active page in your system browser.
- Keep tool lists, categories, and the WebView2 browser profile locally on your computer.
- English interface, including an About page with creator attribution and the MIT license.

SeoBrowser displays third-party websites through Microsoft WebView2. Those services are independent of this project and may require accounts, paid plans, or an external browser for sign-in.

## Install on Windows

1. Open this repository's **Releases** page and download the latest `SeoBrowser-Setup-...-win-x64.exe` file. The installer is a release asset, not a file in the source tree.
2. Run the installer and approve the Windows administrator prompt. The default destination is **Program Files\SeoBrowser**.
3. Optionally select a desktop shortcut, then launch **SeoBrowser** from the Start menu.

The installer includes .NET 10 and Microsoft's offline WebView2 Evergreen Runtime installer. If WebView2 is already present, setup skips its installation. An internet connection is still needed to use online SEO services. The current SeoBrowser installer is unsigned, so Windows may display a publisher warning; verify that the file came from this project's release page before running it.

The installer supports x64 Windows. A clean-machine installation has not yet been verified; see [installer details](Dokumentacija/Installer.md).

## Use SeoBrowser

### Open tools and tabs

Choose a tool in the left sidebar. **New tab** opens the selected tool in another tab; each tab has its own close button. The toolbar provides Back, Forward, Refresh, and **Open in browser**. You can also right-click a sidebar tool and choose **Open in new tab**.

![Browser tabs and PageSpeed Insights](Dokumentacija/Images/tabs.png)

The initial catalog has five tools in each group. It includes Google Search Console, Bing Webmaster Tools, Yandex Webmaster, Baidu Search Resource Platform, Naver Search Advisor, PageSpeed Insights, Rich Results Test, GTmetrix, Ahrefs Site Audit, W3C Markup Validator, Google Trends, Google Keyword Planner, Ahrefs Keywords Explorer, Semrush Keyword Magic Tool, and AnswerThePublic. See the [catalog and official links](Dokumentacija/Default-Tool-Catalog.md).

### Add or edit a tool

Select **Add tool**, enter a name and an HTTPS URL, and choose an existing category or type a new one. The new link appears in the sidebar. To change or remove a saved tool, right-click it in the sidebar and choose **Edit tool** or **Remove tool**.

![Add a tool dialog](Dokumentacija/Images/add-tool.png)

### Manage categories

Select **Categories** to add a category or delete an empty one. Drag a tool onto another category heading or tool list to move it. Categories containing tools cannot be deleted until their tools are moved or removed.

![Manage categories dialog](Dokumentacija/Images/categories.png)

### Accounts and sign-in

Service sign-in pages may open a new tab. If a provider blocks embedded sign-in, choose **Open in browser** and sign in through your system browser. SeoBrowser does not ask for or store your passwords in its tool catalog.

### About and license

Choose **About** to see the creator information, links, and scrollable MIT license text.

![About SeoBrowser dialog](Dokumentacija/Images/about.png)

## Uninstall and local data

Use **Windows Settings → Apps → Installed apps → SeoBrowser → Uninstall**, or the uninstall shortcut in the Start menu. Program files and shortcuts are removed. Your tools, categories, and WebView2 profile remain under `%LOCALAPPDATA%\SeoBrowser\Data` so they can be used after reinstalling. If you also want to remove personal data, close the app and delete `%LOCALAPPDATA%\SeoBrowser` manually.

Development builds store their data beside the executable under `Code`; installing the release creates a separate user profile and does not automatically copy development data.

## Build from source

Requirements: Visual Studio 2026 with the .NET desktop development workload, .NET 10 SDK, and Windows x64. Open [SeoBrowser.sln](Code/SeoBrowser.sln) in Visual Studio and build `SeoBrowser.App`, or run:

```powershell
dotnet build Code\SeoBrowser.sln -c Release
```

To create the installer, install [Inno Setup 7](https://jrsoftware.org/inno-setup/downloads) and run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Code\Installer\Build-Installer.ps1
```

The script downloads Microsoft's WebView2 offline installer when absent, checks its digital signature, publishes a self-contained win-x64 app, and writes the setup executable under `Code\Installer\Output`. Build artifacts, the downloaded runtime, and browser profiles are excluded from Git. See [installer documentation](Dokumentacija/Installer.md) for details.

## Project layout

| Path | Contents |
| --- | --- |
| `Code/SeoBrowser.App` | WPF application and assets |
| `Code/Installer` | Installer source and build script |
| `Dokumentacija` | Plans, technical notes, change log, screenshots, and canonical MIT license |

## Creator and license

Created by **Petar Tomašević** · [LinkedIn](https://www.linkedin.com/in/petartomasevic/) · [Universal Divination](https://www.universaldivination.com/).

SeoBrowser is released under the [MIT License](LICENSE). Copyright © 2026 Petar Tomašević. The websites opened in SeoBrowser retain their own terms and branding. The WebView2 Runtime and Inno Setup have separate licenses.
