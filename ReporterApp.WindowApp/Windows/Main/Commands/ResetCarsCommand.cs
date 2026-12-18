using ReporterApp.Core.Cars;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;

namespace ReporterApp.WindowApp.Windows.Main.Commands;

public class ResetCarsCommand : BaseMainWindowCommand
{
    private readonly ICarGroupsStore _carGroupsStore;
    private readonly IReportSessionState _sessionState;

    public ResetCarsCommand(
        ICarGroupsStore carGroupsStore,
        IReportSessionState sessionState)
    {
        _carGroupsStore = carGroupsStore;
        _sessionState = sessionState;
    }

    public override bool CanExecute(object? parameter)
        => _sessionState.ReportBuilder != null && _sessionState.ActiveGroup != null;

    public override void Execute(object? parameter)
    {
        var activeGroupName = _sessionState.ActiveGroup?.Name;

        if (string.IsNullOrEmpty(activeGroupName))
        {
            return;
        }

        var groupsData = _carGroupsStore.Load(FilesConfiguration.GetCarGroupsFilePath)?.Data;
        var group = groupsData?.Groups
            .FirstOrDefault(g => string.Equals(g.Name, activeGroupName, StringComparison.OrdinalIgnoreCase));

        var cars = group is null
            ? new List<Car>()
            : CarGroupCars.CreateFresh(group);

        _sessionState.SetCars(cars, withReset: true);
    }
}
