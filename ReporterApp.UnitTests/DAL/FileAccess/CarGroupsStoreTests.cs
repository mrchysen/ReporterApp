using DAL.FileAccess;
using ReporterApp.Core.Cars;
using ReporterApp.DAL.FileAccess;

namespace ReporterApp.UnitTests.DAL.FileAccess;

public class CarGroupsStoreTests : IDisposable
{
    private readonly string _testDirectory;
    private readonly string _filePath;

    public CarGroupsStoreTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), $"ReporterAppGroupsTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);
        _filePath = Path.Combine(_testDirectory, "CarGroups.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    #region Load Tests

    [Fact]
    public void Load_FileDoesNotExist_ReturnsEmptyGroups()
    {
        // Arrange
        ICarGroupsStore store = new CarGroupsStore();

        // Act
        var result = store.Load(_filePath);

        // Assert
        Assert.Equal(FileOperationResult.Info, result.Result);
        Assert.Empty(result.Data.Groups);
        Assert.Null(result.Data.LastSelectedGroup);
    }

    [Fact]
    public void Load_LastSelectedGroupNotInGroups_SelectsFirstGroup()
    {
        // Arrange
        File.WriteAllText(_filePath, """
            {
              "Groups": [
                { "Name": "Первая", "Numbers": ["111"] },
                { "Name": "Вторая", "Numbers": ["222"] }
              ],
              "LastSelectedGroup": "Удалённая"
            }
            """);
        ICarGroupsStore store = new CarGroupsStore();

        // Act
        var result = store.Load(_filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        Assert.Equal("Первая", result.Data.LastSelectedGroup);
    }

    [Fact]
    public void Load_NoGroups_LastSelectedGroupIsNull()
    {
        // Arrange
        File.WriteAllText(_filePath, """
            {
              "Groups": [],
              "LastSelectedGroup": "РУСАЛ"
            }
            """);
        ICarGroupsStore store = new CarGroupsStore();

        // Act
        var result = store.Load(_filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        Assert.Empty(result.Data.Groups);
        Assert.Null(result.Data.LastSelectedGroup);
    }

    [Fact]
    public void Load_InvalidJson_ReturnsErrorResult()
    {
        // Arrange
        File.WriteAllText(_filePath, "{ invalid json }");
        ICarGroupsStore store = new CarGroupsStore();

        // Act
        var result = store.Load(_filePath);

        // Assert
        Assert.Equal(FileOperationResult.Error, result.Result);
        Assert.Contains("Error:", result.Message);
        Assert.Empty(result.Data.Groups);
        Assert.Null(result.Data.LastSelectedGroup);
    }

    #endregion

    #region Save Tests

    [Fact]
    public void Save_GroupsWithDuplicateNumbersInsideGroup_LoadReturnsAllGroupsAndNumbers()
    {
        // Arrange
        ICarGroupsStore store = new CarGroupsStore();
        var data = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Лесовхоз", Numbers = ["111", "222", "222"] },
                new CarGroup { Name = "Завод", Numbers = ["333"] }
            ],
            LastSelectedGroup = "Завод"
        };

        // Act
        var saveResult = store.Save(data, _filePath);
        var loadResult = store.Load(_filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, saveResult.Result);
        Assert.Equal(FileOperationResult.Success, loadResult.Result);
        Assert.Equal(2, loadResult.Data.Groups.Count);

        var forestGroup = loadResult.Data.Groups[0];
        Assert.Equal("Лесовхоз", forestGroup.Name);
        Assert.Equal(["111", "222", "222"], forestGroup.Numbers);

        var plantGroup = loadResult.Data.Groups[1];
        Assert.Equal("Завод", plantGroup.Name);
        Assert.Equal(["333"], plantGroup.Numbers);
        Assert.Equal("Завод", loadResult.Data.LastSelectedGroup);
    }

    [Fact]
    public void Save_CyrillicNames_WritesReadableTextWithoutUnicodeEscapes()
    {
        // Arrange
        ICarGroupsStore store = new CarGroupsStore();
        var data = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Новая группа", Numbers = ["120", "222"] }
            ],
            LastSelectedGroup = "Новая группа"
        };

        // Act
        var result = store.Save(data, _filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        var json = File.ReadAllText(_filePath);
        Assert.Contains("Новая группа", json);
        Assert.DoesNotContain("\\u041D", json);
    }

    [Fact]
    public void Save_LastSelectedGroup_ThenLoadPreservesSelection()
    {
        // Arrange
        ICarGroupsStore store = new CarGroupsStore();
        var data = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = [] },
                new CarGroup { Name = "Вторая", Numbers = [] }
            ],
            LastSelectedGroup = "Вторая"
        };

        // Act
        store.Save(data, _filePath);
        var loadResult = store.Load(_filePath);

        // Assert
        Assert.Equal("Вторая", loadResult.Data.LastSelectedGroup);
    }

    [Fact]
    public void Save_LastSelectedGroupNotInGroups_StoresFirstGroupAsSelected()
    {
        // Arrange
        ICarGroupsStore store = new CarGroupsStore();
        var data = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = [] },
                new CarGroup { Name = "Вторая", Numbers = [] }
            ],
            LastSelectedGroup = "Несуществующая"
        };

        // Act
        var result = store.Save(data, _filePath);
        var loadResult = store.Load(_filePath);

        // Assert
        Assert.Equal(FileOperationResult.Success, result.Result);
        Assert.Equal("Первая", loadResult.Data.LastSelectedGroup);
    }

    [Fact]
    public void Save_InvalidPath_ReturnsErrorResult()
    {
        // Arrange
        ICarGroupsStore store = new CarGroupsStore();
        var data = new CarGroupsData { Groups = [new CarGroup { Name = "Первая", Numbers = [] }] };
        var blockerFilePath = Path.Combine(_testDirectory, "blocker");
        File.WriteAllText(blockerFilePath, "not a directory");
        var invalidPath = Path.Combine(blockerFilePath, "CarGroups.json");

        // Act
        var result = store.Save(data, invalidPath);

        // Assert
        Assert.Equal(FileOperationResult.Error, result.Result);
        Assert.Contains("Error:", result.Message);
    }

    #endregion
}
