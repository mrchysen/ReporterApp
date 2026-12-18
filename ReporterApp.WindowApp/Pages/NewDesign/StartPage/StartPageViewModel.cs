using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Utils;
using System.Collections.ObjectModel;

namespace ReporterApp.WindowApp.Pages.NewDesign.StartPage;

public partial class StartPageViewModel : ObservableObject
{
    private readonly IReportSessionState _sessionState;
    private readonly INavigationService _navigationService;
    private readonly ICarGroupsStore _carGroupsStore;
    private readonly CarGroupsData _groupsData;
    private bool _isInitializing;

    public StartPageViewModel(
        IReportSessionState sessionState,
        INavigationService navigationService,
        ICarGroupsStore carGroupsStore)
    {
        _sessionState = sessionState;
        _navigationService = navigationService;
        _carGroupsStore = carGroupsStore;

        var loadResult = _carGroupsStore.Load(FilesConfiguration.GetCarGroupsFilePath);
        _groupsData = loadResult?.Data ?? new CarGroupsData();
        _groupsData.Groups ??= [];

        _isInitializing = true;

        foreach (var group in _groupsData.Groups)
        {
            Groups.Add(group);
        }

        _groupsData.NormalizeSelection();

        SelectedGroup = Groups
            .FirstOrDefault(g => string.Equals(g.Name, _groupsData.LastSelectedGroup, StringComparison.OrdinalIgnoreCase))
            ?? Groups.FirstOrDefault();

        _isInitializing = false;
        StartReportCommand.NotifyCanExecuteChanged();
    }

    public ObservableCollection<CarGroup> Groups { get; } = new();

    [ObservableProperty]
    private CarGroup? _selectedGroup;

    public bool HasNoGroups => Groups.Count == 0;

    partial void OnSelectedGroupChanged(CarGroup? value)
    {
        StartReportCommand.NotifyCanExecuteChanged();

        if (_isInitializing || value is null)
        {
            return;
        }

        _groupsData.LastSelectedGroup = value.Name;
        _carGroupsStore.Save(_groupsData, FilesConfiguration.GetCarGroupsFilePath);
    }

    [RelayCommand(CanExecute = nameof(CanStartReport))]
    private void StartReport()
    {
        if (SelectedGroup is null)
        {
            return;
        }

        var cars = CarGroupCars.CreateFresh(SelectedGroup);
        var activeGroup = new CarGroup
        {
            Name = SelectedGroup.Name,
            Numbers = [.. SelectedGroup.Numbers]
        };

        _sessionState.SetActiveGroup(activeGroup);
        _sessionState.SetCars(cars, withReset: true);
        _sessionState.SetDate(DateTime.Now.AddDays(-1));
        _sessionState.SetReportBuilder(new ReportBuilder());
        _navigationService.NavigateTo<ReportPage.ReportPage>();
        _sessionState.SetOpenReportStatus(false);
    }

    private bool CanStartReport() => SelectedGroup is not null;
}
