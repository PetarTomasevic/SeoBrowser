using System.IO;
using System.Text.Json;

namespace SeoBrowser;

public sealed class ToolStore
{
    private readonly string _path;
    private readonly string _catalogMarkerPath;

    public ToolStore(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _path = Path.Combine(dataDirectory, "tools.json");
        _catalogMarkerPath = Path.Combine(dataDirectory, "default-catalog-v2.marker");
    }

    public List<ToolEntry> Load()
    {
        if (!File.Exists(_path))
        {
            File.WriteAllText(_catalogMarkerPath, "2");
            return Defaults();
        }
        var tools = JsonSerializer.Deserialize<List<ToolEntry>>(File.ReadAllText(_path));
        if (tools is null) throw new InvalidDataException("The tool list is empty or invalid.");

        if (!File.Exists(_catalogMarkerPath))
        {
            var existingUrls = new HashSet<string>(tools.Select(tool => tool.Url.TrimEnd('/')), StringComparer.OrdinalIgnoreCase);
            foreach (var tool in ExpandedDefaults())
            {
                if (existingUrls.Add(tool.Url.TrimEnd('/'))) tools.Add(tool);
            }

            Save(tools);
            File.WriteAllText(_catalogMarkerPath, "2");
        }

        return tools;
    }

    public void Save(IReadOnlyCollection<ToolEntry> tools)
    {
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(tools, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, _path, true);
    }

    private static List<ToolEntry> Defaults() =>
    [
        new() { Name = "Google Search Console", Url = "https://search.google.com/search-console", Category = "Webmaster", IsBuiltIn = true },
        new() { Name = "Bing Webmaster Tools", Url = "https://www.bing.com/webmasters", Category = "Webmaster", IsBuiltIn = true },
        new() { Name = "Yandex Webmaster", Url = "https://webmaster.yandex.com", Category = "Webmaster", IsBuiltIn = true },
        new() { Name = "PageSpeed Insights", Url = "https://pagespeed.web.dev", Category = "Diagnostics", IsBuiltIn = true },
        new() { Name = "Rich Results Test", Url = "https://search.google.com/test/rich-results", Category = "Diagnostics", IsBuiltIn = true },
        new() { Name = "Google Trends", Url = "https://trends.google.com/trends", Category = "Research", IsBuiltIn = true },
        .. ExpandedDefaults()
    ];

    private static List<ToolEntry> ExpandedDefaults() =>
    [
        new() { Name = "Baidu Search Resource Platform", Url = "https://ziyuan.baidu.com", Category = "Webmaster", IsBuiltIn = true },
        new() { Name = "Naver Search Advisor", Url = "https://searchadvisor.naver.com", Category = "Webmaster", IsBuiltIn = true },
        new() { Name = "GTmetrix", Url = "https://gtmetrix.com", Category = "Diagnostics", IsBuiltIn = true },
        new() { Name = "Ahrefs Site Audit", Url = "https://ahrefs.com/site-audit", Category = "Diagnostics", IsBuiltIn = true },
        new() { Name = "W3C Markup Validator", Url = "https://validator.w3.org", Category = "Diagnostics", IsBuiltIn = true },
        new() { Name = "Google Keyword Planner", Url = "https://ads.google.com/home/tools/keyword-planner/", Category = "Research", IsBuiltIn = true },
        new() { Name = "Ahrefs Keywords Explorer", Url = "https://ahrefs.com/keywords-explorer", Category = "Research", IsBuiltIn = true },
        new() { Name = "Semrush Keyword Magic Tool", Url = "https://www.semrush.com/analytics/keywordmagic/", Category = "Research", IsBuiltIn = true },
        new() { Name = "AnswerThePublic", Url = "https://answerthepublic.com", Category = "Research", IsBuiltIn = true }
    ];
}
