namespace ReporterApp.Core.Cars;

public class CarGroupsData
{
    public List<CarGroup> Groups { get; set; } = new();

    public string? LastSelectedGroup { get; set; }
}
