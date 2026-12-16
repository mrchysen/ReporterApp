using System.Windows.Controls;

namespace ReporterApp.WindowApp.Pages.NewDesign.CarGroupsPage;

public partial class CarGroupsPage : Page
{
    public CarGroupsPage(CarGroupsViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}
