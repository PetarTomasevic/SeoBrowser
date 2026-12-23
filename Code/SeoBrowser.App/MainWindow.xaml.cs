using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace SeoBrowser;

public partial class MainWindow : Window
{
    private readonly ToolStore _store;
    private readonly CategoryStore _categoryStore;
    private readonly List<ToolEntry> _tools;
    private readonly List<string> _categories;
    private CoreWebView2Environment? _environment;
    private ToolEntry? _selectedTool;
    private ToolEntry? _dragTool;
    private Point _dragStart;
    private bool _updatingSelection;

    private sealed class BrowserTab
    {
        public required TabItem Item { get; init; }
        public required WebView2 View { get; init; }
        public required TextBlock Label { get; init; }
    }

    private BrowserTab? ActiveTab => (BrowserTabs.SelectedItem as TabItem)?.Tag as BrowserTab;

    public MainWindow()
    {
        InitializeComponent();
        var dataPath = AppPaths.DataDirectory;
        _store = new ToolStore(dataPath);
        _categoryStore = new CategoryStore(dataPath);
        try { _tools = _store.Load(); }
        catch (Exception ex)
        {
            _tools = [];
            Status.Text = $"Could not load the tool list: {ex.Message}";
        }
        try { _categories = _categoryStore.Load(_tools); }
        catch (Exception ex)
        {
            _categories = _tools.Select(t => t.Category).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            Status.Text = $"Could not load categories: {ex.Message}";
        }
        RefreshTools();
        Loaded += MainWindow_Loaded;
    }

