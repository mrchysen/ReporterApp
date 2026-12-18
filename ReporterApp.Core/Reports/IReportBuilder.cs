namespace ReporterApp.Core.Reports;

public interface IReportBuilder
{
    string Build(List<Car> cars, DateTime date, string groupName);
}
