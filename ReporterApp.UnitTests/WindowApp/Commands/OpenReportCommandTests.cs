using CommunityToolkit.Mvvm.Messaging;
using DAL.FileAccess;
using Moq;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;
using System.Text.Json;

namespace ReporterApp.UnitTests.WindowApp.Commands;

public class OpenReportCommandTests : IDisposable
{
    private readonly Mock<INavigationService> _navigationServiceMock = new();
    private readonly Mock<IReportSessionState> _sessionStateMock = new();
    private readonly Mock<ICarsFileReader> _carsFileReaderMock = new();
    private readonly Mock<IFileDialogService> _fileDialogServiceMock = new();
    private readonly Mock<IDialogService> _dialogServiceMock = new();
    private readonly OpenReportCommand _command;
    private readonly string _testDirectory;

    public OpenReportCommandTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), $"ReporterAppOpenCommandTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);

        _command = new OpenReportCommand(
            _navigationServiceMock.Object,
            _sessionStateMock.Object,
            _carsFileReaderMock.Object,
            _fileDialogServiceMock.Object,
            _dialogServiceMock.Object);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    private void SetupFileAndResult(string group, DateTime date, List<Car> cars, string filePath = @"C:\reports\01.01.2020.car.json")
    {
        _fileDialogServiceMock
            .Setup(f => f.PickOpenFile(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(filePath);
        _carsFileReaderMock
            .Setup(r => r.ReadJson(filePath))
            .Returns(new CarsOperationInfo
            {
                Result = FileOperationResult.Success,
                Group = group,
                Date = date,
                Cars = cars
            });
    }

    #region Execute Tests

    [Fact]
    public void Execute_FileSelected_LoadsContentAndNavigatesToReportPage()
    {
        // Arrange
        var date = new DateTime(2025, 5, 10);
        var cars = new List<Car>
        {
            new() { Number = "111", IsWorked = true, FuelBegin = 10, FuelEnd = 50, Parking = [5], AddInformation = ["Инфо"] },
            new() { Number = "222" }
        };
        SetupFileAndResult("Завод", date, cars);

        var callOrder = new List<string>();
        CarGroup? activeGroup = null;
        List<Car>? sessionCars = null;
        DateTime? sessionDate = null;
        IReportBuilder? reportBuilder = null;

        _sessionStateMock
            .Setup(s => s.SetActiveGroup(It.IsAny<CarGroup?>()))
            .Callback((CarGroup? group) =>
            {
                activeGroup = group;
                callOrder.Add("group");
            });
        _sessionStateMock
            .Setup(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()))
            .Callback((List<Car> value, bool _) =>
            {
                sessionCars = value;
                callOrder.Add("cars");
            });
        _sessionStateMock
            .Setup(s => s.SetDate(It.IsAny<DateTime>()))
            .Callback((DateTime value) =>
            {
                sessionDate = value;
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
        _sessionStateMock
            .Setup(s => s.SetOpenReportStatus(It.IsAny<bool>()))
            .Callback(() => callOrder.Add("status"));

        // Act
        _command.Execute(null);

        // Assert
        Assert.NotNull(activeGroup);
        Assert.Equal("Завод", activeGroup.Name);
        Assert.Equal(["111", "222"], activeGroup.Numbers);
        Assert.Same(cars, sessionCars);
        Assert.Equal(date, sessionDate);
        Assert.IsType<ReportBuilder>(reportBuilder);
        Assert.Equal(["group", "cars", "date", "builder", "navigate", "status"], callOrder);
        _navigationServiceMock.Verify(n => n.NavigateTo<ReportPage>(), Times.Once);
        _sessionStateMock.Verify(s => s.SetOpenReportStatus(false), Times.Once);
        _fileDialogServiceMock.Verify(
            f => f.PickOpenFile(FilesConfiguration.GetDataFolderPath, "(*.json)|*.json|All files (*.*)|*.*"),
            Times.Once);
        _dialogServiceMock.Verify(d => d.ShowMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_FileDialogCancelled_DoesNothing()
    {
        // Arrange
        _fileDialogServiceMock
            .Setup(f => f.PickOpenFile(It.IsAny<string>(), It.IsAny<string>()))
            .Returns((string?)null);

        // Act
        _command.Execute(null);

        // Assert
        _carsFileReaderMock.Verify(r => r.ReadJson(It.IsAny<string>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetDate(It.IsAny<DateTime>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetReportBuilder(It.IsAny<IReportBuilder>()), Times.Never);
        _navigationServiceMock.Verify(n => n.NavigateTo<ReportPage>(), Times.Never);
        _dialogServiceMock.Verify(d => d.ShowMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_ReaderReturnsError_ShowsMessageAndDoesNotNavigate()
    {
        // Arrange
        const string path = @"C:\reports\broken.car.json";
        _fileDialogServiceMock
            .Setup(f => f.PickOpenFile(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(path);
        _carsFileReaderMock
            .Setup(r => r.ReadJson(path))
            .Returns(new CarsOperationInfo
            {
                Result = FileOperationResult.Error,
                Message = "Error: broken json"
            });

        // Act
        _command.Execute(null);

        // Assert
        _dialogServiceMock.Verify(
            d => d.ShowMessage("Error: broken json", "Открытие отчёта"),
            Times.Once);
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetDate(It.IsAny<DateTime>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetReportBuilder(It.IsAny<IReportBuilder>()), Times.Never);
        _navigationServiceMock.Verify(n => n.NavigateTo<ReportPage>(), Times.Never);
    }

    [Fact]
    public void Execute_SavedReportWithHistoricalGroup_LoadsSameGroupDateCarsAndReportText()
    {
        // Arrange
        var date = new DateTime(2025, 5, 10);
        var cars = new List<Car>
        {
            new()
            {
                Number = "111",
                IsWorked = true,
                FuelBegin = 10,
                FuelEnd = 50,
                WasScreen = true,
                Was24kmET = true,
                Parking = [10, 20],
                AddInformation = ["Инфо 1"]
            },
            new() { Number = "222", IsWorked = false }
        };

        var saveState = new ReportSessionState(new WeakReferenceMessenger());
        saveState.SetActiveGroup(new CarGroup { Name = "Удалённая группа", Numbers = ["111", "222"] });
        saveState.SetCars(cars);
        saveState.SetDate(date);
        saveState.SetReportBuilder(new ReportBuilder());

        string? copiedReportText = null;
        var clipboardMock = new Mock<IClipboardService>();
        clipboardMock
            .Setup(c => c.SetText(It.IsAny<string>()))
            .Callback((string text) => copiedReportText = text);
        var saveDialogMock = new Mock<IDialogService>();
        saveDialogMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);
        var saveCommand = new SaveReportCommand(
            saveState,
            new CarsFileWriter(),
            saveDialogMock.Object,
            clipboardMock.Object,
            _testDirectory);
        saveCommand.Execute(null);

        var savedPath = Path.Combine(_testDirectory, "2025", "5", "10.05.2025 Удалённая группа.car.json");
        Assert.True(File.Exists(savedPath));

        var openState = new ReportSessionState(new WeakReferenceMessenger());
        var pickerMock = new Mock<IFileDialogService>();
        pickerMock
            .Setup(f => f.PickOpenFile(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(savedPath);
        var dialogMock = new Mock<IDialogService>();
        var openCommand = new OpenReportCommand(
            _navigationServiceMock.Object,
            openState,
            new CarsFileReader(),
            pickerMock.Object,
            dialogMock.Object);

        // Act
        openCommand.Execute(null);

        // Assert
        Assert.Equal("Удалённая группа", openState.ActiveGroup?.Name);
        Assert.Equal(date, openState.ReportDate);
        Assert.NotNull(openState.ReportBuilder);
        Assert.Equal(cars.Count, openState.Cars.Count);
        Assert.Equal("111", openState.Cars[0].Number);
        Assert.True(openState.Cars[0].IsWorked);
        Assert.Equal(10, openState.Cars[0].FuelBegin);
        Assert.Equal(50, openState.Cars[0].FuelEnd);
        Assert.True(openState.Cars[0].WasScreen);
        Assert.True(openState.Cars[0].Was24kmET);
        Assert.Equal([10, 20], openState.Cars[0].Parking);
        Assert.Equal(["Инфо 1"], openState.Cars[0].AddInformation);
        Assert.Equal("222", openState.Cars[1].Number);
        Assert.False(openState.Cars[1].IsWorked);

        var openedReportText = openState.ReportBuilder!.Build(
            openState.Cars,
            openState.ReportDate,
            openState.ActiveGroup!.Name);
        Assert.Equal(copiedReportText, openedReportText);
        _navigationServiceMock.Verify(n => n.NavigateTo<ReportPage>(), Times.Once);
        dialogMock.Verify(d => d.ShowMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never);

        // Act - save the opened report of the historical group again
        string? resavedReportText = null;
        var resaveClipboardMock = new Mock<IClipboardService>();
        resaveClipboardMock
            .Setup(c => c.SetText(It.IsAny<string>()))
            .Callback((string text) => resavedReportText = text);
        var resaveDialogMock = new Mock<IDialogService>();
        resaveDialogMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);
        var resaveCommand = new SaveReportCommand(
            openState,
            new CarsFileWriter(),
            resaveDialogMock.Object,
            resaveClipboardMock.Object,
            _testDirectory);

        resaveCommand.Execute(null);

        // Assert - saved under the same historical group name from the file
        Assert.Equal([savedPath], Directory.GetFiles(Path.Combine(_testDirectory, "2025", "5")));
        Assert.Equal(copiedReportText, resavedReportText);
        using var resavedDocument = JsonDocument.Parse(File.ReadAllText(savedPath));
        Assert.Equal("Удалённая группа", resavedDocument.RootElement.GetProperty("group").GetString());
        Assert.Equal("2025-05-10", resavedDocument.RootElement.GetProperty("date").GetString());
        resaveDialogMock.Verify(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    #endregion
}
