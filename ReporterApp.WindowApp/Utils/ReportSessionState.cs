using CommunityToolkit.Mvvm.Messaging;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;

namespace ReporterApp.WindowApp.Utils;

public interface IReportSessionState
{
    List<Car> Cars { get; }
    DateTime ReportDate { get; }
    CarGroup? ActiveGroup { get; }
    IReportBuilder? ReportBuilder { get; }
    bool NeedToReadCar { get; }

    void SetReportBuilder(IReportBuilder builder);
    void SetCars(List<Car> cars, bool withReset = false);
    void SetActiveGroup(CarGroup? group);
    void SetOpenReportStatus(bool needToReadCar = true);
    void SetDate(DateTime date);
}

public class ReportSessionState : IReportSessionState
{
    private readonly IMessenger _messenger;

    public ReportSessionState(IMessenger messenger)
    {
        _messenger = messenger;
    }

    public List<Car> Cars { get; private set; } = [];
    public DateTime ReportDate { get; private set; } = DateTime.Now.AddDays(-1);
    public CarGroup? ActiveGroup { get; private set; }
    public IReportBuilder? ReportBuilder { get; private set; }
    public bool NeedToReadCar { get; private set; } = true;

    public void SetReportBuilder(IReportBuilder builder)
    {
        ReportBuilder = builder;
        _messenger.Send(new ReportBuilderChangedMessage(builder));
    }

    public void SetCars(List<Car> cars, bool withReset = false)
    {
        Cars = cars;
        _messenger.Send(new CarsChangedMessage(cars, withReset));
    }

    public void SetActiveGroup(CarGroup? group)
    {
        ActiveGroup = group;
        _messenger.Send(new ActiveGroupChangedMessage(group));
    }

    public void SetOpenReportStatus(bool needToReadCar = true)
    {
        NeedToReadCar = needToReadCar;
        _messenger.Send(new NeedToReadCarChangedMessage(needToReadCar));
    }

    public void SetDate(DateTime date)
    {
        ReportDate = date;
        _messenger.Send(new ReportDateChangedMessage(date));
    }
}
