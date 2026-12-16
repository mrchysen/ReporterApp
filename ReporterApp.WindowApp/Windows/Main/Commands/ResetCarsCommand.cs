using DAL.FileAccess;
using ReporterApp.DAL;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;

namespace ReporterApp.WindowApp.Windows.Main.Commands;

public class ResetCarsCommand : BaseMainWindowCommand
{
    private readonly ICarsFileReader _carsFileReader;
    private readonly IReportSessionState _sessionState;

    public ResetCarsCommand(
        ICarsFileReader carsFileReader,
        IReportSessionState sessionState)
    {
        _carsFileReader = carsFileReader;
        _sessionState = sessionState;
    }

    public override void Execute(object? parameter)
    {
        var cars = _carsFileReader
            .ReadOnlyNumbers(FilesConfiguration.GetCarsNumbersFilePath)
            .Cars ?? [];

        _sessionState.SetCars(cars, withReset: true);
    }
}