    private void About_Click(object sender, RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var profile = Path.Combine(AppPaths.DataDirectory, "WebView2Profile");
            _environment = await CoreWebView2Environment.CreateAsync(userDataFolder: profile);
            var first = _tools.FirstOrDefault();
            await CreateTabAsync(first?.Name ?? "New tab", first?.Url);
            _selectedTool = first;
            RefreshTools();
        }
        catch (Exception ex) { Status.Text = $"WebView2 is unavailable: {ex.Message}"; }
    }

    private async Task<BrowserTab> CreateTabAsync(string title, string? url = null)
    {
        if (_environment is null) throw new InvalidOperationException("WebView2 is not ready.");

        var view = new WebView2();
        var label = new TextBlock { Text = title, MaxWidth = 160, TextTrimming = System.Windows.TextTrimming.CharacterEllipsis };
        var close = new Button { Content = "×", ToolTip = "Close tab", Width = 22, Height = 22, Margin = new Thickness(8, 0, 0, 0) };
        var header = new StackPanel { Orientation = Orientation.Horizontal };
        header.Children.Add(label);
        header.Children.Add(close);
        var item = new TabItem { Header = header, Content = view };
        var tab = new BrowserTab { Item = item, View = view, Label = label };
        item.Tag = tab;
        close.Click += (_, _) => CloseTab(tab);
        BrowserTabs.Items.Add(item);
        BrowserTabs.SelectedItem = item;

        try
        {
            await view.EnsureCoreWebView2Async(_environment);
            view.CoreWebView2.NavigationCompleted += (_, args) =>
            {
                if (ActiveTab != tab) return;
                UpdateAddress();
                Status.Text = args.IsSuccess ? "" : "The page could not be loaded. Try again or open it in your browser.";
            };
            view.CoreWebView2.DocumentTitleChanged += (_, _) =>
            {
                var pageTitle = view.CoreWebView2.DocumentTitle;
                if (!string.IsNullOrWhiteSpace(pageTitle))
                {
                    label.Text = pageTitle;
                    if (ActiveTab == tab) ActiveTitle.Text = pageTitle;
                }
            };
            view.CoreWebView2.NewWindowRequested += (_, args) => OpenPopupTab(args);
            view.CoreWebView2.WindowCloseRequested += (_, _) => CloseTab(tab);
            if (url is not null) view.CoreWebView2.Navigate(url);
            return tab;
        }
        catch
        {
            BrowserTabs.Items.Remove(item);
            view.Dispose();
            throw;
        }
    }

    private async void OpenPopupTab(CoreWebView2NewWindowRequestedEventArgs args)
    {
        var deferral = args.GetDeferral();
        BrowserTab? tab = null;
        try
        {
            var allowedTarget = string.IsNullOrEmpty(args.Uri) || args.Uri == "about:blank" ||
                (Uri.TryCreate(args.Uri, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps);
            if (!allowedTarget) { args.Handled = true; return; }

            tab = await CreateTabAsync("Sign in");
            args.NewWindow = tab.View.CoreWebView2;
        }
        catch (Exception)
        {
            args.Handled = true;
            if (tab is not null) CloseTab(tab);
            Status.Text = "The sign-in tab could not open. Try opening the tool in your default browser.";
        }
        finally { deferral.Complete(); }
    }

    private void CloseTab(BrowserTab tab)
    {
        if (!BrowserTabs.Items.Contains(tab.Item)) return;
        var index = BrowserTabs.Items.IndexOf(tab.Item);
        BrowserTabs.Items.Remove(tab.Item);
        tab.View.Dispose();
        if (BrowserTabs.Items.Count > 0)
            BrowserTabs.SelectedIndex = Math.Min(index, BrowserTabs.Items.Count - 1);
        else
        {
            Domain.Text = "";
            ActiveTitle.Text = "New tab";
            Status.Text = "";
        }
    }

    private void UpdateAddress()
    {
        var uri = ActiveTab?.View.Source;
        Domain.Text = uri?.Host ?? "";
        Domain.ToolTip = uri?.AbsoluteUri ?? "";
        ActiveTitle.Text = ActiveTab?.Label.Text ?? "New tab";
    }

    private void BrowserTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source == BrowserTabs) UpdateAddress();
    }

    private void RefreshTools()
    {
        var query = ToolSearch?.Text?.Trim() ?? "";
        CategoriesPanel.ItemsSource = null;
        CategoriesPanel.ItemsSource = _categories.Select(name => new CategoryGroup
        {
            Name = name,
            Tools = _tools.Where(t => string.Equals(t.Category, name, StringComparison.OrdinalIgnoreCase) &&
                (query.Length == 0 || t.Name.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList()
        }).ToList();
        CategoriesPanel.UpdateLayout();
        SelectToolInSidebar(_selectedTool);
    }

    private void ToolSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_categories is not null) RefreshTools();
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match) yield return match;
            foreach (var descendant in FindVisualChildren<T>(child)) yield return descendant;
        }
    }

    private void SelectToolInSidebar(ToolEntry? tool)
    {
        _updatingSelection = true;
        try
        {
            foreach (var list in FindVisualChildren<ListBox>(CategoriesPanel))
                list.SelectedItem = tool is not null && list.Items.Contains(tool) ? tool : null;
        }
        finally { _updatingSelection = false; }
    }

    private static ListBoxItem? FindListItem(DependencyObject? element)
    {
        while (element is not null && element is not ListBoxItem)
            element = VisualTreeHelper.GetParent(element);
        return element as ListBoxItem;
    }

    private void ToolList_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (FindListItem(e.OriginalSource as DependencyObject)?.DataContext is ToolEntry tool)
        {
            _selectedTool = tool;
            SelectToolInSidebar(tool);
        }
    }

    private void ToolList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(CategoriesPanel);
        _dragTool = FindListItem(e.OriginalSource as DependencyObject)?.DataContext as ToolEntry;
    }

    private void ToolList_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (_dragTool is null || e.LeftButton != MouseButtonState.Pressed) return;
        var position = e.GetPosition(CategoriesPanel);
        if (Math.Abs(position.X - _dragStart.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(position.Y - _dragStart.Y) < SystemParameters.MinimumVerticalDragDistance) return;
        var tool = _dragTool;
        _dragTool = null;
        DragDrop.DoDragDrop((DependencyObject)sender, tool, DragDropEffects.Move);
    }

    private void Category_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(typeof(ToolEntry)) && (sender as FrameworkElement)?.DataContext is CategoryGroup
            ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    private void Category_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(typeof(ToolEntry)) is not ToolEntry tool ||
            (sender as FrameworkElement)?.DataContext is not CategoryGroup group ||
            string.Equals(tool.Category, group.Name, StringComparison.OrdinalIgnoreCase)) return;
        tool.Category = group.Name;
        _store.Save(_tools);
        _selectedTool = tool;
        RefreshTools();
        Status.Text = $"Moved {tool.Name} to {group.Name}.";
        e.Handled = true;
    }

    private void Collapse_Click(object sender, RoutedEventArgs e)
    {
        var expanded = SidebarColumn.Width.Value > 60;
        SidebarColumn.Width = new GridLength(expanded ? 48 : 208);
        CategoriesScroll.Visibility = expanded ? Visibility.Collapsed : Visibility.Visible;
        CollapseButton.Content = expanded ? "›" : "‹  Collapse sidebar";
        CollapseButton.ToolTip = expanded ? "Expand sidebar" : "Collapse sidebar";
    }

    private async void ToolList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_updatingSelection || (sender as ListBox)?.SelectedItem is not ToolEntry tool || _environment is null) return;
        try
        {
            _selectedTool = tool;
            SelectToolInSidebar(tool);
            var tab = ActiveTab ?? await CreateTabAsync(tool.Name);
            tab.Label.Text = tool.Name;
            tab.View.CoreWebView2.Navigate(tool.Url);
            Domain.Text = new Uri(tool.Url).Host;
            Domain.ToolTip = tool.Url;
            ActiveTitle.Text = tool.Name;
        }
        catch (Exception ex) { Status.Text = $"Could not open the tool: {ex.Message}"; }
    }

    private async void NewTab_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var tool = _selectedTool;
            await CreateTabAsync(tool?.Name ?? "New tab", tool?.Url);
        }
        catch (Exception ex) { Status.Text = $"Could not open a new tab: {ex.Message}"; }
    }

    private void OpenSelectedInNewTab_Click(object sender, RoutedEventArgs e) => NewTab_Click(sender, e);

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddToolWindow(_categories) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Result is null) return;
        if (HasDuplicateUrl(dialog.Result))
        {
            Status.Text = "A tool with this URL already exists.";
            return;
        }
        EnsureCategory(dialog.Result.Category);
        _tools.Add(dialog.Result);
        _store.Save(_tools);
        RefreshTools();
        _selectedTool = dialog.Result;
        SelectToolInSidebar(dialog.Result);
        NavigateSelectedTool(dialog.Result);
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedTool is not ToolEntry tool) return;
        var dialog = new AddToolWindow(_categories, tool) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Result is null) return;
        if (HasDuplicateUrl(dialog.Result, tool.Id))
        {
            Status.Text = "A tool with this URL already exists.";
            return;
        }
        EnsureCategory(dialog.Result.Category);
        var index = _tools.IndexOf(tool);
        _tools[index] = dialog.Result;
        _store.Save(_tools);
        _selectedTool = dialog.Result;
        RefreshTools();
        SelectToolInSidebar(dialog.Result);
        NavigateSelectedTool(dialog.Result);
    }

    private void EnsureCategory(string category)
    {
        if (_categories.Contains(category, StringComparer.OrdinalIgnoreCase)) return;
        _categories.Add(category);
        _categoryStore.Save(_categories);
    }

    private void ManageCategories_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new CategoriesWindow(_categories, _tools) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        _categories.Clear();
        _categories.AddRange(dialog.Categories);
        _categoryStore.Save(_categories);
        RefreshTools();
    }

    private void NavigateSelectedTool(ToolEntry tool)
    {
        if (ActiveTab is not BrowserTab tab) return;
        tab.Label.Text = tool.Name;
        tab.View.CoreWebView2.Navigate(tool.Url);
        Domain.Text = new Uri(tool.Url).Host;
        Domain.ToolTip = tool.Url;
        ActiveTitle.Text = tool.Name;
    }

    private bool HasDuplicateUrl(ToolEntry candidate, Guid? excludingId = null) =>
        _tools.Any(t => t.Id != excludingId &&
            string.Equals(t.Url.TrimEnd('/'), candidate.Url.TrimEnd('/'), StringComparison.OrdinalIgnoreCase));

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedTool is not ToolEntry tool) return;
        if (MessageBox.Show($"Remove '{tool.Name}' from the list?", "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        _tools.Remove(tool);
        _store.Save(_tools);
        _selectedTool = null;
        RefreshTools();
    }

    private void Back_Click(object sender, RoutedEventArgs e) { if (ActiveTab?.View.CanGoBack == true) ActiveTab.View.GoBack(); }
    private void Forward_Click(object sender, RoutedEventArgs e) { if (ActiveTab?.View.CanGoForward == true) ActiveTab.View.GoForward(); }
    private void Reload_Click(object sender, RoutedEventArgs e) => ActiveTab?.View.CoreWebView2?.Reload();
    private void External_Click(object sender, RoutedEventArgs e)
    {
        var value = ActiveTab?.View.Source?.AbsoluteUri ?? Domain.ToolTip?.ToString();
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps)
            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
    }
}
