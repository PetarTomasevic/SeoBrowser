namespace SeoBrowser;

public sealed class ToolEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public string Category { get; set; } = "My tools";
    public bool IsBuiltIn { get; set; }
    public override string ToString() => Name;
}
