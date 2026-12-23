# Default tool catalog

The starter catalog contains five links in each category. These are curated, recognizable web tools rather than a measured popularity ranking. Some services require an account or paid plan, and some sign-in flows may require **Open in browser**.

| Category | Tool | Purpose |
| --- | --- | --- |
| Webmaster | [Google Search Console](https://search.google.com/search-console/about) | Google search presence |
| Webmaster | [Bing Webmaster Tools](https://www.bing.com/webmasters/about) | Bing search presence |
| Webmaster | [Yandex Webmaster](https://webmaster.yandex.com/welcome/) | Yandex search presence |
| Webmaster | [Baidu Search Resource Platform](https://ziyuan.baidu.com) | Baidu search presence |
| Webmaster | [Naver Search Advisor](https://searchadvisor.naver.com) | Naver search presence |
| Diagnostics | [PageSpeed Insights](https://pagespeed.web.dev/) | Performance and Core Web Vitals |
| Diagnostics | [Rich Results Test](https://search.google.com/test/rich-results) | Structured data eligibility |
| Diagnostics | [GTmetrix](https://gtmetrix.com/) | Page performance analysis |
| Diagnostics | [Ahrefs Site Audit](https://ahrefs.com/site-audit) | Technical SEO audit |
| Diagnostics | [W3C Markup Validator](https://validator.w3.org/) | HTML markup validation |
| Research | [Google Trends](https://trends.google.com/trends/) | Search interest trends |
| Research | [Google Keyword Planner](https://ads.google.com/home/tools/keyword-planner/) | Keyword discovery |
| Research | [Ahrefs Keywords Explorer](https://ahrefs.com/keywords-explorer) | Keyword analysis |
| Research | [Semrush Keyword Magic Tool](https://www.semrush.com/analytics/keywordmagic/) | Keyword ideas |
| Research | [AnswerThePublic](https://answerthepublic.com/) | Search questions and topics |

## Existing installations

The first launch of this release adds the nine new links to an existing `tools.json` once. It matches existing links by URL, so an already saved copy is not duplicated. Existing names, categories, links, and user moves are preserved. The six previous defaults are not restored if the user deleted them. A local marker prevents deleted new links from being added again on later launches.
