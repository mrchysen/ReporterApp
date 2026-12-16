using System.Windows;

namespace ReporterApp.WindowApp.Utils;

public interface IDialogService
{
    bool Confirm(string message, string title);

    void ShowMessage(string message, string title);
}

public class DialogService : IDialogService
{
    public bool Confirm(string message, string title)
        => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

    public void ShowMessage(string message, string title)
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
}
