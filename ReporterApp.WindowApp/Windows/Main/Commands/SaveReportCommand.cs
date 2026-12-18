using DAL.FileAccess;
using ReporterApp.Core.Reports;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace ReporterApp.WindowApp.Windows.Main.Comands;

public class SaveReportCommand : BaseMainWindowCommand
{
    private readonly IReportSessionState _sessionState;
    private readonly ICarsFileWriter _carsFileWriter;
    private readonly IDialogService _dialogService;
    private readonly IClipboardService _clipboardService;
    private readonly string _dataFolderPath;

    public SaveReportCommand(
        IReportSessionState sessionState,
        ICarsFileWriter carsFileWriter,
        IDialogService dialogService,
        IClipboardService clipboardService,
        string dataFolderPath)
    {
        _sessionState = sessionState;
        _carsFileWriter = carsFileWriter;
        _dialogService = dialogService;
        _clipboardService = clipboardService;
        _dataFolderPath = dataFolderPath;
    }

    public override bool CanExecute(object? parameter)
        => _sessionState.ReportBuilder != null;

    public override void Execute(object? parameter)
    {
        // code that saves car files
        var date = _sessionState.ReportDate;
        var groupName = _sessionState.ActiveGroup?.Name ?? string.Empty;

        string directoryPath = Path.Combine(
            _dataFolderPath,
            date.Year.ToString(CultureInfo.InvariantCulture),
            date.Month.ToString(CultureInfo.InvariantCulture));

        string fileName = $"{date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)} {groupName}.car.json";
        string path = Path.Combine(directoryPath, fileName);

        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        if (File.Exists(path))
        {
            if (!_dialogService.Confirm("Такой файл уже существует. Перезаписать его?", "Информация"))
            {
                return;
            }
        }

        var cars = _sessionState.Cars;
        var report = new SavedReport
        {
            Version = SavedReport.CurrentVersion,
            Group = groupName,
            Date = date,
            Cars = cars
        };

        var infoObject = _carsFileWriter.WriteJson(report, path);
        Debug.WriteLine(infoObject);

        if (infoObject?.Result == FileOperationResult.Error)
        {
            _dialogService.ShowMessage(infoObject.Message, "Ошибка сохранения");
            return;
        }

        var reportText = _sessionState.ReportBuilder?.Build(cars, date, groupName) ?? string.Empty;
        _clipboardService.SetText(reportText);

        _dialogService.ShowMessage("Файл сохранён.", "Информация");
    }
}
