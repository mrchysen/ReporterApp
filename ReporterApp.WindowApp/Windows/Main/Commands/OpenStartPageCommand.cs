using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;

namespace ReporterApp.WindowApp.Windows.Main.Commands;

public class OpenStartPageCommand : BaseMainWindowCommand
{
    private readonly INavigationService _navigationService;
    private readonly IReportSessionState _sessionState;

    public OpenStartPageCommand(
        INavigationService navigationService,
        IReportSessionState sessionState)
    {
        _navigationService = navigationService;
        _sessionState = sessionState;
    }

    public override void Execute(object? parameter)
    {
        if (_sessionState.ReportBuilder == null)
        {
            _sessionState.SetOpenReportStatus();
        }

        _navigationService.NavigateTo<StartPage>();
    }
}
