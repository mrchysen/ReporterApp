using DAL.FileAccess;
using Microsoft.Win32;
using ReporterApp.DAL;
using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;
using System.Diagnostics;

namespace ReporterApp.WindowApp.Windows.Main.Comands;

public class OpenReportCommand : BaseMainWindowCommand
{
    private readonly INavigationService _navigationService;
    private readonly IReportSessionState _sessionState;
    private readonly ICarsFileReader _carsFileReader;

    public OpenReportCommand(
        INavigationService navigationService,
        IReportSessionState sessionState,
        ICarsFileReader carsFileReader)
    {
        _navigationService = navigationService;
        _sessionState = sessionState;
        _carsFileReader = carsFileReader;
    }

    public override void Execute(object? parameter)
    {
        OpenFileDialog fileDialog = new();
        fileDialog.InitialDirectory = FilesConfiguration.GetDataFolderPath;
        fileDialog.Filter = "(*.json)|*.json|All files (*.*)|*.*";

        if (fileDialog.ShowDialog() == true)
        {
            string filePath = fileDialog.FileName;

            var result = _carsFileReader.ReadJson(filePath);

            Debug.WriteLine(result);

            _sessionState.SetCars(result.Cars);
            _sessionState.SetOpenReportStatus(needToReadCar: false);
            _sessionState.SetDate(ParseDateFromFilePath(filePath));

            _navigationService.NavigateTo<StartPage>();
        }
    }

    private DateTime ParseDateFromFilePath(string filePath)
    {
        var subStr = filePath.Replace(".car.json", "");
        var index = subStr.LastIndexOf("\\");
        var dateStr = subStr.Substring(index).Replace("\\", "");

        return DateTime.Parse(dateStr);
    }
}
