using System.Windows;
using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.WindowApp.Windows.Main;

public partial class MainWindow : Window
{
    public MainWindow(
        INavigationService navigationService,
        PageNavigatorService pageNavigatorService,
        MainWindowViewModel viewModel)
    {
        InitializeComponent();

        navigationService.Initialize(Frame);

        // Legacy navigation service is still used by not-yet-migrated pages.
        pageNavigatorService.Initialize(Frame);

        navigationService.NavigateTo<StartPage>();

        DataContext = viewModel;
    }
}
