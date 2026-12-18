using Moq;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;
using System.Text.Json;

namespace ReporterApp.UnitTests.WindowApp.Commands;

public class SaveReportCommandTests : IDisposable
{
    private readonly string _testDirectory;
    private readonly DateTime _reportDate = new(2025, 5, 5);
    private readonly Mock<IReportSessionState> _sessionStateMock = new();
    private readonly Mock<IDialogService> _dialogServiceMock = new();
    private readonly Mock<IClipboardService> _clipboardServiceMock = new();
    private readonly Mock<IReportBuilder> _reportBuilderMock = new();
    private readonly SaveReportCommand _command;

    public SaveReportCommandTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), $"ReporterAppSaveCommandTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);

        SetupSession("Завод", [new Car { Number = "111", IsWorked = true, FuelBegin = 10, FuelEnd = 50 }]);
        _dialogServiceMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);

        _command = new SaveReportCommand(
            _sessionStateMock.Object,
            new CarsFileWriter(),
            _dialogServiceMock.Object,
            _clipboardServiceMock.Object,
            _testDirectory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    private void SetupSession(string groupName, List<Car> cars)
    {
        _sessionStateMock.SetupGet(s => s.ReportDate).Returns(_reportDate);
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = groupName, Numbers = cars.Select(c => c.Number).ToList() });
        _sessionStateMock.SetupGet(s => s.Cars).Returns(cars);
        _reportBuilderMock
            .Setup(b => b.Build(It.IsAny<List<Car>>(), _reportDate, groupName))
            .Returns($"{groupName}: отчёт");
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns(_reportBuilderMock.Object);
    }

    private string GetExpectedPath(string groupName)
        => Path.Combine(_testDirectory, "2025", "5", $"05.05.2025 {groupName}.car.json");

    #region CanExecute Tests

    [Fact]
    public void CanExecute_ReportBuilderIsNull_ReturnsFalse()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns((IReportBuilder?)null);

        // Act
        var result = _command.CanExecute(null);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanExecute_ReportBuilderIsSet_ReturnsTrue()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns(new Mock<IReportBuilder>().Object);

        // Act
        var result = _command.CanExecute(null);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region Execute Tests

    [Fact]
    public void Execute_ValidSession_WritesNewFormatToDateAndGroupPath()
    {
        // Act
        _command.Execute(null);

        // Assert
        var path = GetExpectedPath("Завод");
        Assert.True(File.Exists(path));

        var content = File.ReadAllText(path);
        using var document = JsonDocument.Parse(content);
        var root = document.RootElement;
        Assert.Equal(1, root.GetProperty("version").GetInt32());
        Assert.Equal("Завод", root.GetProperty("group").GetString());
        Assert.Equal("2025-05-05", root.GetProperty("date").GetString());
        var cars = root.GetProperty("cars");
        Assert.Equal(1, cars.GetArrayLength());
        Assert.Equal("111", cars[0].GetProperty("Number").GetString());
        Assert.True(cars[0].GetProperty("IsWorked").GetBoolean());
        Assert.Equal(10, cars[0].GetProperty("FuelBegin").GetInt32());
        Assert.Equal(50, cars[0].GetProperty("FuelEnd").GetInt32());
    }

    [Fact]
    public void Execute_ValidSession_CopiesReportTextWithGroupAndShowsSavedMessage()
    {
        // Act
        _command.Execute(null);

        // Assert
        _reportBuilderMock.Verify(
            b => b.Build(It.Is<List<Car>>(c => c.Count == 1 && c[0].Number == "111"), _reportDate, "Завод"),
            Times.Once);
        _clipboardServiceMock.Verify(c => c.SetText("Завод: отчёт"), Times.Once);
        _dialogServiceMock.Verify(d => d.ShowMessage("Файл сохранён.", "Информация"), Times.Once);
    }

    [Fact]
    public void Execute_ExistingFile_ConfirmFalse_DoesNotOverwriteOrCopy()
    {
        // Arrange
        var path = GetExpectedPath("Завод");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "old content");
        _dialogServiceMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(false);

        // Act
        _command.Execute(null);

        // Assert
        Assert.Equal("old content", File.ReadAllText(path));
        _dialogServiceMock.Verify(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _clipboardServiceMock.Verify(c => c.SetText(It.IsAny<string>()), Times.Never);
        _dialogServiceMock.Verify(d => d.ShowMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_ExistingFile_ConfirmTrue_OverwritesAndCopiesReportText()
    {
        // Arrange
        var path = GetExpectedPath("Завод");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "old content");

        // Act
        _command.Execute(null);

        // Assert
        var content = File.ReadAllText(path);
        Assert.DoesNotContain("old content", content);
        using var document = JsonDocument.Parse(content);
        Assert.Equal("Завод", document.RootElement.GetProperty("group").GetString());
        _dialogServiceMock.Verify(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _clipboardServiceMock.Verify(c => c.SetText("Завод: отчёт"), Times.Once);
        _dialogServiceMock.Verify(d => d.ShowMessage("Файл сохранён.", "Информация"), Times.Once);
    }

    [Fact]
    public void Execute_TwoGroupsSameDate_SavesSeparateFilesWithoutOverwritePrompt()
    {
        // Act
        _command.Execute(null);

        SetupSession("Лесовхоз", [new Car { Number = "222" }]);
        _command.Execute(null);

        // Assert
        var plantPath = GetExpectedPath("Завод");
        var forestPath = GetExpectedPath("Лесовхоз");
        Assert.True(File.Exists(plantPath));
        Assert.True(File.Exists(forestPath));

        using var plantDocument = JsonDocument.Parse(File.ReadAllText(plantPath));
        using var forestDocument = JsonDocument.Parse(File.ReadAllText(forestPath));
        Assert.Equal("Завод", plantDocument.RootElement.GetProperty("group").GetString());
        Assert.Equal("111", plantDocument.RootElement.GetProperty("cars")[0].GetProperty("Number").GetString());
        Assert.Equal("Лесовхоз", forestDocument.RootElement.GetProperty("group").GetString());
        Assert.Equal("222", forestDocument.RootElement.GetProperty("cars")[0].GetProperty("Number").GetString());
        _dialogServiceMock.Verify(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_HistoricalGroupNameFromOpenedReport_SavesUnderHistoricalGroupName()
    {
        // Arrange
        SetupSession("Удалённая группа", [new Car { Number = "333", IsWorked = true }]);

        // Act
        _command.Execute(null);

        // Assert
        var path = GetExpectedPath("Удалённая группа");
        Assert.True(File.Exists(path));
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        Assert.Equal("Удалённая группа", document.RootElement.GetProperty("group").GetString());
        Assert.Equal("333", document.RootElement.GetProperty("cars")[0].GetProperty("Number").GetString());
    }

    #endregion
}
