using CommunityToolkit.Mvvm.Messaging;
using Moq;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.UnitTests.WindowApp.Pages.ReportPageTests;

public class ReportPageViewModelTests
{
    private readonly WeakReferenceMessenger _messenger;
    private readonly ReportSessionState _state;
    private readonly Mock<IReportBuilder> _reportBuilderMock;
    private readonly ReportPageViewModel _viewModel;

    public ReportPageViewModelTests()
    {
        _messenger = new WeakReferenceMessenger();
        _state = new ReportSessionState(_messenger);
        _reportBuilderMock = new Mock<IReportBuilder>();

        _reportBuilderMock
            .Setup(b => b.Build(It.IsAny<List<Car>>(), It.IsAny<DateTime>(), It.IsAny<string>()))
            .Returns((List<Car> cars, DateTime date, string groupName) => $"{groupName}|{date:yyyy-MM-dd}:{cars.Count}");

        _state.SetActiveGroup(new CarGroup { Name = "Завод", Numbers = ["111", "222"] });
        _state.SetCars([new Car { Number = "111" }, new Car { Number = "222" }]);
        _state.SetDate(new DateTime(2026, 12, 16));
        _state.SetReportBuilder(_reportBuilderMock.Object);

        _viewModel = new ReportPageViewModel(_state, _messenger);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_SessionStateHasData_InitializesStateAndReportText()
    {
        // Assert
        Assert.Equal("111", _viewModel.CurrentCarNumber);
        Assert.Same(_reportBuilderMock.Object, _viewModel.Builder);
        Assert.Equal("Завод|2026-12-16:2", _viewModel.ReportText);
    }

    #endregion

    #region WeakReferenceMessenger Tests

    [Fact]
    public void SetCars_StateChanges_UpdatesCarsAndReportText()
    {
        // Arrange
        var propertyChanged = false;
        _viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ReportPageViewModel.ReportText))
            {
                propertyChanged = true;
            }
        };
        var newCars = new List<Car> { new() { Number = "333" } };

        // Act
        _state.SetCars(newCars);

        // Assert
        Assert.Same(newCars, _viewModel.Cars);
        Assert.Equal("Завод|2026-12-16:1", _viewModel.ReportText);
        Assert.True(propertyChanged);
    }

    [Fact]
    public void SetDate_StateChanges_UpdatesReportTextAndRaisesPropertyChanged()
    {
        // Arrange
        var propertyChanged = false;
        _viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ReportPageViewModel.ReportText))
            {
                propertyChanged = true;
            }
        };
        var newDate = new DateTime(2026, 12, 17);

        // Act
        _state.SetDate(newDate);

        // Assert
        Assert.Equal("Завод|2026-12-17:2", _viewModel.ReportText);
        Assert.True(propertyChanged);
    }

    [Fact]
    public void SetReportBuilder_StateChanges_UpdatesBuilderAndReportText()
    {
        // Arrange
        var propertyChanged = false;
        _viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ReportPageViewModel.ReportText))
            {
                propertyChanged = true;
            }
        };
        var newBuilderMock = new Mock<IReportBuilder>();
        newBuilderMock
            .Setup(b => b.Build(It.IsAny<List<Car>>(), It.IsAny<DateTime>(), It.IsAny<string>()))
            .Returns("new report");

        // Act
        _state.SetReportBuilder(newBuilderMock.Object);

        // Assert
        Assert.Same(newBuilderMock.Object, _viewModel.Builder);
        Assert.Equal("new report", _viewModel.ReportText);
        Assert.True(propertyChanged);
    }

    [Fact]
    public void Receive_ActiveGroupChanged_UpdatesReportTextWithGroupAndRaisesPropertyChanged()
    {
        // Arrange
        var propertyChanged = false;
        _viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ReportPageViewModel.ReportText))
            {
                propertyChanged = true;
            }
        };
        string? passedGroup = null;
        _reportBuilderMock
            .Setup(b => b.Build(It.IsAny<List<Car>>(), It.IsAny<DateTime>(), It.IsAny<string>()))
            .Callback((List<Car> _, DateTime _, string groupName) => passedGroup = groupName)
            .Returns((List<Car> cars, DateTime date, string groupName) => $"{groupName}|{date:yyyy-MM-dd}:{cars.Count}");

        // Act
        _state.SetActiveGroup(new CarGroup { Name = "РУСАЛ", Numbers = ["111", "222"] });
        var reportText = _viewModel.ReportText;

        // Assert
        Assert.Equal("РУСАЛ", passedGroup);
        Assert.Equal("РУСАЛ|2026-12-16:2", reportText);
        Assert.True(propertyChanged);
    }

    [Fact]
    public void SetCars_WithResetTrue_ResetsCurrentCarToFirst()
    {
        // Arrange
        _viewModel.NextCarCommand.Execute(null);
        Assert.Equal("222", _viewModel.CurrentCarNumber);

        // Act
        _state.SetCars([new Car { Number = "333" }, new Car { Number = "444" }], withReset: true);

        // Assert
        Assert.Equal("333", _viewModel.CurrentCarNumber);
    }

    #endregion
}
