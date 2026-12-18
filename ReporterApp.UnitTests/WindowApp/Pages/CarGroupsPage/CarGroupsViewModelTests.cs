using DAL.FileAccess;
using Moq;
using ReporterApp.Core.Cars;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Pages.NewDesign.CarGroupsPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.UnitTests.WindowApp.Pages.CarGroupsPage;

public class CarGroupsViewModelTests
{
    private readonly Mock<ICarGroupsStore> _groupsStoreMock = new();
    private readonly Mock<IDialogService> _dialogServiceMock = new();
    private readonly Mock<IReportSessionState> _sessionStateMock = new();

    public CarGroupsViewModelTests()
    {
        _groupsStoreMock
            .Setup(s => s.Load(It.IsAny<string>()))
            .Returns(new CarGroupsOperationInfo
            {
                Data = new CarGroupsData(),
                Result = FileOperationResult.Success
            });

        _groupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Returns((CarGroupsData data, string _) => new CarGroupsOperationInfo
            {
                Data = data,
                Result = FileOperationResult.Success,
                Message = "Ok"
            });
    }

    private CarGroupsViewModel CreateViewModel(CarGroupsData? data = null)
    {
        if (data is not null)
        {
            _groupsStoreMock
                .Setup(s => s.Load(It.IsAny<string>()))
                .Returns(new CarGroupsOperationInfo
                {
                    Data = data,
                    Result = FileOperationResult.Success
                });
        }

        return new CarGroupsViewModel(
            _groupsStoreMock.Object,
            _dialogServiceMock.Object,
            _sessionStateMock.Object);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_GroupsLoaded_SelectsLastSelectedGroupAndPopulatesNumberText()
    {
        // Arrange
        var data = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Лесовхоз", Numbers = ["111", "222"] },
                new CarGroup { Name = "Завод", Numbers = ["333", "333"] }
            ],
            LastSelectedGroup = "Завод"
        };

        // Act
        var viewModel = CreateViewModel(data);

