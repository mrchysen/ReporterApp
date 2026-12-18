using CommunityToolkit.Mvvm.Messaging;
using DAL.FileAccess;
using Moq;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.UnitTests.WindowApp.Pages.StartPage;

public class StartPageViewModelTests
{
    private readonly Mock<IReportSessionState> _sessionStateMock = new();
    private readonly Mock<INavigationService> _navigationServiceMock = new();
    private readonly Mock<ICarGroupsStore> _carGroupsStoreMock = new();
    private readonly StartPageViewModel _viewModel;
    private CarGroupsData _storedData = new()
    {
        Groups =
        [
            new CarGroup { Name = "Завод", Numbers = ["111", "222", "222"] }
        ],
        LastSelectedGroup = "Завод"
    };

    public StartPageViewModelTests()
    {
        _carGroupsStoreMock
            .Setup(s => s.Load(It.IsAny<string>()))
            .Returns(() => new CarGroupsOperationInfo
            {
                Data = _storedData,
                Result = FileOperationResult.Success
            });
        _carGroupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Returns((CarGroupsData data, string _) => new CarGroupsOperationInfo
            {
                Data = data,
                Result = FileOperationResult.Success
            });

        _viewModel = new StartPageViewModel(
            _sessionStateMock.Object,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_GroupsLoaded_SelectsLastSelectedGroup()
    {
        // Arrange
        _storedData = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Лесовхоз", Numbers = ["111"] },
                new CarGroup { Name = "Завод", Numbers = ["333"] }
            ],
            LastSelectedGroup = "Завод"
        };

        // Act
        var viewModel = new StartPageViewModel(
            _sessionStateMock.Object,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);

        // Assert
        _carGroupsStoreMock.Verify(s => s.Load(FilesConfiguration.GetCarGroupsFilePath), Times.AtLeastOnce);
        Assert.Equal(2, viewModel.Groups.Count);
        Assert.Equal("Завод", viewModel.SelectedGroup?.Name);
        Assert.False(viewModel.HasNoGroups);
    }

