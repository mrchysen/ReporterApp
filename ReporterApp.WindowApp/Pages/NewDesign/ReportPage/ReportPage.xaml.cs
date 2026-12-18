using System.Windows.Controls;

namespace ReporterApp.WindowApp.Pages.NewDesign.ReportPage;

public partial class ReportPage : Page
{
    public ReportPage(ReportPageViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;

        CarIteratorComponent.DataContext = DataContext;
    }
}
