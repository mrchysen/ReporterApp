using System.Windows;

namespace ReporterApp.WindowApp.Utils;

public interface IClipboardService
{
    void SetText(string text);
}

public class ClipboardService : IClipboardService
{
    public void SetText(string text)
        => Clipboard.SetText(text);
}
