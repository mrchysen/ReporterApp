using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.WindowApp.Pages.NewDesign.FileManagementPage;

public partial class FileManagementPageViewModel :
    ObservableObject,
    IRecipient<ReportDateChangedMessage>
{
    private readonly IReportSessionState _sessionState;
    private readonly IMessenger _messenger;

    public FileManagementPageViewModel(
        IReportSessionState sessionState,
        IMessenger messenger)
    {
        _sessionState = sessionState;
        _messenger = messenger;
        _reportDate = sessionState.ReportDate;
        _messenger.RegisterAll(this);
    }

    [ObservableProperty]
    private DateTime _reportDate;

    public void Receive(ReportDateChangedMessage message)
    {
        if (ReportDate == message.Date)
        {
            return;
        }

        ReportDate = message.Date;
    }

    partial void OnReportDateChanged(DateTime value)
    {
        if (_sessionState.ReportDate != value)
        {
            _sessionState.SetDate(value);
        }
    }
}
