using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.WindowApp.Windows.Main.Comands;

public class OpenReportPageCommand : BaseMainWindowCommand
{
    private readonly INavigationService _navigationService;
    private readonly IReportSessionState _sessionState;

    public OpenReportPageCommand(
        INavigationService navigationService,
        IReportSessionState sessionState)
    {
        _navigationService = navigationService;
        _sessionState = sessionState;
    }

    public override bool CanExecute(object? parameter)
        => _sessionState.ReportBuilder != null;

    public override void Execute(object? parameter)
        => _navigationService.NavigateTo<ReportPage>();
}
