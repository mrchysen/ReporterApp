using ReporterApp.Core.Reports;

namespace ReporterApp.UnitTests.Core.Reports;

public class ReportBuilderTests
{
    [Fact]
    public void Build_EmptyCarsList_ReturnsTitleOnly()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>();
        var date = new DateTime(2025, 5, 10);

        var expected = "Завод: Топливный + стандартный отчёт за 10.05.2025 (Суббота).";

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Build_WithCarsStatus_ReturnsExpectedReport()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true },
            new Car { Number = "222", IsWorked = true, WasScreen = true }
        };
        var date = new DateTime(2025, 5, 10);

        var expected = """
            Завод: Топливный + стандартный отчёт за 10.05.2025 (Суббота).

            111 ок.
            222 (скрин), ок.
            """;

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Build_WithFueledCar_CombinesStatusAndFuelReports()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, FuelBegin = 10, FuelEnd = 30 }
        };
        var date = new DateTime(2025, 5, 10);

        var expected = """
            Завод: Топливный + стандартный отчёт за 10.05.2025 (Суббота).

            111 заправили с 10 до 30 литров(20), ок.

            111 заправка: с 10 до 30 (20 литров).

            Итого 20 литров.
            """;

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Build_WithCars_AlwaysIncludesTitle()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true }
        };
        var date = new DateTime(2025, 5, 10);

        var expectedTitle = "Завод: Топливный + стандартный отчёт за 10.05.2025 (Суббота).";

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.StartsWith(expectedTitle, result);
    }

    [Fact]
    public void Build_NoFueledCars_DoesNotIncludeFuelSummary()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, FuelBegin = 0, FuelEnd = 0 },
            new Car { Number = "222", IsWorked = true, FuelBegin = 10, FuelEnd = 10 },
            new Car { Number = "333", IsWorked = true, FuelBegin = 5, FuelEnd = 3 }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.DoesNotContain("заправка:", result);
        Assert.DoesNotContain("Итого", result);
    }

    [Fact]
    public void Build_WithFueledCars_ReturnsExpectedFuelReportPart()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, FuelBegin = 10, FuelEnd = 50 },
            new Car { Number = "222", IsWorked = true, FuelBegin = 20, FuelEnd = 60 }
        };
        var date = new DateTime(2025, 5, 10);

        var expected = """
            Завод: Топливный + стандартный отчёт за 10.05.2025 (Суббота).

            111 заправили с 10 до 50 литров(40), ок.
            222 заправили с 20 до 60 литров(40), ок.

            111 заправка: с 10 до 50 (40 литров).
            222 заправка: с 20 до 60 (40 литров).

            Итого 80 литров.
            """;

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Build_WithApproximateFueling_ReturnsExpectedReport()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, FuelBegin = 30, FuelEnd = 0 }
        };
        var date = new DateTime(2025, 5, 10);

        var expected = """
            Завод: Топливный + стандартный отчёт за 10.05.2025 (Суббота).

            111 была заправка(около 30), ок.

            111 заправка: около 30 литров.

            Итого 30 литров.
            """;

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Build_WithMixedFueling_ReturnsExpectedReport()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, FuelBegin = 10, FuelEnd = 40 },
            new Car { Number = "222", IsWorked = true, FuelBegin = 25, FuelEnd = 0 },
            new Car { Number = "333", IsWorked = true, FuelBegin = 0, FuelEnd = 0 }
        };
        var date = new DateTime(2025, 5, 10);

        var expected = """
            Завод: Топливный + стандартный отчёт за 10.05.2025 (Суббота).

            111 заправили с 10 до 40 литров(30), ок.
            222 была заправка(около 25), ок.
            333 ок.

            111 заправка: с 10 до 40 (30 литров).
            222 заправка: около 25 литров.

            Итого 55 литров.
            """;

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(10, 20, 10)]
    [InlineData(5, 25, 20)]
    [InlineData(0, 50, 50)]
    public void Build_DifferentFuelAmounts_ReturnsCorrectTotal(int begin, int end, int expectedTotal)
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, FuelBegin = begin, FuelEnd = end }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Contains($"Итого {expectedTotal} литров.", result);
    }

    [Fact]
    public void Build_NonWorkingCar_OnlyDefaultReportPart()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = false }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Contains("111 не работал.", result);
        Assert.DoesNotContain("заправка:", result);
    }

    [Fact]
    public void Build_CarWithScreen_HasScreenMark()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, WasScreen = true }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Contains("111 (скрин), ок.", result);
    }

    [Fact]
    public void Build_CarWith24kmET_Has24kmETInfo()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, Was24kmET = true }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Contains("111 ездил на 20 км енисейского тракта.", result);
    }

    [Fact]
    public void Build_CarWithParking_HasParkingInfo()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, Parking = new List<int> { 10, 20 } }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Contains("Стоянки:", result);
        Assert.Contains("111 2 стоянки(10 мин, 20 мин).", result);
    }

    [Fact]
    public void Build_CarWithAddInfo_HasAddInfo()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "111", IsWorked = true, AddInformation = new List<string> { "Замена колеса" } }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Contains("111 Замена колеса, ок.", result);
    }

    [Fact]
    public void Build_MultipleCars_CorrectOrder()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars = new List<Car>
        {
            new Car { Number = "AAA", IsWorked = true, FuelBegin = 10, FuelEnd = 30 },
            new Car { Number = "BBB", IsWorked = true, FuelBegin = 20, FuelEnd = 50 }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        var result = reportBuilder.Build(cars, date, "Завод");

        // Assert
        Assert.Contains("AAA заправили с 10 до 30 литров(20), ок.", result);
        Assert.Contains("BBB заправили с 20 до 50 литров(30), ок.", result);
        Assert.Contains("AAA заправка: с 10 до 30 (20 литров).", result);
        Assert.Contains("BBB заправка: с 20 до 50 (30 литров).", result);
        Assert.Contains("Итого 50 литров.", result);
    }

    [Fact]
    public void Build_MultipleCalls_DoesNotKeepPreviousState()
    {
        // Arrange
        var reportBuilder = new ReportBuilder();
        var cars1 = new List<Car>
        {
            new Car { Number = "111", IsWorked = true }
        };
        var cars2 = new List<Car>
        {
            new Car { Number = "222", IsWorked = true }
        };
        var date = new DateTime(2025, 5, 10);

        // Act
        reportBuilder.Build(cars1, date, "Завод");
        var result = reportBuilder.Build(cars2, date, "Завод");

        // Assert
        Assert.Contains("222 ок.", result);
        Assert.DoesNotContain("111", result);
    }

    [Fact]
    public void ReportType_Constant_IsCorrect()
    {
        // Assert
        Assert.Equal("Топливный + стандартный отчёт", ReportBuilder.ReportType);
    }
}
