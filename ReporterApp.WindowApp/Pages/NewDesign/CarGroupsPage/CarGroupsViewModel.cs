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

    private readonly ICarGroupsStore _carGroupsStore;
    private readonly IDialogService _dialogService;
    private readonly IReportSessionState _sessionState;

    public CarGroupsViewModel(
        ICarGroupsStore carGroupsStore,
        IDialogService dialogService,
        IReportSessionState sessionState)
    {
        _carGroupsStore = carGroupsStore;
        _dialogService = dialogService;
        _sessionState = sessionState;

        var loadResult = _carGroupsStore.Load(FilesConfiguration.GetCarGroupsFilePath);
        var data = loadResult?.Data ?? new CarGroupsData();

        foreach (var group in data.Groups ?? [])
        {
            AddItem(group);
        }

        data.NormalizeSelection();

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

        if (IsActiveGroup(SelectedGroup))
        {
            _dialogService.ShowMessage(
                $"Нельзя удалить группу «{SelectedGroup.Name}»: по ней открыт отчёт.",
                "Удаление группы");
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
        var groups = Groups.Select(group => new CarGroup
        {
            Name = group.Name.Trim(),
            Numbers = group.ParseNumbers()
        }).ToList();
        var originalNames = Groups.ToDictionary(group => group, group => group.OriginalName);

        var error = CarGroupValidator.Validate(groups);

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

        if (SelectedGroup is null && Groups.Count > 0)
        {
            SelectedGroup = Groups[0];
        }

        var data = new CarGroupsData
        {
            Groups = groups,
            LastSelectedGroup = SelectedGroup?.Name
        };

        var result = _carGroupsStore.Save(data, FilesConfiguration.GetCarGroupsFilePath);

        if (result?.Result == FileOperationResult.Error)
        {
            IsSaved = false;
            _dialogService.ShowMessage(result.Message, "Ошибка сохранения");
            return;
        }

        foreach (var group in Groups)
        {
            group.OriginalName = group.Name;
        }

        UpdateActiveSessionGroups(groups, originalNames);
        IsSaved = true;
    }

    private void UpdateActiveSessionGroups(
        List<CarGroup> savedGroups,
        IReadOnlyDictionary<CarGroupItemViewModel, string> originalNames)
    {
        var activeGroup = _sessionState.ActiveGroup;

        if (activeGroup is null)
        {
            return;
        }

        var activeIndex = Groups
            .Select((group, index) => (group, index))
            .Where(x => string.Equals(originalNames[x.group], activeGroup.Name, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.index)
            .DefaultIfEmpty(-1)
            .First();

        if (activeIndex < 0)
        {
            return;
        }

        var savedGroup = savedGroups[activeIndex];
        var nameChanged = !string.Equals(activeGroup.Name, savedGroup.Name, StringComparison.Ordinal);
        var numbersChanged = !activeGroup.Numbers.SequenceEqual(savedGroup.Numbers);

        if (!nameChanged && !numbersChanged)
        {
            return;
        }

        var updatedGroup = new CarGroup
        {
            Name = savedGroup.Name,
            Numbers = [.. savedGroup.Numbers]
        };

        _sessionState.SetActiveGroup(updatedGroup);

        if (numbersChanged)
        {
            var mergedCars = CarGroupCars.Merge(savedGroup, _sessionState.Cars);
            _sessionState.SetCars(mergedCars);
        }
    }

    private bool IsActiveGroup(CarGroupItemViewModel group)
    {
        var activeGroupName = _sessionState.ActiveGroup?.Name;

        if (string.IsNullOrEmpty(activeGroupName))
        {
            return false;
        }

        return string.Equals(group.OriginalName.Trim(), activeGroupName, StringComparison.OrdinalIgnoreCase);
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
}
