using System.Windows;
using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.WindowApp.Windows.Main;

public partial class MainWindow : Window
{
    public MainWindow(
        INavigationService navigationService,
        MainWindowViewModel viewModel)
    {
        InitializeComponent();

        navigationService.Initialize(Frame);

        navigationService.NavigateTo<StartPage>();

        DataContext = viewModel;
    }
}
