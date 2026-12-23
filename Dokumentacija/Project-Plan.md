# SeoBrowser project plan

Date: 2026-12-21. Target: Visual Studio 2026 with the .NET desktop development workload and .NET 10 SDK. Estimated local MVP effort: 6–10 working days; this is not a delivery commitment.

| Phase | Work | Acceptance |
|---|---|---|
| 1. Foundation (1 day) | WPF solution, WebView2, project structure, starter catalog | App launches and displays a public tool. |
| 2. Navigation (1–2 days) | Sidebar, selection, address, Back/Forward/Refresh, external browser | Each item opens its URL; navigation works. |
| 3. Tool management (1–2 days) | Add/edit/remove, validation, ordering, persistence | A new item appears immediately and survives restart. |
| 4. Reliability (1–2 days) | Navigation errors, blocked sign-in, new windows, safe writes | Errors do not erase the catalog; external opening works. |
| 5. Verification (2–3 days) | Storage tests, manual service matrix, keyboard and accessibility review | Results are recorded; blocking issues are resolved. |

## Current status

The solution builds. The Focused Workspace interface, grouped sidebar, tool search, collapsible sidebar, tab navigation, add/edit/remove, and JSON persistence are implemented. Users can create and delete empty categories and drag tools between categories. Provider popup requests open as tabs in the same WebView2 profile. Ordering within a category, recovery, restoring defaults, automated tests, and manual service checks remain open.

## Verification

1. Recheck starter URLs and public pages.
2. Verify WebView2 Runtime, navigation, and restart on Windows.
3. Test sign-in with owned test accounts only; record whether each service requires an external browser.
4. Test invalid URLs, duplicates, offline mode, redirects, and new windows.
5. Test keyboard navigation, focus, accessible labels, and minimum window size.

## Product decisions

- All application text and documentation are in English.
- The app supports multiple tabs. A selected tool can open in a new tab; provider sign-in popups also open as tabs.
- Built-in entries may be removed; a future Restore defaults action adds missing entries without removing user entries.
- During development, data and build artifacts remain under `D:\SeoBrowser\Code`.

Possible later work: tabs, groups, favorites, catalog import/export, separate profiles, more references, and API integrations.
