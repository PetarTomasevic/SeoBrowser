using System.Windows;
using System.Windows.Controls;

namespace SeoBrowser;

public partial class CategoriesWindow : Window
{
    private readonly List<ToolEntry> _tools;
    public List<string> Categories { get; }

    public CategoriesWindow(IEnumerable<string> categories, IEnumerable<ToolEntry> tools)
    {
        InitializeComponent();
        Categories = [.. categories];
        _tools = [.. tools];
        Refresh();
    }

    private void Refresh()
    {
        CategoryList.ItemsSource = null;
        CategoryList.ItemsSource = Categories.Select(name => new CategoryRow
        {
            Name = name,
            ToolCount = _tools.Count(t => string.Equals(t.Category, name, StringComparison.OrdinalIgnoreCase))
        }).ToList();
        DeleteButton.IsEnabled = false;
    }

    public sealed class CategoryRow
    {
        public required string Name { get; init; }
        public int ToolCount { get; init; }
        public override string ToString() => $"{Name} ({ToolCount})";
    }

    private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        DeleteButton.IsEnabled = CategoryList.SelectedItem is CategoryRow { ToolCount: 0 };
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var name = NewCategoryName.Text.Trim();
        if (name.Length is < 1 or > 40)
        {
            ErrorText.Text = "Enter a name of up to 40 characters.";
            return;
        }
        if (Categories.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            ErrorText.Text = "This category already exists.";
            return;
        }
        Categories.Add(name);
        NewCategoryName.Clear();
        ErrorText.Text = "";
        Refresh();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (CategoryList.SelectedItem is not CategoryRow row) return;
        if (row.ToolCount != 0)
        {
            ErrorText.Text = "Move or remove all tools before deleting this category.";
            return;
        }
        Categories.Remove(row.Name);
        ErrorText.Text = "";
        Refresh();
    }

    private void Done_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
