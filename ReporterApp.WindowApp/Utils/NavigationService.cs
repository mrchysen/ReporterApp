using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace ReporterApp.WindowApp.Utils;

public interface INavigationService
{
    void Initialize(Frame frame);
    void NavigateTo<TPage>() where TPage : Page;
}

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private Frame? _frame;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void Initialize(Frame frame)
        => _frame = frame;

    public void NavigateTo<TPage>() where TPage : Page
    {
        if (_frame is null)
        {
            throw new InvalidOperationException($"{nameof(NavigationService)} was not initialized with a {nameof(Frame)}.");
        }

        _frame.Content = _serviceProvider.GetRequiredService<TPage>();
    }
}
