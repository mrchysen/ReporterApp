using ReporterApp.Core.Cars;

namespace ReporterApp.UnitTests.Core.Cars;

public class CarGroupCarsTests
{
    #region CreateFresh Tests

    [Fact]
    public void CreateFresh_GroupWithNumbers_CreatesCleanCarsInOrder()
    {
        // Arrange
        var group = new CarGroup { Name = "Завод", Numbers = ["111", "222"] };

        // Act
        var cars = CarGroupCars.CreateFresh(group);

        // Assert
        Assert.Collection(
            cars,
            car =>
            {
                Assert.Equal("111", car.Number);
                Assert.False(car.IsWorked);
                Assert.Equal(0, car.FuelBegin);
                Assert.Equal(0, car.FuelEnd);
                Assert.Empty(car.Parking);
                Assert.Empty(car.AddInformation);
            },
            car => Assert.Equal("222", car.Number));
    }

    [Fact]
    public void CreateFresh_DuplicateNumbers_CreatesSeparateCars()
    {
        // Arrange
        var group = new CarGroup { Name = "Завод", Numbers = ["333", "333"] };

        // Act
        var cars = CarGroupCars.CreateFresh(group);

        // Assert
        Assert.Equal(2, cars.Count);
        Assert.Equal(["333", "333"], cars.Select(c => c.Number));
        Assert.NotSame(cars[0], cars[1]);
    }

    [Fact]
    public void CreateFresh_EmptyNumbers_ReturnsEmptyList()
    {
        // Arrange
        var group = new CarGroup { Name = "Завод", Numbers = [] };

        // Act
        var cars = CarGroupCars.CreateFresh(group);

        // Assert
        Assert.Empty(cars);
    }

    #endregion

    #region Merge Tests

    [Fact]
    public void Merge_ExistingCarMatchesNumber_PreservesCarData()
    {
        // Arrange
        var existing = new Car
        {
            Number = "111",
            IsWorked = true,
            FuelBegin = 10,
            FuelEnd = 30,
            WasScreen = true,
            Was24kmET = true,
            Parking = [10, 20],
            AddInformation = ["Инфо"]
        };
        var group = new CarGroup { Name = "Завод", Numbers = ["111"] };

        // Act
        var merged = CarGroupCars.Merge(group, [existing]);

        // Assert
        var car = Assert.Single(merged);
        Assert.Same(existing, car);
    }

    [Fact]
    public void Merge_NewNumberInGroup_AddsFreshCar()
    {
        // Arrange
        var existing = new Car { Number = "111", IsWorked = true };
        var group = new CarGroup { Name = "Завод", Numbers = ["111", "222"] };

        // Act
        var merged = CarGroupCars.Merge(group, [existing]);

        // Assert
        Assert.Equal(2, merged.Count);
        Assert.Same(existing, merged[0]);
        Assert.Equal("222", merged[1].Number);
        Assert.False(merged[1].IsWorked);
    }

    [Fact]
    public void Merge_RemovedNumber_RemovesCar()
    {
        // Arrange
        var kept = new Car { Number = "111" };
        var removed = new Car { Number = "222" };
        var group = new CarGroup { Name = "Завод", Numbers = ["111"] };

        // Act
        var merged = CarGroupCars.Merge(group, [kept, removed]);

        // Assert
        var car = Assert.Single(merged);
        Assert.Same(kept, car);
    }

    [Fact]
    public void Merge_DuplicateNumbersInGroup_KeepsSeparateCarsWithTheirData()
    {
        // Arrange
        var first = new Car { Number = "333", FuelBegin = 10, FuelEnd = 20 };
        var second = new Car { Number = "333", FuelBegin = 30, FuelEnd = 40 };
        var group = new CarGroup { Name = "Завод", Numbers = ["333", "333"] };

        // Act
        var merged = CarGroupCars.Merge(group, [first, second]);

        // Assert
        Assert.Equal(2, merged.Count);
        Assert.Same(first, merged[0]);
        Assert.Same(second, merged[1]);
    }

    [Fact]
    public void Merge_MoreGroupDuplicatesThanExisting_AddsFreshDuplicate()
    {
        // Arrange
        var first = new Car { Number = "333", IsWorked = true };
        var group = new CarGroup { Name = "Завод", Numbers = ["333", "333"] };

        // Act
        var merged = CarGroupCars.Merge(group, [first]);

        // Assert
        Assert.Equal(2, merged.Count);
        Assert.Same(first, merged[0]);
        Assert.Equal("333", merged[1].Number);
        Assert.NotSame(first, merged[1]);
    }

    [Fact]
    public void Merge_FewerGroupDuplicatesThanExisting_DropsExtraDuplicate()
    {
        // Arrange
        var first = new Car { Number = "333" };
        var second = new Car { Number = "333" };
        var group = new CarGroup { Name = "Завод", Numbers = ["333"] };

        // Act
        var merged = CarGroupCars.Merge(group, [first, second]);

        // Assert
        var car = Assert.Single(merged);
        Assert.Same(first, car);
    }

    [Fact]
    public void Merge_EmptyGroup_RemovesAllCars()
    {
        // Arrange
        var existing = new List<Car> { new() { Number = "111" }, new() { Number = "222" } };
        var group = new CarGroup { Name = "Завод", Numbers = [] };

        // Act
        var merged = CarGroupCars.Merge(group, existing);

        // Assert
        Assert.Empty(merged);
    }

    [Fact]
    public void Merge_OrderOfGroupNumbers_UsesGroupOrder()
    {
        // Arrange
        var first = new Car { Number = "111" };
        var second = new Car { Number = "222" };
        var group = new CarGroup { Name = "Завод", Numbers = ["222", "111"] };

        // Act
        var merged = CarGroupCars.Merge(group, [first, second]);

        // Assert
        Assert.Equal(["222", "111"], merged.Select(c => c.Number));
        Assert.Same(second, merged[0]);
        Assert.Same(first, merged[1]);
    }

    #endregion
}
