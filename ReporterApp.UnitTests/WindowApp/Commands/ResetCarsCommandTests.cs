using DAL.FileAccess;
using Moq;
using ReporterApp.DAL;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Commands;

namespace ReporterApp.UnitTests.WindowApp.Commands;

public class ResetCarsCommandTests
{
    private readonly Mock<ICarsFileReader> _carsFileReaderMock = new();
    private readonly Mock<IReportSessionState> _sessionStateMock = new();
    private readonly ResetCarsCommand _command;

    public ResetCarsCommandTests()
    {
        _command = new ResetCarsCommand(_carsFileReaderMock.Object, _sessionStateMock.Object);
    }

    #region Execute Tests

    [Fact]
    public void Execute_ValidNumbersFile_ReadsCarsAndSetsStateWithReset()
    {
        // Arrange
        var cars = new List<Car> { new() { Number = "111" }, new() { Number = "222" } };
        _carsFileReaderMock
            .Setup(r => r.ReadOnlyNumbers(FilesConfiguration.GetCarsNumbersFilePath))
            .Returns(new CarsOperationInfo { Cars = cars });

        // Act
        _command.Execute(null);

        // Assert
        _sessionStateMock.Verify(s => s.SetCars(cars, true), Times.Once);
    }

    [Fact]
    public void Execute_ReaderReturnsNullCars_SetsEmptyListWithReset()
    {
        // Arrange
        _carsFileReaderMock
            .Setup(r => r.ReadOnlyNumbers(It.IsAny<string>()))
            .Returns(new CarsOperationInfo { Cars = null! });

        // Act
        _command.Execute(null);

        // Assert
        _sessionStateMock.Verify(
            s => s.SetCars(It.Is<List<Car>>(c => c.Count == 0), true),
            Times.Once);
    }

    #endregion
}
