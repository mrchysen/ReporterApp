using DAL.FileAccess;
using ReporterApp.Core.Cars;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace ReporterApp.DAL.FileAccess;

public interface ICarGroupsStore
{
    CarGroupsOperationInfo Load(string path);

    CarGroupsOperationInfo Save(CarGroupsData data, string path);
}

public class CarGroupsStore : ICarGroupsStore
{
    public CarGroupsOperationInfo Load(string path)
    {
        if (!File.Exists(path))
        {
            return new()
            {
                Result = FileOperationResult.Info,
                Message = $"Info: файл групп не найден ({path})"
            };
        }

        try
        {
            var json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
            {
                return Success(new CarGroupsData());
            }

            var data = JsonSerializer.Deserialize<CarGroupsData>(json) ?? new CarGroupsData();

            Normalize(data);

            return Success(data);
        }
        catch (Exception ex)
        {
            return new()
            {
                Result = FileOperationResult.Error,
                Message = "Error: " + ex.Message
            };
        }
    }

    public CarGroupsOperationInfo Save(CarGroupsData data, string path)
    {
        try
        {
            Normalize(data);

            var directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            });

            File.WriteAllText(path, json);

            return Success(data);
        }
        catch (Exception ex)
        {
            return new()
            {
                Data = data,
                Result = FileOperationResult.Error,
                Message = "Error: " + ex.Message
            };
        }
    }

    private static void Normalize(CarGroupsData data)
    {
        data.Groups ??= new();

        foreach (var group in data.Groups)
        {
            group.Name ??= string.Empty;
            group.Numbers ??= new();
        }

        data.NormalizeSelection();
    }

    private static CarGroupsOperationInfo Success(CarGroupsData data) => new()
    {
        Data = data,
        Result = FileOperationResult.Success,
        Message = "Ok: Всё считалось"
    };
}
