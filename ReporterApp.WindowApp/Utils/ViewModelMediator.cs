using CommunityToolkit.Mvvm.Messaging;
using ReporterApp.Core.Reports;
using ReporterApp.WindowApp.Pages.NewDesign.CarNumberPage;
using ReporterApp.WindowApp.Pages.NewDesign.FileManagementPage;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using System.ComponentModel;

namespace ReporterApp.WindowApp.Utils;

public interface IViewModelMediator
{
    ReportPageViewModel ReportPageViewModel { get; }
    FileManagementPageViewModel FileManagementPageViewModel { get; }
    CarNumberViewModel CarNumberViewModel { get; }

    void SetReportBuilder(IReportBuilder builder);
    void SetCars(List<Car> cars, bool withReset = false);
    void SetOpenReportStatus(bool needToReadCar = true);
    void SetDate(DateTime date);
}

public class ViewModelMediator :
    IViewModelMediator,
    IRecipient<ReportDateChangedMessage>
{
    private readonly IReportSessionState _sessionState;
    private readonly ReportPageViewModel _reportPageViewModel;
    private readonly FileManagementPageViewModel _fileManagementPageViewModel;
    private readonly CarNumberViewModel _carNumberViewModel;

    public ViewModelMediator(
        IReportSessionState sessionState,
        IMessenger messenger)
    {
        _sessionState = sessionState;

        _fileManagementPageViewModel = new();
        _fileManagementPageViewModel.PropertyChanged += OnFileManagementPageViewModelPropertyChanged;
        _reportPageViewModel = new(sessionState, messenger);
        _carNumberViewModel = new(this);

        messenger.RegisterAll(this);
    }

    public ReportPageViewModel ReportPageViewModel
        => _reportPageViewModel;

    public FileManagementPageViewModel FileManagementPageViewModel
        => _fileManagementPageViewModel;

    public CarNumberViewModel CarNumberViewModel
        => _carNumberViewModel;

    public void SetReportBuilder(IReportBuilder builder)
        => _sessionState.SetReportBuilder(builder);

    public void SetCars(List<Car> cars, bool withReset = false)
        => _sessionState.SetCars(cars, withReset);

    public void SetOpenReportStatus(bool needToReadCar = true)
        => _sessionState.SetOpenReportStatus(needToReadCar);

    public void SetDate(DateTime date)
        => _sessionState.SetDate(date);

    void IRecipient<ReportDateChangedMessage>.Receive(ReportDateChangedMessage message)
    {
        if (_fileManagementPageViewModel.ReportDate != message.Date)
        {
            _fileManagementPageViewModel.ReportDate = message.Date;
        }
    }

    private void OnFileManagementPageViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(FileManagementPageViewModel.ReportDate)
            && _sessionState.ReportDate != _fileManagementPageViewModel.ReportDate)
        {
            _sessionState.SetDate(_fileManagementPageViewModel.ReportDate);
        }
    }
}
