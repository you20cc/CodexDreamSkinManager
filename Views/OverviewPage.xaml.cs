using CodexDreamSkinManager.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;

namespace CodexDreamSkinManager.Views;

public sealed partial class OverviewPage : Page, IStatusPage
{
    private bool _paused;
    private bool _busy;
    private string? _previewImagePath;

    public OverviewPage()
    {
        InitializeComponent();
        NavigationCacheMode = Microsoft.UI.Xaml.Navigation.NavigationCacheMode.Required;
        _ = RefreshAsync();
    }

    public async Task RefreshAsync()
    {
        var snap = await AppServices.Status.ReadAsync();
        OverviewThemeNameText.Text = snap.ActiveThemeName ?? "未初始化";
        _paused = snap.Paused;
        await SetPreviewAsync(snap.ActiveImagePath);
    }

    private async void OnStartClick(object sender, RoutedEventArgs e)
    {
        await RunAsync(() => AppServices.PowerShell.RunScriptAsync(
            "start-dream-skin.ps1", new[] { "-RestartExisting" }));
    }

    private void OnEditThemeClick(object sender, RoutedEventArgs e)
        => (App.MainWindow as MainWindow)?.NavigateToThemeEditor();

    private void OnOpenActionsClick(object sender, RoutedEventArgs e)
        => (App.MainWindow as MainWindow)?.NavigateTo("actions");

    private async Task RunAsync(Func<Task<CommandResult>> action)
    {
        SetBusy(true);
        try
        {
            var result = await action();
            StartStatusText.Text = result.Ok
                ? "皮肤启动命令已完成。"
                : FormatResult(result);
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            StartStatusText.Text = "启动失败：" + ex.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private static string FormatResult(CommandResult result)
    {
        var detail = string.IsNullOrWhiteSpace(result.Stderr) ? result.Stdout : result.Stderr;
        return string.IsNullOrWhiteSpace(detail)
            ? $"启动失败（退出码 {result.Code}）。"
            : $"启动失败（退出码 {result.Code}）：{detail.Trim()}";
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        StartButton.IsEnabled = !busy;
        EditThemeButton.IsEnabled = !busy;
        OpenActionsButton.IsEnabled = !busy;
    }

    private async Task SetPreviewAsync(string? imagePath)
    {
        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
        {
            PreviewImage.Source = null;
            _previewImagePath = null;
            PreviewPlaceholder.Visibility = Visibility.Visible;
            return;
        }
        // 路径未变则跳过，避免重复解码图片
        if (string.Equals(_previewImagePath, imagePath, StringComparison.OrdinalIgnoreCase))
            return;
        _previewImagePath = imagePath;
        PreviewPlaceholder.Visibility = Visibility.Collapsed;
        var bitmap = new BitmapImage { DecodePixelWidth = 800 };
        using (var stream = File.OpenRead(imagePath))
        {
            await bitmap.SetSourceAsync(stream.AsRandomAccessStream());
        }
        PreviewImage.Source = bitmap;
    }

}
