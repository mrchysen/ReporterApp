using CommunityToolkit.Mvvm.ComponentModel;

namespace ReporterApp.WindowApp.Pages.NewDesign.CarGroupsPage;

public partial class CarGroupItemViewModel : ObservableObject
{
    public CarGroupItemViewModel(string name, IEnumerable<string> numbers)
    {
        Name = name;
        NumberText = string.Join("\r\n", numbers);
    }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _numberText = string.Empty;

    public List<string> ParseNumbers()
        => NumberText
            .Replace("\r\n", "\n")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .ToList();
}
