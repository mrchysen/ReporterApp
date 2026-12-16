using ReporterApp.Core.Cars;

namespace ReporterApp.UnitTests.Core.Cars;

public class CarGroupValidatorTests
{
    #region Validate Tests

    [Fact]
    public void Validate_EmptyGroups_ReturnsNull()
    {
        // Arrange
        var groups = new List<CarGroup>();

        // Act
        var error = CarGroupValidator.Validate(groups);

        // Assert
        Assert.Null(error);
    }

    [Fact]
    public void Validate_ValidGroups_ReturnsNull()
    {
        // Arrange
        var groups = new List<CarGroup>
        {
            new() { Name = "Лесовхоз", Numbers = ["111", "222"] },
            new() { Name = "Завод", Numbers = ["333"] }
        };

        // Act
        var error = CarGroupValidator.Validate(groups);

        // Assert
        Assert.Null(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyGroupName_ReturnsErrorMessage(string name)
    {
        // Arrange
        var groups = new List<CarGroup> { new() { Name = name } };

        // Act
        var error = CarGroupValidator.Validate(groups);

        // Assert
        Assert.Contains("пуст", error);
    }

    [Theory]
    [InlineData('<')]
    [InlineData('>')]
    [InlineData(':')]
    [InlineData('"')]
    [InlineData('/')]
    [InlineData('\\')]
    [InlineData('|')]
    [InlineData('?')]
    [InlineData('*')]
    public void Validate_GroupNameWithInvalidCharacter_ReturnsErrorMessage(char invalidChar)
    {
        // Arrange
        var groups = new List<CarGroup> { new() { Name = $"Завод{invalidChar}" } };

        // Act
        var error = CarGroupValidator.Validate(groups);

        // Assert
        Assert.Contains("недопустим", error);
    }

    [Theory]
    [InlineData("Завод", "Завод")]
    [InlineData("Завод", "завод")]
    public void Validate_DuplicateGroupNames_ReturnsErrorMessage(string firstName, string secondName)
    {
        // Arrange
        var groups = new List<CarGroup>
        {
            new() { Name = firstName },
            new() { Name = secondName }
        };

        // Act
        var error = CarGroupValidator.Validate(groups);

        // Assert
        Assert.Contains("существует", error);
    }

    [Fact]
    public void Validate_SameNumberInTwoGroups_ReturnsErrorMessage()
    {
        // Arrange
        var groups = new List<CarGroup>
        {
            new() { Name = "Первая", Numbers = ["111", "222"] },
            new() { Name = "Вторая", Numbers = ["222"] }
        };

        // Act
        var error = CarGroupValidator.Validate(groups);

        // Assert
        Assert.Contains("222", error);
    }

    [Fact]
    public void Validate_DuplicateNumbersInsideOneGroup_ReturnsNull()
    {
        // Arrange
        var groups = new List<CarGroup>
        {
            new() { Name = "Завод", Numbers = ["333", "333"] }
        };

        // Act
        var error = CarGroupValidator.Validate(groups);

        // Assert
        Assert.Null(error);
    }

    #endregion
}
