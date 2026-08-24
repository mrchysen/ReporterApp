using System.Windows.Controls;

namespace ReporterApp.WindowApp.Utils;

public class PageNavigatorService
{
    private Frame? _frame;

    public void Initialize(Frame frame)
        => _frame = frame;

    public void NavigateTo(Page page)
    {
        if (_frame is null)
        {
            throw new InvalidOperationException($"{nameof(PageNavigatorService)} was not initialized with a {nameof(Frame)}.");
        }

        _frame.Content = page;
    }
}
