using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports.Utils;
using System.Text;

namespace ReporterApp.Core.Reports;

public class ReportBuilder : IReportBuilder
{
    public const string ReportType = "Топливный + стандартный отчёт";

    public string Build(List<Car> cars, DateTime date, string groupName)
    {
        var defaultReport = BuildDefaultReport(cars);
        var gasReport = BuildGasReport(cars);

        var title = $"{groupName}: {TitleWithRussianDateConverter.GetTitle(ReportType, date)}";

        var sb = new StringBuilder();
        sb.AppendLine(title)
          .Append('\n')
          .Append(defaultReport)
          .Append("\n\n")
          .Append(gasReport);

        return sb.RemoveAllCr().EnsureLastLfRemoved().ToString();
    }

    private static string BuildDefaultReport(List<Car> cars)
    {
        var sb = new StringBuilder();

        foreach (Car car in cars)
        {
            var carSb = new StringBuilder();

            if (!car.IsWorked)
            {
                carSb.Append("не работал.");

                sb.AppendLine($"{car.Number} {carSb}");

                continue;
            }

            if (car.WasScreen)
            {
                carSb.Append("(скрин), ");
            }

            if (car.FuelEnd == 0 && car.FuelBegin > 0)
            {
                carSb.Append($"была заправка(около {car.FuelBegin}), ");
            }
            else if (car.FuelEnd > 0 && car.FuelBegin > 0)
            {
                carSb.Append($"заправили с {car.FuelBegin} до {car.FuelEnd} литров({car.FuelEnd - car.FuelBegin}), ");
            }

            if (car.AddInformation.Count > 0)
            {
                carSb.Append(string.Join(", ", car.AddInformation));
                carSb.Append(", ");
            }

            carSb.Append("ок.");

            sb.AppendLine($"{car.Number} {carSb}");
        }

        var cars24kmNumbers = cars
            .Where(c => c.Was24kmET && c.IsWorked)
            .Select(c => c.Number)
            .ToList();

        if (cars24kmNumbers.Count > 0)
        {
            sb.AppendLine()
              .Append(string.Join(", ", cars24kmNumbers))
              .AppendLine(cars24kmNumbers.Count == 1 ?
              " ездил на 20 км енисейского тракта." :
              " ездили на 20 км енисейского тракта.");
        }

        var parkingCars = cars
            .Where(c => c.Parking.Count > 0 && c.IsWorked)
            .Select(c => new { c.Number, c.Parking })
            .ToList();

        if (parkingCars.Count > 0)
        {
            Func<int, string> parkingWord = new Func<int, string>((i) =>
            {
                if (i == 1)
                    return "стоянка";
                else if (1 < i && i <= 4)
                    return "стоянки";
                return "стоянок";
            });

            sb.AppendLine()
              .AppendLine("Стоянки:")
              .AppendLine(string.Join('\n', parkingCars.Select(c =>
              $"{c.Number} {c.Parking.Count} {parkingWord(c.Parking.Count)}({string.Join(" мин, ", c.Parking)} мин).")));
        }

        return sb.RemoveAllCr().EnsureLastLfRemoved().ToString();
    }

    private static string BuildGasReport(List<Car> cars)
    {
        var fueledCars = cars.Where(c => CarUtils.IsCarWasFueled(c)).ToList();

        if (fueledCars.Count == 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder();

        foreach (var car in fueledCars)
        {
            string text = car.FuelEnd > 0 && car.FuelBegin >= 0 ?
                $"заправка: с {car.FuelBegin} до {car.FuelEnd} ({car.FuelEnd - car.FuelBegin} литров)" :
                $"заправка: около {car.FuelBegin} литров";

            sb.AppendLine($"{car.Number} {text}.");
        }

        sb.AppendLine()
          .AppendLine($"Итого {fueledCars.Sum(c => Math.Abs(c.FuelBegin - c.FuelEnd))} литров.");

        return sb.RemoveAllCr().EnsureLastLfRemoved().ToString();
    }
}
