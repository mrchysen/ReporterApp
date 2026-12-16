using CommunityToolkit.Mvvm.Messaging;
using ReporterApp.WindowApp.Pages.NewDesign.FileManagementPage;
using ReporterApp.WindowApp.Utils;

namespace ReporterApp.UnitTests.WindowApp.Pages.FileManagementPageTests;

public class FileManagementPageViewModelTests
{
    private readonly WeakReferenceMessenger _messenger;
    private readonly ReportSessionState _state;

    public FileManagementPageViewModelTests()
    {
        _messenger = new WeakReferenceMessenger();
        _state = new ReportSessionState(_messenger);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_StateHasDate_InitializesReportDate()
    {
        // Arrange
        var date = new DateTime(2026, 12, 15);
        _state.SetDate(date);

        // Act
        var viewModel = new FileManagementPageViewModel(_state, _messenger);

        // Assert
        Assert.Equal(date, viewModel.ReportDate);
    }

    #endregion

    #region ReportDate Tests

    [Fact]
    public void ReportDate_Set_UpdatesSessionState()
    {
        // Arrange
        var viewModel = new FileManagementPageViewModel(_state, _messenger);
        var newDate = new DateTime(2026, 12, 17);

        // Act
        viewModel.ReportDate = newDate;

        // Assert
        Assert.Equal(newDate, _state.ReportDate);
    }

    [Fact]
    public void SetDate_StateChanges_UpdatesReportDateAndRaisesPropertyChanged()
    {
        // Arrange
        var viewModel = new FileManagementPageViewModel(_state, _messenger);
        var propertyChanged = false;
        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(FileManagementPageViewModel.ReportDate))
            {
                propertyChanged = true;
            }
        };
        var newDate = new DateTime(2026, 12, 18);

        // Act
        _state.SetDate(newDate);

        // Assert
        Assert.Equal(newDate, viewModel.ReportDate);
        Assert.True(propertyChanged);
    }

    #endregion
}
