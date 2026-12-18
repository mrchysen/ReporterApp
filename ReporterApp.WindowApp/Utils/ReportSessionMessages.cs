using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;

namespace ReporterApp.WindowApp.Utils;

public sealed record CarsChangedMessage(List<Car> Cars, bool WithReset = false);

public sealed record ActiveGroupChangedMessage(CarGroup? Group);

public sealed record ReportDateChangedMessage(DateTime Date);

public sealed record ReportBuilderChangedMessage(IReportBuilder Builder);

public sealed record NeedToReadCarChangedMessage(bool NeedToReadCar);
