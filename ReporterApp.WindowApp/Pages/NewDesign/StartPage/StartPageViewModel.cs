using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReporterApp.Core.Reports;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.WindowApp.Pages.NewDesign.StartPage;

public partial class StartPageViewModel : ObservableObject
{
    private readonly IReportSessionState _sessionState;
    private readonly INavigationService _navigationService;

    public StartPageViewModel(
        IReportSessionState sessionState,
        INavigationService navigationService)
    {
        _sessionState = sessionState;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void StartReport()
    {
        _sessionState.SetReportBuilder(new ReportBuilder());
        _navigationService.NavigateTo<ReportPage.ReportPage>();
        _sessionState.SetOpenReportStatus(false);
    }
}
