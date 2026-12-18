using CommunityToolkit.Mvvm.Messaging;
using Moq;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.UnitTests.WindowApp.Utils;

public class ReportSessionStateTests :
    IRecipient<CarsChangedMessage>,
    IRecipient<ReportDateChangedMessage>,
    IRecipient<ReportBuilderChangedMessage>,
    IRecipient<NeedToReadCarChangedMessage>,
    IRecipient<ActiveGroupChangedMessage>
{
    private readonly WeakReferenceMessenger _messenger;
    private readonly ReportSessionState _state;

    private readonly List<CarsChangedMessage> _carsMessages = [];
    private readonly List<ReportDateChangedMessage> _dateMessages = [];
    private readonly List<ReportBuilderChangedMessage> _builderMessages = [];
    private readonly List<NeedToReadCarChangedMessage> _needToReadCarMessages = [];
    private readonly List<ActiveGroupChangedMessage> _activeGroupMessages = [];

    public ReportSessionStateTests()
    {
        _messenger = new WeakReferenceMessenger();
        _state = new ReportSessionState(_messenger);
        _messenger.RegisterAll(this);
    }

    void IRecipient<CarsChangedMessage>.Receive(CarsChangedMessage message) => _carsMessages.Add(message);
    void IRecipient<ReportDateChangedMessage>.Receive(ReportDateChangedMessage message) => _dateMessages.Add(message);
    void IRecipient<ReportBuilderChangedMessage>.Receive(ReportBuilderChangedMessage message) => _builderMessages.Add(message);
    void IRecipient<NeedToReadCarChangedMessage>.Receive(NeedToReadCarChangedMessage message) => _needToReadCarMessages.Add(message);
    void IRecipient<ActiveGroupChangedMessage>.Receive(ActiveGroupChangedMessage message) => _activeGroupMessages.Add(message);

    #region SetCars Tests

    [Fact]
    public void SetCars_ValidCars_UpdatesStateAndNotifiesSubscriber()
    {
        // Arrange
        var cars = new List<Car> { new() { Number = "111" }, new() { Number = "222" } };

        // Act
        _state.SetCars(cars);

        // Assert
        Assert.Same(cars, _state.Cars);
        var message = Assert.Single(_carsMessages);
        Assert.Same(cars, message.Cars);
        Assert.False(message.WithReset);
    }

    [Fact]
    public void SetCars_WithResetTrue_NotificationCarriesResetFlag()
    {
        // Arrange
        var cars = new List<Car> { new() { Number = "111" } };

        // Act
        _state.SetCars(cars, withReset: true);

        // Assert
        var message = Assert.Single(_carsMessages);
        Assert.Same(cars, message.Cars);
        Assert.True(message.WithReset);
    }

    #endregion

    #region SetActiveGroup Tests

    [Fact]
    public void SetActiveGroup_ValidGroup_UpdatesStateAndNotifiesSubscriber()
    {
        // Arrange
        var group = new CarGroup { Name = "Завод", Numbers = ["111", "222"] };

        // Act
        _state.SetActiveGroup(group);

        // Assert
        Assert.Same(group, _state.ActiveGroup);
        var message = Assert.Single(_activeGroupMessages);
        Assert.Same(group, message.Group);
    }

    [Fact]
    public void SetActiveGroup_Null_UpdatesStateAndNotifiesSubscriber()
    {
        // Arrange
        _state.SetActiveGroup(new CarGroup { Name = "Завод" });
        _activeGroupMessages.Clear();

        // Act
        _state.SetActiveGroup(null);

        // Assert
        Assert.Null(_state.ActiveGroup);
        var message = Assert.Single(_activeGroupMessages);
        Assert.Null(message.Group);
    }

    #endregion

    #region SetDate Tests

    [Fact]
    public void SetDate_ValidDate_UpdatesStateAndNotifiesSubscriber()
    {
        // Arrange
        var date = new DateTime(2026, 12, 16);

        // Act
        _state.SetDate(date);

        // Assert
        Assert.Equal(date, _state.ReportDate);
        var message = Assert.Single(_dateMessages);
        Assert.Equal(date, message.Date);
    }

    #endregion

    #region SetReportBuilder Tests

    [Fact]
    public void SetReportBuilder_ValidBuilder_UpdatesStateAndNotifiesSubscriber()
    {
        // Arrange
        var builder = new Mock<IReportBuilder>().Object;

        // Act
        _state.SetReportBuilder(builder);

        // Assert
        Assert.Same(builder, _state.ReportBuilder);
        var message = Assert.Single(_builderMessages);
        Assert.Same(builder, message.Builder);
    }

    #endregion

    #region SetOpenReportStatus Tests

    [Fact]
    public void SetOpenReportStatus_Default_UpdatesStateAndNotifiesSubscriber()
    {
        // Arrange
        _state.SetOpenReportStatus(needToReadCar: false);
        _needToReadCarMessages.Clear();

        // Act
        _state.SetOpenReportStatus();

        // Assert
        Assert.True(_state.NeedToReadCar);
        var message = Assert.Single(_needToReadCarMessages);
        Assert.True(message.NeedToReadCar);
    }

    [Fact]
    public void SetOpenReportStatus_False_UpdatesStateAndNotifiesSubscriber()
    {
        // Act
        _state.SetOpenReportStatus(needToReadCar: false);

        // Assert
        Assert.False(_state.NeedToReadCar);
        var message = Assert.Single(_needToReadCarMessages);
        Assert.False(message.NeedToReadCar);
    }

    #endregion
}
