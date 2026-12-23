using System.Windows;

namespace SeoBrowser;

public partial class AddToolWindow : Window
{
    private readonly ToolEntry? _editing;
    public ToolEntry? Result { get; private set; }

    public AddToolWindow(IEnumerable<string> categories, ToolEntry? editing = null)
    {
        InitializeComponent();
        _editing = editing;
        foreach (var category in categories.Distinct(StringComparer.OrdinalIgnoreCase))
            ToolCategory.Items.Add(category);
        if (editing is not null)
        {
            Title = "Edit SEO tool";
            DialogHeading.Text = "Edit tool";
            SaveButton.Content = "Save";
            ToolName.Text = editing.Name;
            ToolUrl.Text = editing.Url;
            ToolCategory.Text = editing.Category;
        }
        else ToolCategory.Text = "My tools";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var name = ToolName.Text.Trim();
        var url = ToolUrl.Text.Trim();
        var category = ToolCategory.Text.Trim();
        if (name.Length is < 1 or > 80 || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(uri.UserInfo))
        {
            ErrorText.Text = "Enter a name (up to 80 characters) and a valid HTTPS URL.";
            return;
        }
        if (category.Length is < 1 or > 40)
        {
            ErrorText.Text = "Enter a category (up to 40 characters).";
            return;
        }

        var existingCategory = ToolCategory.Items.Cast<string>()
            .FirstOrDefault(c => string.Equals(c, category, StringComparison.OrdinalIgnoreCase));
        Result = new ToolEntry
        {
            Id = _editing?.Id ?? Guid.NewGuid(),
            IsBuiltIn = _editing?.IsBuiltIn ?? false,
            Name = name,
            Url = uri.AbsoluteUri,
            Category = existingCategory ?? category
        };
        DialogResult = true;
    }
}
