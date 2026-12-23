using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Navigation;

namespace SeoBrowser;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        using var stream = typeof(AboutWindow).Assembly.GetManifestResourceStream("SeoBrowser.LICENSE.md");
        using var reader = new StreamReader(stream ?? throw new InvalidOperationException("The MIT license resource is missing."));
        LicenseText.Text = reader.ReadToEnd();
    }

    private void Link_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
