using Moq;
using ReporterApp.Core.Reports;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.UnitTests.WindowApp.Pages.StartPage;

public class StartPageViewModelTests
{
    private readonly Mock<IReportSessionState> _sessionStateMock = new();
    private readonly Mock<INavigationService> _navigationServiceMock = new();
    private readonly StartPageViewModel _viewModel;

    public StartPageViewModelTests()
    {
        _viewModel = new StartPageViewModel(_sessionStateMock.Object, _navigationServiceMock.Object);
    }

    #region StartReportCommand Tests

    [Fact]
    public void Execute_ValidState_SetsReportBuilderAndNavigatesToReportPage()
    {
        // Arrange
        IReportBuilder? reportBuilder = null;
        _sessionStateMock
            .Setup(s => s.SetReportBuilder(It.IsAny<IReportBuilder>()))
            .Callback((IReportBuilder builder) => reportBuilder = builder);

        // Act
        _viewModel.StartReportCommand.Execute(null);

        // Assert
        Assert.IsType<ReportBuilder>(reportBuilder);
        _navigationServiceMock.Verify(n => n.NavigateTo<ReportPage>(), Times.Once);
    }

    [Fact]
    public void Execute_NeedToReadCarTrue_NavigationSeesTrueThenStatusBecomesFalse()
    {
        // Arrange
        var needToReadCar = true;
        var needToReadCarDuringNavigation = false;

        _sessionStateMock
            .SetupGet(s => s.NeedToReadCar)
            .Returns(() => needToReadCar);
        _sessionStateMock
            .Setup(s => s.SetOpenReportStatus(false))
            .Callback(() => needToReadCar = false);
        _navigationServiceMock
            .Setup(n => n.NavigateTo<ReportPage>())
            .Callback(() => needToReadCarDuringNavigation = needToReadCar);

        // Act
        _viewModel.StartReportCommand.Execute(null);

        // Assert
        Assert.True(needToReadCarDuringNavigation);
        Assert.False(needToReadCar);
        _sessionStateMock.Verify(s => s.SetOpenReportStatus(false), Times.Once);
    }

    #endregion
}
