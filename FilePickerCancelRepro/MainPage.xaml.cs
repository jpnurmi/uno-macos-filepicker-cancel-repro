using Windows.Storage.Pickers;

namespace FilePickerCancelRepro;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    private async void OnPickClicked(object sender, RoutedEventArgs e)
    {
        ResultText.Text = "Opening picker...";
        try
        {
            var picker = new FileOpenPicker { ViewMode = PickerViewMode.List };
            picker.FileTypeFilter.Add("*");

            var files = await picker.PickMultipleFilesAsync();
            ResultText.Text = files is null || files.Count == 0
                ? "Cancelled / no files."
                : $"Picked {files.Count} file(s): {string.Join(", ", files.Select(f => f.Name))}";
        }
        catch (Exception ex)
        {
            ResultText.Text = $"{ex.GetType().FullName}: {ex.Message}\n{ex.StackTrace}";
        }
    }
}
