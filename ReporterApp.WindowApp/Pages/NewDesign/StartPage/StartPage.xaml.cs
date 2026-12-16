using System.Windows.Controls;

namespace ReporterApp.WindowApp.Pages.NewDesign.StartPage;

public partial class StartPage : Page
{
    public StartPage(StartPageViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}
