using ReporterApp.Core.Reports;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace DAL.FileAccess;

public interface ICarsFileReader
{
    CarsOperationInfo ReadJson(string path);

    CarsOperationInfo ReadOnlyNumbers(string path);
}

public class CarsFileReader : ICarsFileReader
{
    protected const string NotFoundFileText = "Info: Файла машин не нашлось(примерный файл <file_name>.car)";
    protected const string SuccessText = "Ok: Всё считалось";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public CarsOperationInfo ReadJson(string path)
    {
        if (!File.Exists(path))
            return GetInfoObject(new SavedReport(), FileOperationResult.Info, NotFoundFileText);

        try
        {
            using StreamReader sr = new StreamReader(path);

            string json = sr.ReadToEnd();
            var report = JsonSerializer.Deserialize<SavedReport>(json, JsonOptions) ?? new SavedReport();
            report.Group ??= string.Empty;
            report.Cars ??= new List<Car>();

            return GetInfoObject(report, FileOperationResult.Success, SuccessText);
        }
        catch (Exception ex)
        {
            return GetInfoObject(new SavedReport(), FileOperationResult.Error, "Error: " + ex.Message);
        }
    }

    public CarsOperationInfo ReadOnlyNumbers(string path)
    {
        List<Car> cars = new List<Car>();

        if (!File.Exists(path))
            return GetInfoObject(cars, FileOperationResult.Info, NotFoundFileText);

        try
        {
            using StreamReader reader = new StreamReader(path);

            var line = string.Empty;

            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();

                if (!string.IsNullOrEmpty(line))
                {
                    cars.Add(new Car { Number = line });
                }
            }
        }
        catch (Exception ex)
        {
            return GetInfoObject(cars, FileOperationResult.Error, "Error: " + ex.Message);
        }

        if(cars.Count == 0)
        {
            return GetInfoObject(cars, FileOperationResult.Info, $"Info: в файле({path}) нет номеров машин.");
        }

        return GetInfoObject(cars, FileOperationResult.Success, SuccessText);
    }

    private static CarsOperationInfo GetInfoObject(List<Car> cars, FileOperationResult result, string message) => new()
    {
        Cars = cars,
        Result = result,
        Message = message
    };

    private static CarsOperationInfo GetInfoObject(SavedReport report, FileOperationResult result, string message) => new()
    {
        Cars = report.Cars,
        Group = report.Group,
        Date = report.Date,
        Result = result,
        Message = message
    };
}
