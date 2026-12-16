using Moq;
using ReporterApp.Core.Reports;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;

namespace ReporterApp.UnitTests.WindowApp.Commands;

public class SaveReportCommandTests
{
    private readonly Mock<IReportSessionState> _sessionStateMock = new();
    private readonly Mock<ICarsFileWriter> _carsFileWriterMock = new();
    private readonly Mock<IDialogService> _dialogServiceMock = new();
    private readonly SaveReportCommand _command;

    public SaveReportCommandTests()
    {
        _command = new SaveReportCommand(
            _sessionStateMock.Object,
            _carsFileWriterMock.Object,
            _dialogServiceMock.Object);
    }

    #region CanExecute Tests

    [Fact]
    public void CanExecute_ReportBuilderIsNull_ReturnsFalse()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns((IReportBuilder?)null);

        // Act
        var result = _command.CanExecute(null);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanExecute_ReportBuilderIsSet_ReturnsTrue()
    {
        // Arrange
        _sessionStateMock.SetupGet(s => s.ReportBuilder).Returns(new Mock<IReportBuilder>().Object);

        // Act
        var result = _command.CanExecute(null);

        // Assert
        Assert.True(result);
    }

    #endregion
}
