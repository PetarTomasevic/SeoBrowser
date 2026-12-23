# SeoBrowser MVP technical specification

Date: 2026-12-21. Target: local Windows desktop application in Visual Studio 2026.

## Platform and architecture

- C# 14, WPF, and .NET 10 (`net10.0-windows`).
- `Microsoft.Web.WebView2.Wpf` for rendering; WebView2 Evergreen Runtime is required.
- A small MVVM-oriented structure with services for the catalog, persistence, URL validation, and external-browser opening. Each tab owns a WebView2 instance sharing one environment/profile.
- The app displays existing web services. It does not scrape their DOM or use their APIs.
- The initial project uses WebView2 NuGet package 1.0.3856.49 from the local cache. Update and verify it before release packaging.

## Interface

The window has a 208 px collapsible sidebar and a main web area. Sidebar groups are Webmaster, Diagnostics, Research, Regional, and My tools; the header includes tool search, Categories, and Add tool. The main toolbar shows Back, Forward, Refresh, New tab, the active page title and domain, and Open in browser. A tab strip sits above the web view. Selecting a tool loads it in the active tab; its context menu offers Open in new tab, Edit tool, and Remove tool. The full active URL is available as a tooltip on the domain. A custom URL is entered in the Add tool dialog.

## Data

`ToolEntry` contains `Id`, `Name`, `Url`, `Category`, `SortOrder`, `IsBuiltIn`, and optional `ReferenceUrl`. The planned catalog format is a versioned JSON document with `schemaVersion` and `tools`. First launch creates defaults; subsequent launches read user changes. Writes use a temporary file and atomic replacement. A corrupt file is preserved and the user is offered recovery. These last features are planned and not yet fully implemented.

Development data stays under `D:\SeoBrowser\Code`. The installed app uses `%LOCALAPPDATA%\SeoBrowser\Data` for its catalog, categories, and WebView2 profile; an `installed.marker` file distinguishes the installed build from development builds. WebView2 profile data is separate from the tool catalog. The catalog contains no passwords, cookies, or tokens.

Category names are stored in `categories.json` so empty categories persist. On first launch, the built-in categories are created. Existing tool categories are merged into the list when loading older data. Category changes use a temporary file before replacing the stored JSON.

## Tool management

- Require a name of at most 80 characters and an absolute HTTPS URL. Reject invalid URLs and URLs containing user information.
- Additions appear immediately without restart. Editing changes name, URL, and category. Removal requires confirmation and only deletes the local catalog entry.
- Reject duplicate normalized URLs. Restore defaults adds missing built-in entries without removing custom entries.
- The Add/Edit tool dialog lets users select an existing category or type a new one. The Categories dialog creates categories and permits deletion only when the category has zero tools. Empty categories remain visible in the sidebar.
- Dragging a tool onto another category header or a tool in that category changes its category and saves the tool list. This does not reorder tools within a category.

## Browser behavior

- Initialize WebView2 once with an explicit profile folder. Do not execute non-HTTPS external schemes automatically.
- Handle WebView2 new-window requests as new tabs in the same environment/profile. Pass the new tab's CoreWebView2 to `NewWindowRequestedEventArgs.NewWindow` so the provider retains its opener relationship. Close the tab on `WindowCloseRequested`. Show a clear message and external-browser action on navigation failure.
- Validate HTTPS before opening a URL through the operating system. Never assemble a shell command from the URL.
- Do not inject scripts into providers, intercept cookies or OAuth tokens, or save passwords in JSON. Use the external browser when embedded sign-in is blocked.

## Acceptance criteria

| ID | Scenario | Expected result |
|---|---|---|
| F1 | First launch | Built-in tools are visible with valid URLs. |
| F2 | Select a tool | Its page opens and the sidebar item is highlighted. |
| F3 | Add a tool | A new valid HTTPS URL creates a button immediately. |
| F4 | Restart | Custom tools and their order persist. |
| F5 | Edit/remove | The change is immediate and persists. |
| F6 | Invalid URL | Input is rejected without changing saved data. |
| F7 | Unavailable page | Clear error, retry, and external opening. |
| F8 | Blocked sign-in | External-browser option without bypassing restrictions. |
| F9 | Open in new tab | The selected tool opens in a separate tab and the original tab remains. |
| F10 | Popup-based sign-in | The provider's popup opens as a tab and can close itself after completion. |
| F11 | Category management | Empty categories can be added and deleted; nonempty categories cannot be deleted. |
| F12 | Drag between categories | Dropping a tool onto another category moves it and persists after restart. |

The WPF UI should remain responsive, keyboard accessible, and usable at the minimum window size. Logs must not contain URL parameters that could carry tokens. Automated tests should cover URL validation, duplicates, persistence, and corrupt-file recovery. Manual Windows tests must cover WebView2 navigation and provider sign-in; results are valid only for the tested date, Runtime version, and account.

## Technical sources

- [Microsoft: WebView2 in WPF](https://learn.microsoft.com/en-us/microsoft-edge/webview2/get-started/wpf)
- [Microsoft: WebView2 distribution](https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/distribution)
- [Microsoft: embedded authentication limits](https://learn.microsoft.com/en-us/windows/apps/develop/ui/controls/webview2)
- [Google: supported browsers for sign-in](https://support.google.com/accounts/answer/7675428)
