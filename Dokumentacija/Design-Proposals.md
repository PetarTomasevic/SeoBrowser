# SeoBrowser design proposals

Date: 2026-12-21. Status: Concept A has been implemented in the WPF application. The mockup remains an illustrative design reference; third-party web pages retain their own appearance.

## Problems visible in the current window

- The native default controls make the toolbar and buttons look unrelated to the web content.
- The 240 px tool list is mostly empty, but still takes space from dashboards with wide layouts.
- The full URL occupies its own tall row, reducing the browser viewport.
- Add and Remove have equal visual weight, although Add is common and Remove is destructive.
- The sidebar has no clear grouping, tool icons, or active-state treatment.

All three concepts preserve a normal WebView2 content area. The app does not restyle third-party websites.

## Concept A — Focused Workspace (recommended)

[Open the full-size PNG mockup](Focused-Workspace-Mockup.png). The service page in the mockup is illustrative, not a screenshot of a real Yandex account.

**Character:** quiet, professional, light. Slate text, white surfaces, blue accent, subtle borders.

```text
┌─────────────────────────────────────────────────────────────────────┐
│  ◈ SeoBrowser       Search tools...                + Add    •••      │
├──────────────────┬──────────────────────────────────────────────────┤
│  WORKSPACE       │  ‹   ›   ↻  Yandex Webmaster    Open externally │
│  ● Google Search │  webmaster.yandex.com                         │
│    Bing          ├──────────────────────────────────────────────────┤
│    Yandex        │                                                  │
│                  │            Selected service website             │
│  DIAGNOSTICS     │                                                  │
│    PageSpeed     │                                                  │
│    Rich Results  │                                                  │
│                  │                                                  │
│  RESEARCH        │                                                  │
│    Trends        │                                                  │
│                  │                                                  │
│  MY TOOLS        │                                                  │
│    Ahrefs        │                                                  │
│                  │                                                  │
│  ‹ Collapse      │                                                  │
└──────────────────┴──────────────────────────────────────────────────┘
```

- Sidebar width: 208 px, collapsible to a 56 px icon rail. Group headers are small and low contrast. Selected item has a tinted background and a 3 px accent bar.
- One compact 52 px browser toolbar. Show the service name prominently and the domain underneath. The complete URL appears on hover or when copied, instead of occupying a full row.
- Include a compact tab strip and a New tab action. Provider sign-in requests open as temporary tabs, not separate desktop windows.
- Add is a primary action in the top header. Rename/remove live in an item context menu, with confirmation for removal.
- Colors: background `#F7F9FC`, surface `#FFFFFF`, text `#152238`, accent `#2563EB`, border `#E2E8F0`.

## Concept B — Dark Analyst

**Character:** dark application chrome around the service page. Useful when switching among several dashboards, but high contrast between dark chrome and bright websites can feel abrupt.

```text
┌─────────────────────────────────────────────────────────────────────┐
│  SeoBrowser  /  Yandex Webmaster                    + Tool   ⚙      │
├──────────────┬──────────────────────────────────────────────────────┤
│  SEARCH      │  ‹  ›  ↻  webmaster.yandex.com     ↗ Open outside  │
│  Google      ├──────────────────────────────────────────────────────┤
│  Bing        │                                                      │
│  ▌ Yandex    │               Selected service website             │
│              │                                                      │
│  AUDIT       │                                                      │
│  PageSpeed   │                                                      │
│  Rich Results│                                                      │
│              │                                                      │
│  CUSTOM      │                                                      │
│  Ahrefs      │                                                      │
└──────────────┴──────────────────────────────────────────────────────┘
```

- Sidebar: 192 px, charcoal `#111827`; selected item in `#1F2937` with cyan `#38BDF8` accent.
- Toolbar: dark `#18212F`, compact controls with generous hit areas, domain label, clear external-open action.
- A theme switch would change only app chrome; websites keep their own themes.

## Concept C — Minimal Browser

**Character:** maximum space for the website. A narrow icon rail and a single toolbar. Best for one experienced user, but tool names are less visible until the rail expands.

```text
┌─────────────────────────────────────────────────────────────────────┐
│  ☰  ‹  ›  ↻  Yandex Webmaster      webmaster.yandex.com      ↗    │
├──────┬──────────────────────────────────────────────────────────────┤
│  G   │                                                              │
│  B   │                                                              │
│  Y   │                 Selected service website                     │
│  ─   │                                                              │
│  P   │                                                              │
│  R   │                                                              │
│  ─   │                                                              │
│  +   │                                                              │
└──────┴──────────────────────────────────────────────────────────────┘
```

- Rail: 56 px, expands to 224 px from a menu button or keyboard shortcut. Tooltips show full names.
- Single 48 px toolbar. No permanent URL row.
- Add opens a small dialog. Manage tools opens a separate panel rather than placing a destructive button at the bottom of the rail.

## Recommendation

Build Concept A first. It fixes the wasted space and gives each tool a clear identity while retaining visible names. Its sidebar can collapse when a service needs more width. Concept C can be offered later as the collapsed state of A; Concept B can become an optional theme.

## Implementation details shared by all concepts

- Keep all application labels in English.
- Use WPF styles/resources for app chrome; keep the WebView2 content untouched.
- Maintain at least 40 × 40 px hit targets and visible keyboard focus.
- Show loading and navigation errors in a slim status area, not as a permanent empty row.
- Keep provider popups as separate windows with the same WebView2 profile, as required for popup-based sign-in.
- Test at 1280 × 720, 1920 × 1080, and 125%/150% Windows display scaling. The website viewport should remain usable at the minimum window size.
