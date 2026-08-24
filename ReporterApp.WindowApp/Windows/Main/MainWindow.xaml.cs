using System.Windows;
using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.WindowApp.Windows.Main;

public partial class MainWindow : Window
{
    private PageNavigatorService _pageNavigationService;
    private ViewModelMediator _mediator;

    public MainWindow(PageNavigatorService pageNavigationService, ViewModelMediator mediator)
    {
        InitializeComponent();

        _pageNavigationService = pageNavigationService;
        _mediator = mediator;

        _pageNavigationService.Initialize(Frame);
        _pageNavigationService.NavigateTo(new StartPage(_mediator));

        DataContext = _mediator.MainWindowViewModel;
    }
}