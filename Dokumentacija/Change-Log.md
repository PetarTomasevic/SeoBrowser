# Change log

## GitHub repository preparation

- Added a GitHub landing README in English with installation, use, build, uninstall, attribution, and screenshots of the clean app preview.
- Added a root MIT license copy and `.gitignore` for GitHub. Detailed documentation and screenshot files remain under `Dokumentacija`.
- Captured five screenshots from a clean local preview with no user sign-in: main window, tabs, Add tool, Manage categories, and About.
- Initialized a local `main` Git repository and verified that build outputs, the large bundled Runtime source, .NET caches, WebView2 profiles, and user data are ignored.

## Windows installer

- Added a self-contained win-x64 release package and an Inno Setup installer that defaults to Program Files, creates shortcuts, and registers an uninstall entry in Windows Installed apps.
- Installed builds store the tool catalog and WebView2 profile under the current user's LocalAppData, outside Program Files. Uninstall leaves that data for reinstall; development builds keep their adjacent Data directory.
- Verified `dotnet publish` and Inno Setup compilation. The installer is unsigned and has not yet been installed and uninstalled on a clean Windows machine. See `Installer.md`.
- Bundled Microsoft's signed x64 WebView2 Evergreen Standalone Installer for offline deployment. Setup checks both machine and user Runtime registry versions and installs the bundled Runtime only when absent. Restricted this setup to x64 Windows because the bundled Runtime is x64.

## About and MIT attribution

- Added an About dialog with creator and owner attribution for Petar Tomašević, his LinkedIn profile, Universal Divination, and MIT license information.
- Added the MIT license text under `Dokumentacija/LICENSE.md` and linked it from the documentation index.
- Displayed the complete license in a scrollable, read-only field inside the About dialog. The text is embedded directly from the documentation license file so the two copies cannot drift.
- Matched the license card height to the creator card and made the license scrollbar permanently visible.
- Increased the About window height so the Close button is fully visible below both cards.

## Categories and consistent dialog design

- Added persistent categories, including empty categories, in `categories.json`. The Categories dialog can add a category and delete only a category with zero tools.
- Added category selection or new-category entry to Add/Edit tool. Added drag-and-drop between sidebar categories.
- Applied the Focused Workspace palette and rounded controls to Add/Edit tool and Manage categories dialogs. Restored a visible **New tab** button in the main toolbar.
- An isolated Release build succeeded with zero warnings and errors. The running app was inspected for category display and manager layout before the dialog restyle; live drag-and-drop and the restyled dialogs still need manual verification.
- Restored a visible **New tab** button in the browser toolbar after it had only been available in the tool context menu. Added shared dialog styles for fields, buttons, list rows, and focus states; adjusted the Add/Edit tool dialog height to fit all controls.
- Inspected the main window after the style changes and confirmed the visible New tab button. The final dialog layout was compiled in an isolated Release build with zero warnings and errors; a full manual dialog interaction test remains open.

## Focused Workspace UI

- Implemented the approved light design in WPF: branded header, tool search, grouped 208 px sidebar, selected-item highlight, sidebar collapse, compact browser toolbar, styled tabs, and a primary Add tool action.
- Moved Remove tool to the selected tool's context menu. Added Open in new tab to that menu. The full active URL is available from the domain tooltip.
- Inspected the running Release window at desktop size; the sidebar, toolbar, tabs, and web content rendered correctly. The final Release build succeeded with zero warnings and errors after the search hint and context selection refinement. No live sign-in test was performed.

## Browser tabs and sign-in tabs

- Added a tab strip and **New tab** action for the selected tool. Each tab has its own WebView2 control and a close button.
- Replaced the separate sign-in popup window with a tab using the same WebView2 environment/profile. The provider receives the new tab through `NewWindowRequestedEventArgs.NewWindow`, and `WindowCloseRequested` closes that tab.
- Back, Forward, Refresh, address, and Open in browser now act on the active tab.
- Release build succeeded with zero warnings and errors. Live Yandex sign-in remains unverified.

