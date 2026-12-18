using Microsoft.Win32;

namespace ReporterApp.WindowApp.Utils;

public interface IFileDialogService
{
    string? PickOpenFile(string initialDirectory, string filter);
}

public class FileDialogService : IFileDialogService
{
    public string? PickOpenFile(string initialDirectory, string filter)
    {
        OpenFileDialog fileDialog = new()
        {
            InitialDirectory = initialDirectory,
            Filter = filter
        };

        return fileDialog.ShowDialog() == true ? fileDialog.FileName : null;
    }
}
