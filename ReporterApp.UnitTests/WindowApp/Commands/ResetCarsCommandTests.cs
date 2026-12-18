using DAL.FileAccess;
using Moq;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Commands;

namespace ReporterApp.UnitTests.WindowApp.Commands;

public class ResetCarsCommandTests
{
    private readonly Mock<ICarGroupsStore> _carGroupsStoreMock = new();
    private readonly Mock<IReportSessionState> _sessionStateMock = new();
    private readonly ResetCarsCommand _command;

    public ResetCarsCommandTests()
    {
        _command = new ResetCarsCommand(_carGroupsStoreMock.Object, _sessionStateMock.Object);
    }

    private void SetupActiveGroup(string name)
    {
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = name, Numbers = [] });
    }

    private void SetupStoredGroups(params CarGroup[] groups)
    {
        _carGroupsStoreMock
            .Setup(s => s.Load(FilesConfiguration.GetCarGroupsFilePath))
            .Returns(new CarGroupsOperationInfo
            {
                Data = new CarGroupsData { Groups = [.. groups] },
                Result = FileOperationResult.Success
            });
    }

    #region CanExecute Tests

    [Fact]
    public void CanExecute_ReportNotOpen_ReturnsFalse()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns((IReportBuilder?)null);
        SetupActiveGroup("Завод");

        // Act
        var result = _command.CanExecute(null);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanExecute_ActiveGroupMissing_ReturnsFalse()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns(new Mock<IReportBuilder>().Object);
        _sessionStateMock.SetupGet(s => s.ActiveGroup).Returns((CarGroup?)null);

        // Act
        var result = _command.CanExecute(null);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanExecute_ReportOpenWithActiveGroup_ReturnsTrue()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns(new Mock<IReportBuilder>().Object);
        SetupActiveGroup("Завод");

        // Act
        var result = _command.CanExecute(null);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region Execute Tests

    [Fact]
    public void Execute_ActiveGroupExists_LoadsFreshCarsFromActiveGroupNumbersWithReset()
    {
        // Arrange
        SetupActiveGroup("Завод");
        SetupStoredGroups(
            new CarGroup { Name = "Лесовхоз", Numbers = ["999"] },
            new CarGroup { Name = "Завод", Numbers = ["111", "222", "222"] });
        List<Car>? cars = null;
        _sessionStateMock
            .Setup(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()))
            .Callback((List<Car> value, bool _) => cars = value);

        // Act
        _command.Execute(null);

        // Assert
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), true), Times.Once);
        Assert.NotNull(cars);
        Assert.Equal(["111", "222", "222"], cars.Select(c => c.Number));
        Assert.All(cars, c =>
        {
            Assert.False(c.IsWorked);
            Assert.Equal(0, c.FuelBegin);
            Assert.Equal(0, c.FuelEnd);
        });
        Assert.NotSame(cars[0], cars[1]);
    }

    [Fact]
    public void Execute_ActiveGroupNameMatchesCaseInsensitive_UsesGroup()
    {
        // Arrange
        SetupActiveGroup("завод");
        SetupStoredGroups(new CarGroup { Name = "Завод", Numbers = ["111"] });

        // Act
        _command.Execute(null);

        // Assert
        _sessionStateMock.Verify(
            s => s.SetCars(It.Is<List<Car>>(c => c.Count == 1 && c[0].Number == "111"), true),
            Times.Once);
    }

    [Fact]
    public void Execute_ActiveGroupNotInStore_SetsEmptyListWithReset()
    {
        // Arrange
        SetupActiveGroup("Удалённая");
        SetupStoredGroups(new CarGroup { Name = "Завод", Numbers = ["111"] });

        // Act
        _command.Execute(null);

        // Assert
        _sessionStateMock.Verify(
            s => s.SetCars(It.Is<List<Car>>(c => c.Count == 0), true),
            Times.Once);
    }

    [Fact]
    public void Execute_DoesNotChangeDateOrActiveGroup()
    {
        // Arrange
        SetupActiveGroup("Завод");
        SetupStoredGroups(new CarGroup { Name = "Завод", Numbers = ["111"] });

        // Act
        _command.Execute(null);

        // Assert
        _sessionStateMock.Verify(s => s.SetDate(It.IsAny<DateTime>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
    }

    [Fact]
    public void Execute_NoActiveGroup_DoesNothing()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ActiveGroup).Returns((CarGroup?)null);

        // Act
        _command.Execute(null);

        // Assert
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
        _carGroupsStoreMock.Verify(s => s.Load(It.IsAny<string>()), Times.Never);
    }

    #endregion
}
