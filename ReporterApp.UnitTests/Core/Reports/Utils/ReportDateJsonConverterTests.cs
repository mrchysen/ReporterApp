using ReporterApp.Core.Reports.Utils;
using System.Text.Json;

namespace ReporterApp.UnitTests.Core.Reports.Utils;

public class ReportDateJsonConverterTests
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new ReportDateJsonConverter() }
    };

    [Fact]
    public void Serialize_Date_WritesDateOnlyString()
    {
        // Arrange
        var date = new DateTime(2025, 5, 10);

        // Act
        var json = JsonSerializer.Serialize(date, Options);

        // Assert
        Assert.Equal("\"2025-05-10\"", json);
    }

    [Fact]
    public void Deserialize_DateOnlyString_ReturnsDate()
    {
        // Act
        var date = JsonSerializer.Deserialize<DateTime>("\"2025-05-10\"", Options);

        // Assert
        Assert.Equal(new DateTime(2025, 5, 10), date);
    }

    [Fact]
    public void Deserialize_StandardIsoDateTime_ReturnsDate()
    {
        // Act
        var date = JsonSerializer.Deserialize<DateTime>("\"2025-05-10T00:00:00\"", Options);

        // Assert
        Assert.Equal(new DateTime(2025, 5, 10), date);
    }

    [Fact]
    public void Deserialize_Null_ReturnsDefault()
    {
        // Act
        var date = JsonSerializer.Deserialize<DateTime>("null", Options);

        // Assert
        Assert.Equal(default, date);
    }

    [Fact]
    public void Deserialize_InvalidString_ThrowsJsonException()
    {
        // Act & Assert
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<DateTime>("\"not a date\"", Options));
    }

    [Fact]
    public void Deserialize_Number_ThrowsJsonException()
    {
        // Act & Assert
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<DateTime>("123", Options));
    }
}
