using System.IO;
using System.Text.Json;

namespace SeoBrowser;

public sealed class CategoryStore
{
    private readonly string _path;

    public CategoryStore(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _path = Path.Combine(dataDirectory, "categories.json");
    }

    public List<string> Load(IEnumerable<ToolEntry> tools)
    {
        var categories = File.Exists(_path)
            ? JsonSerializer.Deserialize<List<string>>(File.ReadAllText(_path))
                ?? throw new InvalidDataException("The category list is invalid.")
            : new List<string> { "Webmaster", "Diagnostics", "Research", "My tools" };

        foreach (var category in tools.Select(t => t.Category))
        {
            if (!categories.Contains(category, StringComparer.OrdinalIgnoreCase))
                categories.Add(category);
        }
        return categories;
    }

    public void Save(IReadOnlyCollection<string> categories)
    {
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, _path, true);
    }
}
