using DAL.FileAccess;
using Moq;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Pages.NewDesign.CarNumberPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.UnitTests.WindowApp.Pages.CarNumberPage;

public class SaveCommandTests
{
    private readonly Mock<ICarsFileReader> _carsFileReaderMock = new();
    private readonly Mock<ICarsFileWriter> _carsFileWriterMock = new();
    private readonly Mock<IReportSessionState> _sessionStateMock = new();

    private CarNumberViewModel _viewModel;

    public SaveCommandTests()
    {
        _carsFileReaderMock
            .Setup(r => r.ReadOnlyNumbers(It.IsAny<string>()))
            .Returns(new CarsOperationInfo { Cars = [] });

        _viewModel = new CarNumberViewModel(
            _sessionStateMock.Object,
            _carsFileReaderMock.Object,
            _carsFileWriterMock.Object);
    }

    [Fact]
    public void Constructor_FileHasNumbers_InitializesNumberText()
    {
        // Arrange
        _carsFileReaderMock
            .Setup(r => r.ReadOnlyNumbers(It.IsAny<string>()))
            .Returns(new CarsOperationInfo
            {
                Cars = [new Car { Number = "111" }, new Car { Number = "222" }]
            });

        // Act
        var viewModel = new CarNumberViewModel(
            _sessionStateMock.Object,
            _carsFileReaderMock.Object,
            _carsFileWriterMock.Object);

        // Assert
        Assert.Equal("111\r\n222", viewModel.NumberText);
    }

    [Fact]
    public void Execute_NoNumberAdded_OldCarsMerged()
    {
        // Arrange
        var cars = Enumerable.Range(0, 2)
            .Select(i => new Car()
            {
                Number = i.ToString(),
                IsWorked = true,
                Was24kmET = true
            })
            .ToList();

        var newCar = new Car
        {
            Number = "2"
        };

        _sessionStateMock.SetupGet(s => s.Cars).Returns(cars);

        _viewModel.NumberText = $"{cars[0].Number}\r\n{newCar.Number}\r\n{cars[1].Number}";

        List<Car> mergedCars = new();
        bool withReset = false;

        _sessionStateMock
            .Setup(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()))
            .Callback((List<Car> c, bool reset) =>
            {
                mergedCars.AddRange(c);
                withReset = reset;
            });

        // Act
        _viewModel.SaveCommand.Execute(null);

        // Assert
        foreach (var car in mergedCars.Where(cars.Contains))
        {
            Assert.True(car.IsWorked);
            Assert.True(car.Was24kmET);
        }

        Assert.Contains(newCar.Number, mergedCars.Select(s => s.Number));
        Assert.True(withReset);

        _carsFileWriterMock.Verify(c => c.WriteCarNumbers(It.IsAny<List<Car>>(), It.IsAny<string>()), Times.Once);
    }
}