    [Fact]
    public void Constructor_LastSelectedGroupMissing_SelectsFirstGroup()
    {
        // Arrange
        _storedData = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = [] },
                new CarGroup { Name = "Вторая", Numbers = [] }
            ],
            LastSelectedGroup = "Удалённая"
        };

        // Act
        var viewModel = new StartPageViewModel(
            _sessionStateMock.Object,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);

        // Assert
        Assert.Equal("Первая", viewModel.SelectedGroup?.Name);
    }

    [Fact]
    public void Constructor_NoGroups_SelectedGroupIsNullAndHasNoGroupsTrue()
    {
        // Arrange
        _storedData = new CarGroupsData();

        // Act
        var viewModel = new StartPageViewModel(
            _sessionStateMock.Object,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);

        // Assert
        Assert.Empty(viewModel.Groups);
        Assert.Null(viewModel.SelectedGroup);
        Assert.True(viewModel.HasNoGroups);
        Assert.False(viewModel.StartReportCommand.CanExecute(null));
    }

    #endregion

    #region SelectedGroup Tests

    [Fact]
    public void SelectedGroup_Changed_PersistsLastSelectedGroup()
    {
        // Arrange
        _storedData = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Лесовхоз", Numbers = ["111"] },
                new CarGroup { Name = "Завод", Numbers = ["333"] }
            ],
            LastSelectedGroup = "Лесовхоз"
        };
        var viewModel = new StartPageViewModel(
            _sessionStateMock.Object,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);
        CarGroupsData? savedData = null;
        _carGroupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Callback((CarGroupsData data, string _) => savedData = data)
            .Returns(new CarGroupsOperationInfo { Result = FileOperationResult.Success });

        // Act
        viewModel.SelectedGroup = viewModel.Groups[1];

        // Assert
        _carGroupsStoreMock.Verify(s => s.Save(It.IsAny<CarGroupsData>(), FilesConfiguration.GetCarGroupsFilePath), Times.Once);
        Assert.NotNull(savedData);
        Assert.Equal("Завод", savedData.LastSelectedGroup);
        Assert.Equal(2, savedData.Groups.Count);
    }

    #endregion

    #region StartReportCommand Tests

    [Fact]
    public void StartReportCommand_GroupSelected_CanExecuteReturnsTrue()
    {
        // Arrange
        var viewModel = _viewModel;

        // Act
        var result = viewModel.StartReportCommand.CanExecute(null);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void StartReportCommand_NoGroups_CanExecuteReturnsFalse()
    {
        // Arrange
        _storedData = new CarGroupsData();
        var viewModel = new StartPageViewModel(
            _sessionStateMock.Object,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);

        // Act
        var result = viewModel.StartReportCommand.CanExecute(null);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Execute_GroupSelected_SetsActiveGroupFreshCarsBuilderAndNavigates()
    {
        // Arrange
        CarGroup? activeGroup = null;
        List<Car>? cars = null;
        bool? withReset = null;
        DateTime? reportDate = null;
        IReportBuilder? reportBuilder = null;
        var callOrder = new List<string>();

        _sessionStateMock
            .Setup(s => s.SetActiveGroup(It.IsAny<CarGroup?>()))
            .Callback((CarGroup? group) =>
            {
                activeGroup = group;
                callOrder.Add("group");
            });
        _sessionStateMock
            .Setup(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()))
            .Callback((List<Car> value, bool reset) =>
            {
                cars = value;
                withReset = reset;
                callOrder.Add("cars");
            });
        _sessionStateMock
            .Setup(s => s.SetDate(It.IsAny<DateTime>()))
            .Callback((DateTime value) =>
            {
                reportDate = value;
                callOrder.Add("date");
            });
        _sessionStateMock
            .Setup(s => s.SetReportBuilder(It.IsAny<IReportBuilder>()))
            .Callback((IReportBuilder builder) =>
            {
                reportBuilder = builder;
                callOrder.Add("builder");
            });
        _navigationServiceMock
            .Setup(n => n.NavigateTo<ReportPage>())
            .Callback(() => callOrder.Add("navigate"));

        // Act
        _viewModel.StartReportCommand.Execute(null);

        // Assert
        Assert.NotNull(activeGroup);
        Assert.Equal("Завод", activeGroup.Name);
        Assert.Equal(["111", "222", "222"], activeGroup.Numbers);
        Assert.NotNull(cars);
        Assert.Equal(["111", "222", "222"], cars.Select(c => c.Number));
        Assert.All(cars, c =>
        {
            Assert.False(c.IsWorked);
            Assert.Equal(0, c.FuelBegin);
            Assert.Equal(0, c.FuelEnd);
            Assert.Empty(c.Parking);
            Assert.Empty(c.AddInformation);
        });
        Assert.True(withReset);
        Assert.NotNull(reportDate);
        Assert.Equal(DateTime.Now.AddDays(-1).Date, reportDate.Value.Date);
        Assert.IsType<ReportBuilder>(reportBuilder);
        Assert.Equal(["group", "cars", "date", "builder", "navigate"], callOrder);
        _navigationServiceMock.Verify(n => n.NavigateTo<ReportPage>(), Times.Once);
        _sessionStateMock.Verify(s => s.SetOpenReportStatus(false), Times.Once);
    }

    [Fact]
    public void Execute_PreviousSessionHasCars_ReplacesWithCleanCarsOfSelectedGroup()
    {
        // Arrange
        var messenger = new WeakReferenceMessenger();
        var state = new ReportSessionState(messenger);
        state.SetActiveGroup(new CarGroup { Name = "Старая", Numbers = ["999"] });
        state.SetDate(new DateTime(2020, 1, 1));
        state.SetCars(new List<Car>
        {
            new()
            {
                Number = "999",
                IsWorked = true,
                FuelBegin = 10,
                FuelEnd = 20,
                WasScreen = true,
                Was24kmET = true,
                Parking = [5],
                AddInformation = ["Старое инфо"]
            }
        });
        var viewModel = new StartPageViewModel(
            state,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);

        // Act
        viewModel.StartReportCommand.Execute(null);

        // Assert
        Assert.Equal("Завод", state.ActiveGroup?.Name);
        Assert.Equal(DateTime.Now.AddDays(-1).Date, state.ReportDate.Date);
        Assert.Equal(["111", "222", "222"], state.Cars.Select(c => c.Number));
        Assert.All(state.Cars, c =>
        {
            Assert.False(c.IsWorked);
            Assert.Equal(0, c.FuelBegin);
            Assert.Equal(0, c.FuelEnd);
            Assert.False(c.WasScreen);
            Assert.False(c.Was24kmET);
            Assert.Empty(c.Parking);
            Assert.Empty(c.AddInformation);
        });
    }

    [Fact]
    public void Execute_NeedToReadCarTrue_NavigationSeesTrueThenStatusBecomesFalse()
    {
        // Arrange
        var needToReadCar = true;
        var needToReadCarDuringNavigation = false;

        _sessionStateMock
            .SetupGet(s => s.NeedToReadCar)
            .Returns(() => needToReadCar);
        _sessionStateMock
            .Setup(s => s.SetOpenReportStatus(false))
            .Callback(() => needToReadCar = false);
        _navigationServiceMock
            .Setup(n => n.NavigateTo<ReportPage>())
            .Callback(() => needToReadCarDuringNavigation = needToReadCar);

        // Act
        _viewModel.StartReportCommand.Execute(null);

        // Assert
        Assert.True(needToReadCarDuringNavigation);
        Assert.False(needToReadCar);
        _sessionStateMock.Verify(s => s.SetOpenReportStatus(false), Times.Once);
    }

    [Fact]
    public void Execute_NoSelectedGroup_DoesNothing()
    {
        // Arrange
        _storedData = new CarGroupsData();
        var viewModel = new StartPageViewModel(
            _sessionStateMock.Object,
            _navigationServiceMock.Object,
            _carGroupsStoreMock.Object);

        // Act
        viewModel.StartReportCommand.Execute(null);

        // Assert
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetReportBuilder(It.IsAny<IReportBuilder>()), Times.Never);
        _navigationServiceMock.Verify(n => n.NavigateTo<ReportPage>(), Times.Never);
    }

    #endregion
}
