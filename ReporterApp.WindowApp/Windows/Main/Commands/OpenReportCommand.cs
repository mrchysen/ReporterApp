using DAL.FileAccess;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.DAL;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Utils;
using System.Diagnostics;

namespace ReporterApp.WindowApp.Windows.Main.Comands;

public class OpenReportCommand : BaseMainWindowCommand
{
    private readonly INavigationService _navigationService;
    private readonly IReportSessionState _sessionState;
    private readonly ICarsFileReader _carsFileReader;
    private readonly IFileDialogService _fileDialogService;
    private readonly IDialogService _dialogService;

    public OpenReportCommand(
        INavigationService navigationService,
        IReportSessionState sessionState,
        ICarsFileReader carsFileReader,
        IFileDialogService fileDialogService,
        IDialogService dialogService)
    {
        _navigationService = navigationService;
        _sessionState = sessionState;
        _carsFileReader = carsFileReader;
        _fileDialogService = fileDialogService;
        _dialogService = dialogService;
    }

    public override void Execute(object? parameter)
    {
        string? filePath = _fileDialogService.PickOpenFile(
            FilesConfiguration.GetDataFolderPath,
            "(*.json)|*.json|All files (*.*)|*.*");

        if (string.IsNullOrEmpty(filePath))
        {
            return;
        }

        var result = _carsFileReader.ReadJson(filePath);

        Debug.WriteLine(result);

        if (result.Result != FileOperationResult.Success)
        {
            _dialogService.ShowMessage(result.Message, "Открытие отчёта");
            return;
        }

        var group = new CarGroup
        {
            Name = result.Group,
            Numbers = result.Cars.Select(c => c.Number).ToList()
        };

        _sessionState.SetActiveGroup(group);
        _sessionState.SetCars(result.Cars);
        _sessionState.SetDate(result.Date);
        _sessionState.SetReportBuilder(new ReportBuilder());
        _navigationService.NavigateTo<ReportPage>();
        _sessionState.SetOpenReportStatus(false);
    }
}