## Full-size design preview

- Exported the Focused Workspace mockup as a 1440 × 900 PNG so it opens as an image instead of SVG source code. The mock service content is illustrative.

## Design concepts

- Added three interface concepts based on the current application screenshot, with a recommended compact workspace layout. No application UI code was changed.

## Yandex sign-in popup fix

- The Yandex sign-in screenshot showed a `passport.yandex.com/.../social-closer.html` page saying “Please, close this window.” The app previously redirected every `NewWindowRequested` request into the main WebView, breaking popup-based sign-in.
- New HTTPS popups now receive a separate WPF WebView2 window in the same WebView2 environment/profile as the opener. The popup is passed back through `NewWindowRequestedEventArgs.NewWindow`, so the service retains its opener relationship and can close the popup. Empty and `about:blank` initial popup targets are also supported.
- Release build succeeded with zero warnings and errors. A live Yandex account sign-in was not performed, so the complete provider flow remains unverified. Yandex may still apply its own embedded-browser restrictions; use **Open in browser** if it does.
- Reference: [Microsoft WebView2 NewWindowRequested behavior](https://learn.microsoft.com/en-us/microsoft-edge/webview2/reference/winrt/microsoft_web_webview2_core/corewebview2newwindowrequestedeventargs?view=webview2-winrt-1.0.4191.47).

## 2026-12-21 — remaining Croatian labels

- Changed the Add SEO tool field label from `Naziv` to `Name` and the sidebar heading from `SEO ALATI` to `SEO TOOLS` after a screenshot review.
- Release build succeeded with zero warnings and errors. The Debug executable was in use by the running app, so that build could not replace it; restarting from the new build is required to see the corrected labels.

## 2026-12-21 — English language

- Changed application labels, dialogs, status messages, and starter categories to English.
- Translated project documentation and established English as the project language.
- Verification: scanned source and documentation for remaining Croatian UI text; Debug build succeeded with zero warnings and zero errors. Manual UI verification remains open.

## 2026-12-21 — initial Visual Studio project

- Created `D:\SeoBrowser\Code\SeoBrowser.sln` for Visual Studio 2026 and a .NET 10 WPF project.
- Added WebView2, six starter tools, sidebar navigation, browser controls, add/remove, and local JSON storage.
- Placed documentation under `Dokumentacija` and code and build outputs under `Code`.
- The Debug build succeeded with zero warnings and errors. Manual UI and sign-in checks remain open.

Sources: [Visual Studio 2026 and .NET 10](https://learn.microsoft.com/en-us/visualstudio/releases/2026/release-notes?view=vs-2026), [Microsoft WPF guide](https://learn.microsoft.com/dotnet/desktop/wpf/get-started/create-app-visual-studio).
# Default tool catalog expansion

- Expanded the starter catalog from six to fifteen web tools, with five initial links each in Webmaster, Diagnostics, and Research.
- Added a one-time migration for existing installations. It adds only the nine new URLs, avoids duplicate URLs, and preserves existing categories and user changes. A local marker prevents re-adding deleted links on later launches.
- Recorded the selected tools, official URLs, and account limitations in `Default-Tool-Catalog.md`.
- Verified the Release build with zero warnings and errors in `Code\Builds\DefaultCatalog`. Live service sign-in and the existing user profile were not changed during verification.

# Application icon

- Added an original blue shield icon with a gold border, red center, and white S for the application.
- Embedded it in the executable and set it on the main window, tool dialog, and category dialog. Replaced the header placeholder with the matching image.
- Kept the icon source generator and assets under `Code`. The Release build succeeded with zero warnings and errors.

# 3D application icon refresh

- Replaced the flat shield with a modern 3D version that keeps the blue shield, gold trim, red center, and white S.
- Updated the embedded multi-size Windows icon and the matching image in the application header. The icon generator now derives `.ico` sizes from the saved PNG source.
- Verified the normal Release build with zero warnings and errors.

