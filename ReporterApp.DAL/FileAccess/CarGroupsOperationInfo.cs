using DAL.FileAccess;
using ReporterApp.Core.Cars;

namespace ReporterApp.DAL.FileAccess;

public class CarGroupsOperationInfo
{
    public CarGroupsData Data { get; set; } = new();

    public FileOperationResult Result { get; set; }

    public string Message { get; set; } = string.Empty;
}
