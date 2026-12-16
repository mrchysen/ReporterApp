using DAL.FileAccess;
using ReporterApp.DAL;
using ReporterApp.WindowApp.Utils;
using System.Windows.Controls;

namespace ReporterApp.WindowApp.Pages.NewDesign.ReportPage;

public partial class ReportPage : Page
{
    public ReportPage(
        ReportPageViewModel viewModel,
        IReportSessionState sessionState,
        ICarsFileReader carsFileReader)
    {
        InitializeComponent();

        if (sessionState.NeedToReadCar)
        {
            var cars = carsFileReader
                .ReadOnlyNumbers(FilesConfiguration.GetCarsNumbersFilePath)
                .Cars ?? [];

            sessionState.SetCars(cars);
        }

        DataContext = viewModel;

        CarIteratorComponent.DataContext = DataContext;
    }
}
