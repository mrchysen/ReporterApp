using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;
using System.Windows;

namespace ReporterApp.WindowApp.Windows.Main.Commands;

public class CopyToClipboardCommand : BaseMainWindowCommand
{
    private readonly IReportSessionState _sessionState;

    public CopyToClipboardCommand(IReportSessionState sessionState)
    {
        _sessionState = sessionState;
    }

    public override bool CanExecute(object? parameter)
        => _sessionState.ReportBuilder != null;

    public override void Execute(object? parameter)
    {
        var reportText = _sessionState.ReportBuilder?
            .Build(_sessionState.Cars, _sessionState.ReportDate, _sessionState.ActiveGroup?.Name ?? string.Empty) ?? string.Empty;

        Clipboard.SetText(reportText);
    }
}
