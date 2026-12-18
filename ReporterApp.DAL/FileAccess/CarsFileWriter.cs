using DAL.FileAccess;
using ReporterApp.Core.Reports;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace ReporterApp.DAL.FileAccess;

public interface ICarsFileWriter
{
    CarsOperationInfo WriteJson(SavedReport report, string path);

    CarsOperationInfo WriteCarNumbers(List<Car> cars, string path);
}

public class CarsFileWriter : ICarsFileWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public CarsOperationInfo WriteJson(SavedReport report, string path)
    {
        report.Cars ??= new List<Car>();
        report.Group ??= string.Empty;

        try
        {
            using StreamWriter sw = new StreamWriter(path, false);

            string json = JsonSerializer.Serialize(report, JsonOptions);

            sw.Write(json);
        }
        catch (Exception ex)
        {
            return new()
            {
                Cars = report.Cars,
                Group = report.Group,
                Date = report.Date,
                Result = FileOperationResult.Error,
                Message = "Error: " + ex.Message
            };
        }

        return new()
        {
            Cars = report.Cars,
            Group = report.Group,
            Date = report.Date,
            Result = FileOperationResult.Success,
            Message = "Ok: Файл записан"
        };
    }

    public CarsOperationInfo WriteCarNumbers(List<Car> cars, string path)
    {
        var textWithNumbers = string.Join("\r\n", cars.Select(c => c.Number));

        try
        {
            using StreamWriter sw = new(path, false);

            sw.Write(textWithNumbers);

            sw.Close();
        }
        catch (Exception ex)
        {
            return new()
            {
                Cars = cars,
                Result = FileOperationResult.Error,
                Message = "Error: " + ex.Message
            };
        }

        return new()
        {
            Cars = cars,
            Result = FileOperationResult.Success,
            Message = "Ok: Файл записан"
        };
    }
}
