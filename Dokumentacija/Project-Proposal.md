# SeoBrowser project proposal

Date: 2026-12-21. Status: MVP proposal.

SeoBrowser is a small C# and WPF Windows application. The left sidebar lists SEO tools; the right side displays the selected service through WebView2. Users can add, edit, or remove their own HTTPS links. The product provides a convenient workspace for existing services; it does not recreate their reports.

## Starter catalog

| Group | Tool | URL | MVP |
|---|---|---|---|
| Webmaster | Google Search Console | https://search.google.com/search-console | Yes |
| Webmaster | Bing Webmaster Tools | https://www.bing.com/webmasters | Yes |
| Webmaster | Yandex Webmaster | https://webmaster.yandex.com | Yes |
| Diagnostics | PageSpeed Insights | https://pagespeed.web.dev | Yes |
| Diagnostics | Google Rich Results Test | https://search.google.com/test/rich-results | Yes |
| Research | Google Trends | https://trends.google.com/trends | Yes |
| Regional | Baidu Search Resource Platform | https://ziyuan.baidu.com | Optional |
| Regional | Naver Search Advisor | https://searchadvisor.naver.com | Optional |

This is a practical starter list, not a measured popularity ranking. Regional services are optional. URLs and sign-in policies may change, so the catalog remains editable.

## MVP scope

- One window with a sidebar and multiple browser tabs; one tab is active at a time.
- Built-in catalog and persistent local custom links.
- Add, edit, remove, and reorder tools with name and HTTPS URL validation.
- New tab, Back, Forward, Refresh, current address, and Open in browser.
- Clear navigation and sign-in failure messages.
- Links to official help pages for built-in tools.

Automated SEO audits, report scraping, API aggregation, application-managed passwords, automatic sign-in, publishing, synchronization, and a custom rendering engine are outside the MVP.

## Key limitation

Some providers block sign-in inside embedded browsers. [Google explicitly lists embedded browsers as a possible cause](https://support.google.com/accounts/answer/7675428). SeoBrowser will provide an external-browser action and will not intercept tokens or bypass provider controls. Successful sign-in for every service is not guaranteed.

## Success criterion

A user can launch the app, open built-in tools, add a service and see it immediately in the sidebar, restart without losing the list, and open any tool in the default browser. Loading and sign-in results are recorded per service during manual verification.

## Sources

- [Google Search Console](https://search.google.com/search-console/about)
- [Bing Webmaster Tools](https://www.bing.com/webmasters/about)
- [Yandex Webmaster](https://webmaster.yandex.com/welcome/)
- [Baidu Search Resource Platform](https://ziyuan.baidu.com/college/articleinfo?id=3329)
- [Naver Search Advisor](https://searchadvisor.naver.com/)
- [PageSpeed Insights](https://pagespeed.web.dev/)
- [Rich Results Test](https://search.google.com/test/rich-results)
- [Google Trends](https://trends.google.com/trends/)
