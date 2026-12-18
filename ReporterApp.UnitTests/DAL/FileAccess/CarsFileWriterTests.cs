using DAL.FileAccess;
using ReporterApp.Core.Reports;
using ReporterApp.DAL.FileAccess;
using System.Text.Json;

namespace ReporterApp.UnitTests.DAL.FileAccess;

public class CarsFileWriterTests : IDisposable
{
    private readonly string _testDirectory;

    public CarsFileWriterTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), $"ReporterAppWriterTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    #region WriteJson Tests

    [Fact]
    public void WriteJson_ValidReport_WritesNewFormatJsonToFile()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var report = new SavedReport
        {
            Version = 1,
            Group = "РУСАЛ",
            Date = new DateTime(2025, 5, 10),
            Cars =
            [
                new Car { Number = "A123BC", IsWorked = true, FuelBegin = 10, FuelEnd = 50 },
                new Car { Number = "X456YX", IsWorked = false }
            ]
        };
        var filePath = Path.Combine(_testDirectory, "test_output.json");

        // Act
        var result = writer.WriteJson(report, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        Assert.Equal("РУСАЛ", result.Group);
        Assert.Equal(new DateTime(2025, 5, 10), result.Date);
        Assert.Equal(2, result.Cars.Count);
        Assert.True(File.Exists(filePath));

        var content = File.ReadAllText(filePath);
        using var document = JsonDocument.Parse(content);
        var root = document.RootElement;
        Assert.Equal(1, root.GetProperty("version").GetInt32());
        Assert.Equal("РУСАЛ", root.GetProperty("group").GetString());
        Assert.Equal("2025-05-10", root.GetProperty("date").GetString());
        var cars = root.GetProperty("cars");
        Assert.Equal(2, cars.GetArrayLength());
        Assert.Equal("A123BC", cars[0].GetProperty("Number").GetString());
        Assert.Equal("X456YX", cars[1].GetProperty("Number").GetString());
    }

    [Fact]
    public void WriteJson_EmptyCarsList_WritesEmptyCarsArray()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var report = new SavedReport
        {
            Group = "Завод",
            Date = new DateTime(2025, 5, 10),
            Cars = []
        };
        var filePath = Path.Combine(_testDirectory, "empty_output.json");

        // Act
        var result = writer.WriteJson(report, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        Assert.True(File.Exists(filePath));

        var content = File.ReadAllText(filePath);
        using var document = JsonDocument.Parse(content);
        Assert.Equal(0, document.RootElement.GetProperty("cars").GetArrayLength());
        Assert.Equal("Завод", document.RootElement.GetProperty("group").GetString());
    }

    [Fact]
    public void WriteJson_InvalidPath_ReturnsErrorResult()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var report = new SavedReport
        {
            Group = "Завод",
            Date = new DateTime(2025, 5, 10),
            Cars = [new Car { Number = "A123BC" }]
        };
        var invalidPath = "Z:\\NonExistentDrive\\test.json";

        // Act
        var result = writer.WriteJson(report, invalidPath);

        // Assert
        Assert.Equal(FileOperationResult.Error, result.Result);
        Assert.Contains("Error:", result.Message);
    }

    [Fact]
    public void WriteJson_CarWithAllProperties_SerializesAllProperties()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var report = new SavedReport
        {
            Group = "Завод",
            Date = new DateTime(2025, 5, 10),
            Cars =
            [
                new Car
                {
                    Number = "A123BC",
                    IsWorked = true,
                    FuelBegin = 10,
                    FuelEnd = 50,
                    WasScreen = true,
                    Was24kmET = true,
                    Parking = new List<int> { 10, 20 },
                    AddInformation = new List<string> { "Инфо 1" }
                }
            ]
        };
        var filePath = Path.Combine(_testDirectory, "full_car.json");

        // Act
        var result = writer.WriteJson(report, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);

        var content = File.ReadAllText(filePath);
        using var document = JsonDocument.Parse(content);
        var car = document.RootElement.GetProperty("cars")[0];
        Assert.True(car.GetProperty("IsWorked").GetBoolean());
        Assert.Equal(10, car.GetProperty("FuelBegin").GetInt32());
        Assert.Equal(50, car.GetProperty("FuelEnd").GetInt32());
        Assert.True(car.GetProperty("WasScreen").GetBoolean());
        Assert.True(car.GetProperty("Was24kmET").GetBoolean());
        Assert.Equal([10, 20], car.GetProperty("Parking").EnumerateArray().Select(e => e.GetInt32()));
        Assert.Equal(["Инфо 1"], car.GetProperty("AddInformation").EnumerateArray().Select(e => e.GetString()));
    }

    [Fact]
    public void WriteJson_OverwritesExistingFile_OverwritesContent()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var filePath = Path.Combine(_testDirectory, "overwrite_test.json");

        // Write initial content
        var initialReport = new SavedReport
        {
            Group = "OLD",
            Date = new DateTime(2025, 5, 10),
            Cars = [new Car { Number = "OLD" }]
        };
        writer.WriteJson(initialReport, filePath);

        // Act - overwrite with new content
        var newReport = new SavedReport
        {
            Group = "NEW",
            Date = new DateTime(2025, 5, 11),
            Cars = [new Car { Number = "NEW1" }, new Car { Number = "NEW2" }]
        };
        var result = writer.WriteJson(newReport, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);

        var content = File.ReadAllText(filePath);
        using var document = JsonDocument.Parse(content);
        Assert.Equal("NEW", document.RootElement.GetProperty("group").GetString());
        var cars = document.RootElement.GetProperty("cars");
        Assert.Equal(2, cars.GetArrayLength());
        Assert.Equal("NEW1", cars[0].GetProperty("Number").GetString());
        Assert.Equal("NEW2", cars[1].GetProperty("Number").GetString());
        Assert.DoesNotContain("OLD", content);
    }

    [Fact]
    public void WriteJson_CyrillicGroupName_WritesReadableTextWithoutUnicodeEscapes()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var report = new SavedReport
        {
            Group = "РУСАЛ",
            Date = new DateTime(2025, 5, 10),
            Cars = []
        };
        var filePath = Path.Combine(_testDirectory, "cyrillic_group.json");

        // Act
        var result = writer.WriteJson(report, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        var content = File.ReadAllText(filePath);
        Assert.Contains("РУСАЛ", content);
        Assert.DoesNotContain("\\u0420", content);
    }

    #endregion

    #region WriteCarNumbers Tests

    [Fact]
    public void WriteCarNumbers_ValidCarsList_WritesNumbersToFile()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var cars = new List<Car>
        {
            new Car { Number = "A123BC" },
            new Car { Number = "X456YX" },
            new Car { Number = "B789CC" }
        };
        var filePath = Path.Combine(_testDirectory, "numbers_output.txt");

        // Act
        var result = writer.WriteCarNumbers(cars, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        Assert.True(File.Exists(filePath));

        var content = File.ReadAllText(filePath);
        var lines = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, lines.Length);
        Assert.Equal("A123BC", lines[0]);
        Assert.Equal("X456YX", lines[1]);
        Assert.Equal("B789CC", lines[2]);
    }

    [Fact]
    public void WriteCarNumbers_EmptyCarsList_WritesEmptyFile()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var cars = new List<Car>();
        var filePath = Path.Combine(_testDirectory, "empty_numbers.txt");

        // Act
        var result = writer.WriteCarNumbers(cars, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        Assert.True(File.Exists(filePath));

        var content = File.ReadAllText(filePath);
        Assert.Equal(string.Empty, content);
    }

    [Fact]
    public void WriteCarNumbers_SingleCar_WritesSingleNumber()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var cars = new List<Car> { new Car { Number = "A123BC" } };
        var filePath = Path.Combine(_testDirectory, "single_number.txt");

        // Act
        var result = writer.WriteCarNumbers(cars, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);

        var content = File.ReadAllText(filePath);
        Assert.Equal("A123BC", content);
    }

    [Fact]
    public void WriteCarNumbers_InvalidPath_ReturnsErrorResult()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var cars = new List<Car> { new Car { Number = "A123BC" } };
        var invalidPath = "Z:\\NonExistentDrive\\numbers.txt";

        // Act
        var result = writer.WriteCarNumbers(cars, invalidPath);

        // Assert
        Assert.Equal(FileOperationResult.Error, result.Result);
        Assert.Contains("Error:", result.Message);
    }

    [Fact]
    public void WriteCarNumbers_CarsWithEmptyNumbers_WritesEmptyLines()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var cars = new List<Car>
        {
            new Car { Number = "A123BC" },
            new Car { Number = string.Empty },
            new Car { Number = "X456YX" }
        };
        var filePath = Path.Combine(_testDirectory, "with_empty.txt");

        // Act
        var result = writer.WriteCarNumbers(cars, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);

        var content = File.ReadAllText(filePath);
        var lines = content.Split("\r\n", StringSplitOptions.None);
        Assert.Equal(3, lines.Length);
        Assert.Equal("A123BC", lines[0]);
        Assert.Equal(string.Empty, lines[1]);
        Assert.Equal("X456YX", lines[2]);
    }

    [Fact]
    public void WriteCarNumbers_OverwritesExistingFile_OverwritesContent()
    {
        // Arrange
        ICarsFileWriter writer = new CarsFileWriter();
        var filePath = Path.Combine(_testDirectory, "overwrite_numbers.txt");

        // Write initial content
        var initialCars = new List<Car> { new Car { Number = "OLD" } };
        writer.WriteCarNumbers(initialCars, filePath);

        // Act - overwrite with new content
        var newCars = new List<Car>
        {
            new Car { Number = "NEW1" },
            new Car { Number = "NEW2" }
        };
        var result = writer.WriteCarNumbers(newCars, filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);

        var content = File.ReadAllText(filePath);
        var lines = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.Equal("NEW1", lines[0]);
        Assert.Equal("NEW2", lines[1]);
        Assert.DoesNotContain("OLD", content);
    }

    #endregion
}
