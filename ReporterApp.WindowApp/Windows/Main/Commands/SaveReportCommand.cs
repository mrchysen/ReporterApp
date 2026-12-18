using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace ReporterApp.WindowApp.Windows.Main.Comands;

public class SaveReportCommand : BaseMainWindowCommand
{
    private readonly IReportSessionState _sessionState;
    private readonly ICarsFileWriter _carsFileWriter;
    private readonly IDialogService _dialogService;

    public SaveReportCommand(
        IReportSessionState sessionState,
        ICarsFileWriter carsFileWriter,
        IDialogService dialogService)
    {
        _sessionState = sessionState;
        _carsFileWriter = carsFileWriter;
        _dialogService = dialogService;
    }

    public override bool CanExecute(object? parameter)
        => _sessionState.ReportBuilder != null;

    public override void Execute(object? parameter)
    {
        // code that saves car files
        var date = _sessionState.ReportDate;

        string directoryPath = Path.Combine(
            FilesConfiguration.GetDataFolderPath,
            date.Year.ToString(),
            date.Month.ToString());

        string path = Path.Combine(directoryPath, $"{date.ToShortDateString()}.car.json");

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

        var infoObject = _carsFileWriter.WriteJson(cars, path);
        Debug.WriteLine(infoObject);

        var reportText = _sessionState.ReportBuilder?.Build(cars, date, _sessionState.ActiveGroup?.Name ?? string.Empty) ?? string.Empty;
        Clipboard.SetText(reportText);

        _dialogService.ShowMessage("Файл сохранён.", "Информация");
    }
}
