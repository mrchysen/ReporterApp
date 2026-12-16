namespace ReporterApp.Core.Cars;

public class CarGroupsData
{
    public List<CarGroup> Groups { get; set; } = new();

    public string? LastSelectedGroup { get; set; }

    public void NormalizeSelection()
    {
        if (Groups.Count == 0)
        {
            LastSelectedGroup = null;
            return;
        }

        var selected = Groups
            .FirstOrDefault(g => string.Equals(g.Name, LastSelectedGroup, StringComparison.OrdinalIgnoreCase));

        LastSelectedGroup = selected?.Name ?? Groups[0].Name;
    }
}
