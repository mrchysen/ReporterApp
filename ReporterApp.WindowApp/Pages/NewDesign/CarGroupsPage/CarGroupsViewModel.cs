using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DAL.FileAccess;
using ReporterApp.Core.Cars;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using System.Collections.ObjectModel;

namespace ReporterApp.WindowApp.Pages.NewDesign.CarGroupsPage;

public partial class CarGroupsViewModel : ObservableObject
{
    private const string NewGroupBaseName = "Новая группа";
    private static readonly char[] InvalidNameChars = ['<', '>', ':', '"', '/', '\\', '|', '?', '*'];

    private readonly ICarGroupsStore _carGroupsStore;
    private readonly IDialogService _dialogService;

    public CarGroupsViewModel(
        ICarGroupsStore carGroupsStore,
        IDialogService dialogService)
    {
        _carGroupsStore = carGroupsStore;
        _dialogService = dialogService;

        var loadResult = _carGroupsStore.Load(FilesConfiguration.GetCarGroupsFilePath);
        var data = loadResult?.Data ?? new CarGroupsData();

        foreach (var group in data.Groups ?? [])
        {
            AddItem(group);
        }

        SelectedGroup = Groups
            .FirstOrDefault(g => string.Equals(g.Name, data.LastSelectedGroup, StringComparison.OrdinalIgnoreCase))
            ?? Groups.FirstOrDefault();
    }

    public ObservableCollection<CarGroupItemViewModel> Groups { get; } = new();

    [ObservableProperty]
    private CarGroupItemViewModel? _selectedGroup;

    [ObservableProperty]
    private bool _isSaved;

    public bool HasSelectedGroup => SelectedGroup is not null;

    partial void OnSelectedGroupChanged(CarGroupItemViewModel? value)
    {
        OnPropertyChanged(nameof(HasSelectedGroup));
        IsSaved = false;
    }

    [RelayCommand]
    private void AddGroup()
    {
        var item = new CarGroupItemViewModel(GetUniqueDefaultName(), []);
        AddItem(item);
        SelectedGroup = item;
    }

    [RelayCommand]
    private void DeleteGroup()
    {
        if (SelectedGroup is null)
        {
            return;
        }

        if (!_dialogService.Confirm($"Удалить группу «{SelectedGroup.Name}»?", "Удаление группы"))
        {
            return;
        }

        var index = Groups.IndexOf(SelectedGroup);
        Groups.Remove(SelectedGroup);
        SelectedGroup = Groups.Count == 0 ? null : Groups[Math.Min(index, Groups.Count - 1)];
    }

    [RelayCommand]
    private void Save()
    {
        var error = Validate();

        if (error is not null)
        {
            IsSaved = false;
            _dialogService.ShowMessage(error, "Ошибка сохранения");
            return;
        }

        foreach (var group in Groups)
        {
            group.Name = group.Name.Trim();
        }

        var data = new CarGroupsData
        {
            Groups = Groups.Select(group => new CarGroup
            {
                Name = group.Name,
                Numbers = group.ParseNumbers()
            }).ToList(),
            LastSelectedGroup = SelectedGroup?.Name
        };

        var result = _carGroupsStore.Save(data, FilesConfiguration.GetCarGroupsFilePath);

        if (result?.Result == FileOperationResult.Error)
        {
            IsSaved = false;
            _dialogService.ShowMessage(result.Message, "Ошибка сохранения");
            return;
        }

        IsSaved = true;
    }

    private void AddItem(CarGroup group)
    {
        AddItem(new CarGroupItemViewModel(group.Name, group.Numbers));
    }

    private void AddItem(CarGroupItemViewModel item)
    {
        item.PropertyChanged += (_, _) => IsSaved = false;
        Groups.Add(item);
    }

    private string GetUniqueDefaultName()
    {
        if (!Groups.Any(g => string.Equals(g.Name, NewGroupBaseName, StringComparison.OrdinalIgnoreCase)))
        {
            return NewGroupBaseName;
        }

        var index = 2;

        while (Groups.Any(g => string.Equals(g.Name, $"{NewGroupBaseName} {index}", StringComparison.OrdinalIgnoreCase)))
        {
            index++;
        }

        return $"{NewGroupBaseName} {index}";
    }

    private string? Validate()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var group in Groups)
        {
            var name = group.Name.Trim();

            if (string.IsNullOrEmpty(name))
            {
                return "Название группы не может быть пустым.";
            }

            if (name.IndexOfAny(InvalidNameChars) >= 0)
            {
                return $"Название группы «{name}» содержит недопустимые символы: <>:\"/\\|?*.";
            }

            if (!names.Add(name))
            {
                return $"Группа с названием «{name}» уже существует.";
            }
        }

        var numberOwners = new Dictionary<string, string>();

        foreach (var group in Groups)
        {
            var name = group.Name.Trim();

            foreach (var number in group.ParseNumbers().Distinct())
            {
                if (numberOwners.TryGetValue(number, out var owner))
                {
                    return $"Номер «{number}» уже указан в группе «{owner}».";
                }

                numberOwners[number] = name;
            }
        }

        return null;
    }
}
