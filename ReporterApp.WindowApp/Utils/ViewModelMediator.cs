using CommunityToolkit.Mvvm.Messaging;
using ReporterApp.Core.Reports;
using ReporterApp.WindowApp.Pages.NewDesign.FileManagementPage;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;

namespace ReporterApp.WindowApp.Utils;

public interface IViewModelMediator
{
    ReportPageViewModel ReportPageViewModel { get; }
    FileManagementPageViewModel FileManagementPageViewModel { get; }

    void SetReportBuilder(IReportBuilder builder);
    void SetCars(List<Car> cars, bool withReset = false);
    void SetOpenReportStatus(bool needToReadCar = true);
    void SetDate(DateTime date);
}

public class ViewModelMediator : IViewModelMediator
{
    private readonly IReportSessionState _sessionState;
    private readonly ReportPageViewModel _reportPageViewModel;
    private readonly FileManagementPageViewModel _fileManagementPageViewModel;

    public ViewModelMediator(
        IReportSessionState sessionState,
        IMessenger messenger)
    {
        _sessionState = sessionState;

        _fileManagementPageViewModel = new(sessionState, messenger);
        _reportPageViewModel = new(sessionState, messenger);
    }

    public ReportPageViewModel ReportPageViewModel
        => _reportPageViewModel;

    public FileManagementPageViewModel FileManagementPageViewModel
        => _fileManagementPageViewModel;

    public void SetReportBuilder(IReportBuilder builder)
        => _sessionState.SetReportBuilder(builder);

    public void SetCars(List<Car> cars, bool withReset = false)
        => _sessionState.SetCars(cars, withReset);

    public void SetOpenReportStatus(bool needToReadCar = true)
        => _sessionState.SetOpenReportStatus(needToReadCar);

    public void SetDate(DateTime date)
        => _sessionState.SetDate(date);
}