        // Assert
        _groupsStoreMock.Verify(s => s.Load(FilesConfiguration.GetCarGroupsFilePath), Times.Once);
        Assert.Equal(2, viewModel.Groups.Count);
        Assert.NotNull(viewModel.SelectedGroup);
        Assert.Equal("Завод", viewModel.SelectedGroup.Name);
        Assert.Equal("333\r\n333", viewModel.SelectedGroup.NumberText);
    }

    [Fact]
    public void Constructor_LastSelectedGroupNotInGroups_SelectsFirstGroup()
    {
        // Arrange
        var data = new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = [] },
                new CarGroup { Name = "Вторая", Numbers = [] }
            ],
            LastSelectedGroup = "Удалённая"
        };

        // Act
        var viewModel = CreateViewModel(data);

        // Assert
        Assert.Equal("Первая", viewModel.SelectedGroup?.Name);
    }

    [Fact]
    public void Constructor_NoGroups_SelectedGroupIsNull()
    {
        // Act
        var viewModel = CreateViewModel();

        // Assert
        Assert.Empty(viewModel.Groups);
        Assert.Null(viewModel.SelectedGroup);
    }

    #endregion

    #region AddGroupCommand Tests

    [Fact]
    public void AddGroupCommand_NoGroups_AddsGroupAndSelectsIt()
    {
        // Arrange
        var viewModel = CreateViewModel();

        // Act
        viewModel.AddGroupCommand.Execute(null);

        // Assert
        var group = Assert.Single(viewModel.Groups);
        Assert.Same(group, viewModel.SelectedGroup);
        Assert.False(string.IsNullOrWhiteSpace(group.Name));
    }

    [Fact]
    public void AddGroupCommand_DefaultNameAlreadyExists_AddsGroupWithUniqueName()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Новая группа", Numbers = [] }]
        });

        // Act
        viewModel.AddGroupCommand.Execute(null);

        // Assert
        Assert.Equal(2, viewModel.Groups.Count);
        Assert.NotEqual(viewModel.Groups[0].Name, viewModel.Groups[1].Name);
    }

    #endregion

    #region DeleteGroupCommand Tests

    [Fact]
    public void DeleteGroupCommand_Confirmed_RemovesGroupAndSelectsAnother()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = [] },
                new CarGroup { Name = "Вторая", Numbers = [] }
            ],
            LastSelectedGroup = "Вторая"
        });
        _dialogServiceMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);

        // Act
        viewModel.DeleteGroupCommand.Execute(null);

        // Assert
        _dialogServiceMock.Verify(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        var remaining = Assert.Single(viewModel.Groups);
        Assert.Equal("Первая", remaining.Name);
        Assert.Same(remaining, viewModel.SelectedGroup);
    }

    [Fact]
    public void DeleteGroupCommand_NotConfirmed_KeepsGroups()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = [] },
                new CarGroup { Name = "Вторая", Numbers = [] }
            ],
            LastSelectedGroup = "Вторая"
        });
        _dialogServiceMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(false);

        // Act
        viewModel.DeleteGroupCommand.Execute(null);

        // Assert
        Assert.Equal(2, viewModel.Groups.Count);
        Assert.Equal("Вторая", viewModel.SelectedGroup?.Name);
    }

    [Fact]
    public void DeleteGroupCommand_ActiveGroup_ShowsMessageAndKeepsGroup()
    {
        // Arrange
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Завод", Numbers = ["111"] });
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Завод", Numbers = ["111"] }],
            LastSelectedGroup = "Завод"
        });

        // Act
        viewModel.DeleteGroupCommand.Execute(null);

        // Assert
        Assert.Single(viewModel.Groups);
        Assert.Equal("Завод", viewModel.SelectedGroup?.Name);
        _dialogServiceMock.Verify(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        _dialogServiceMock.Verify(
            d => d.ShowMessage(It.Is<string>(m => m.Contains("Нельзя удалить")), It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public void DeleteGroupCommand_OtherGroup_DeletesWithoutTouchingActiveSession()
    {
        // Arrange
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Завод", Numbers = ["111"] });
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Завод", Numbers = ["111"] },
                new CarGroup { Name = "Лесовхоз", Numbers = ["222"] }
            ],
            LastSelectedGroup = "Лесовхоз"
        });
        _dialogServiceMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);

        // Act
        viewModel.DeleteGroupCommand.Execute(null);

        // Assert
        var remaining = Assert.Single(viewModel.Groups);
        Assert.Equal("Завод", remaining.Name);
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public void DeleteGroupCommand_OtherGroupRenamedToActiveOriginalName_IsNotTreatedAsActive()
    {
        // Arrange
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Завод", Numbers = ["111"] });
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Завод", Numbers = ["111"] },
                new CarGroup { Name = "Другое", Numbers = ["222"] }
            ],
            LastSelectedGroup = "Другое"
        });
        viewModel.Groups[0].Name = "Новое";
        viewModel.Groups[1].Name = "Завод";
        viewModel.SelectedGroup = viewModel.Groups[1];
        _dialogServiceMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);

        // Act
        viewModel.DeleteGroupCommand.Execute(null);

        // Assert
        var remaining = Assert.Single(viewModel.Groups);
        Assert.Equal("Новое", remaining.Name);
        _dialogServiceMock.Verify(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _dialogServiceMock.Verify(d => d.ShowMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region SaveCommand Tests

    [Fact]
    public void SaveCommand_ValidGroups_SavesGroupsAndLastSelectedGroup()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Лесовхоз", Numbers = ["111"] },
                new CarGroup { Name = "Завод", Numbers = ["333"] }
            ],
            LastSelectedGroup = "Завод"
        });
        viewModel.SelectedGroup = viewModel.Groups[0];
        viewModel.SelectedGroup.NumberText = "111\r\n222";

        CarGroupsData? savedData = null;
        _groupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Callback((CarGroupsData data, string _) => savedData = data)
            .Returns(new CarGroupsOperationInfo { Result = FileOperationResult.Success });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _groupsStoreMock.Verify(s => s.Save(It.IsAny<CarGroupsData>(), FilesConfiguration.GetCarGroupsFilePath), Times.Once);
        Assert.NotNull(savedData);
        Assert.Equal(2, savedData.Groups.Count);
        Assert.Equal("Лесовхоз", savedData.Groups[0].Name);
        Assert.Equal(["111", "222"], savedData.Groups[0].Numbers);
        Assert.Equal("Завод", savedData.Groups[1].Name);
        Assert.Equal(["333"], savedData.Groups[1].Numbers);
        Assert.Equal("Лесовхоз", savedData.LastSelectedGroup);
        Assert.True(viewModel.IsSaved);
        _dialogServiceMock.Verify(d => d.ShowMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void SaveCommand_DuplicateNumbersInsideOneGroup_SavesSuccessfully()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Завод", Numbers = ["333"] }],
            LastSelectedGroup = "Завод"
        });
        viewModel.SelectedGroup!.NumberText = "333\r\n333";

        CarGroupsData? savedData = null;
        _groupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Callback((CarGroupsData data, string _) => savedData = data)
            .Returns(new CarGroupsOperationInfo { Result = FileOperationResult.Success });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        Assert.NotNull(savedData);
        Assert.Equal(["333", "333"], savedData.Groups[0].Numbers);
        Assert.True(viewModel.IsSaved);
        _dialogServiceMock.Verify(d => d.ShowMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void SaveCommand_RenamedGroup_SavesNewNameAndSelection()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Старое", Numbers = ["111"] }],
            LastSelectedGroup = "Старое"
        });
        viewModel.SelectedGroup!.Name = "  Новое  ";

        CarGroupsData? savedData = null;
        _groupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Callback((CarGroupsData data, string _) => savedData = data)
            .Returns(new CarGroupsOperationInfo { Result = FileOperationResult.Success });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        Assert.NotNull(savedData);
        Assert.Equal("Новое", savedData.Groups[0].Name);
        Assert.Equal("Новое", savedData.LastSelectedGroup);
        Assert.Equal("Новое", viewModel.SelectedGroup.Name);
    }

    [Fact]
    public void SaveCommand_EmptyGroupName_ShowsMessageAndDoesNotSave()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Завод", Numbers = [] }]
        });
        viewModel.SelectedGroup!.Name = "   ";

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _dialogServiceMock.Verify(
            d => d.ShowMessage(It.Is<string>(m => m.Contains("пуст")), It.IsAny<string>()),
            Times.Once);
        _groupsStoreMock.Verify(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()), Times.Never);
        Assert.False(viewModel.IsSaved);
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
    public void SaveCommand_GroupNameWithInvalidCharacter_ShowsMessageAndDoesNotSave(char invalidChar)
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Завод", Numbers = [] }]
        });
        viewModel.SelectedGroup!.Name = $"Завод{invalidChar}";

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _dialogServiceMock.Verify(
            d => d.ShowMessage(It.Is<string>(m => m.Contains("недопустим")), It.IsAny<string>()),
            Times.Once);
        _groupsStoreMock.Verify(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()), Times.Never);
        Assert.False(viewModel.IsSaved);
    }

    [Fact]
    public void SaveCommand_DuplicateGroupNames_ShowsMessageAndDoesNotSave()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Завод", Numbers = [] },
                new CarGroup { Name = "Завод", Numbers = [] }
            ]
        });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _dialogServiceMock.Verify(
            d => d.ShowMessage(It.Is<string>(m => m.Contains("существует")), It.IsAny<string>()),
            Times.Once);
        _groupsStoreMock.Verify(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()), Times.Never);
        Assert.False(viewModel.IsSaved);
    }

    [Fact]
    public void SaveCommand_SameNumberInTwoGroups_ShowsMessageAndDoesNotSave()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = ["111", "222"] },
                new CarGroup { Name = "Вторая", Numbers = ["222"] }
            ]
        });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _dialogServiceMock.Verify(
            d => d.ShowMessage(It.Is<string>(m => m.Contains("222")), It.IsAny<string>()),
            Times.Once);
        _groupsStoreMock.Verify(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()), Times.Never);
        Assert.False(viewModel.IsSaved);
    }

    [Fact]
    public void SaveCommand_NoSelectedGroupWithGroups_SelectsFirstAndSavesIt()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Первая", Numbers = ["111"] },
                new CarGroup { Name = "Вторая", Numbers = ["222"] }
            ],
            LastSelectedGroup = "Первая"
        });
        viewModel.SelectedGroup = null;

        CarGroupsData? savedData = null;
        _groupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Callback((CarGroupsData data, string _) => savedData = data)
            .Returns(new CarGroupsOperationInfo { Result = FileOperationResult.Success });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        Assert.Equal("Первая", viewModel.SelectedGroup?.Name);
        Assert.NotNull(savedData);
        Assert.Equal("Первая", savedData.LastSelectedGroup);
    }

    [Fact]
    public void SaveCommand_StoreReturnsError_ShowsMessageAndDoesNotSetSaved()
    {
        // Arrange
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Завод", Numbers = [] }]
        });
        _groupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Returns(new CarGroupsOperationInfo
            {
                Result = FileOperationResult.Error,
                Message = "Error: диск переполнен"
            });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _dialogServiceMock.Verify(
            d => d.ShowMessage(It.Is<string>(m => m.Contains("диск переполнен")), It.IsAny<string>()),
            Times.Once);
        Assert.False(viewModel.IsSaved);
    }

    [Fact]
    public void SaveCommand_ActiveGroupNumbersChanged_UpdatesSessionCarsPreservingData()
    {
        // Arrange
        var existingCar = new Car
        {
            Number = "111",
            IsWorked = true,
            FuelBegin = 10,
            FuelEnd = 30,
            WasScreen = true,
            Was24kmET = true,
            Parking = [10],
            AddInformation = ["Инфо"]
        };
        var removedCar = new Car { Number = "222" };
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Завод", Numbers = ["111", "222"] });
        _sessionStateMock
            .SetupGet(s => s.Cars)
            .Returns(new List<Car> { existingCar, removedCar });
        List<Car>? updatedCars = null;
        _sessionStateMock
            .Setup(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()))
            .Callback((List<Car> cars, bool _) => updatedCars = cars);

        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Завод", Numbers = ["111", "222"] }],
            LastSelectedGroup = "Завод"
        });
        viewModel.SelectedGroup!.NumberText = "111\r\n333\r\n333";

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        Assert.NotNull(updatedCars);
        Assert.Equal(["111", "333", "333"], updatedCars.Select(c => c.Number));
        Assert.Same(existingCar, updatedCars[0]);
        Assert.True(updatedCars[0].IsWorked);
        Assert.Equal(10, updatedCars[0].FuelBegin);
        Assert.Equal(30, updatedCars[0].FuelEnd);
        Assert.True(updatedCars[0].WasScreen);
        Assert.True(updatedCars[0].Was24kmET);
        Assert.Equal([10], updatedCars[0].Parking);
        Assert.Equal(["Инфо"], updatedCars[0].AddInformation);
        Assert.NotSame(updatedCars[1], updatedCars[2]);
        _sessionStateMock.Verify(
            s => s.SetActiveGroup(It.Is<CarGroup>(g => g.Name == "Завод" && g.Numbers.SequenceEqual(new[] { "111", "333", "333" }))),
            Times.Once);
    }

    [Fact]
    public void SaveCommand_ActiveGroupRenamed_UpdatesSessionGroupNameWithoutTouchingCars()
    {
        // Arrange
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Старое", Numbers = ["111"] });
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Старое", Numbers = ["111"] }],
            LastSelectedGroup = "Старое"
        });
        viewModel.SelectedGroup!.Name = "Новое";

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _sessionStateMock.Verify(
            s => s.SetActiveGroup(It.Is<CarGroup>(g => g.Name == "Новое" && g.Numbers.SequenceEqual(new[] { "111" }))),
            Times.Once);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public void SaveCommand_OtherGroupNumbersChanged_DoesNotTouchActiveSession()
    {
        // Arrange
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Завод", Numbers = ["111"] });
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Завод", Numbers = ["111"] },
                new CarGroup { Name = "Лесовхоз", Numbers = ["222"] }
            ],
            LastSelectedGroup = "Лесовхоз"
        });
        viewModel.SelectedGroup!.NumberText = "222\r\n333";

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public void SaveCommand_OtherGroupDeletedAndActiveUnchanged_DoesNotTouchActiveSession()
    {
        // Arrange
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Завод", Numbers = ["111"] });
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups =
            [
                new CarGroup { Name = "Завод", Numbers = ["111"] },
                new CarGroup { Name = "Лесовхоз", Numbers = ["222"] }
            ],
            LastSelectedGroup = "Завод"
        });
        viewModel.SelectedGroup = viewModel.Groups[1];
        _dialogServiceMock
            .Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);
        viewModel.DeleteGroupCommand.Execute(null);

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        Assert.Single(viewModel.Groups);
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public void SaveCommand_StoreReturnsError_DoesNotTouchActiveSession()
    {
        // Arrange
        _sessionStateMock
            .SetupGet(s => s.ActiveGroup)
            .Returns(new CarGroup { Name = "Завод", Numbers = ["111"] });
        var viewModel = CreateViewModel(new CarGroupsData
        {
            Groups = [new CarGroup { Name = "Завод", Numbers = ["111"] }],
            LastSelectedGroup = "Завод"
        });
        viewModel.SelectedGroup!.Name = "Новое";
        viewModel.SelectedGroup.NumberText = "111\r\n222";
        _groupsStoreMock
            .Setup(s => s.Save(It.IsAny<CarGroupsData>(), It.IsAny<string>()))
            .Returns(new CarGroupsOperationInfo
            {
                Result = FileOperationResult.Error,
                Message = "Error: диск переполнен"
            });

        // Act
        viewModel.SaveCommand.Execute(null);

        // Assert
        _sessionStateMock.Verify(s => s.SetActiveGroup(It.IsAny<CarGroup?>()), Times.Never);
        _sessionStateMock.Verify(s => s.SetCars(It.IsAny<List<Car>>(), It.IsAny<bool>()), Times.Never);
    }

    #endregion
}
