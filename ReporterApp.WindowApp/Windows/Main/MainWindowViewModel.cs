using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using DAL.FileAccess;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;
using ReporterApp.WindowApp.Windows.Main.Commands;
using System.Windows.Input;

namespace ReporterApp.WindowApp.Windows.Main;

public partial class MainWindowViewModel : ObservableObject
{
    private SaveReportCommand _saveReportCommand;
    private OpenReportSettingsPageCommand _openReportSettingsPageCommand;
    private OpenReportPageCommand _openReportPageCommand;
    private OpenReportCommand _openReportCommand;
    private CopyToClipboardCommand _copyToClipboardCommand;
    private ResetCarsCommand _resetCarsCommand;
    private OpenStartPageCommand _openStartPageCommand;
    private OpenCarGroupsPageCommand _openCarGroupsPageCommand;
    private OpenDataFolderCommand _openDataFolderCommand;
    private OpenConfigurationFolderCommand _openConfigurationFolderCommand;

    public MainWindowViewModel(
        INavigationService navigationService,
        IReportSessionState sessionState,
        IMessenger messenger,
        ICarsFileReader carsFileReader,
        ICarsFileWriter carsFileWriter,
        ICarGroupsStore carGroupsStore,
        IDialogService dialogService,
        IClipboardService clipboardService,
        IFileDialogService fileDialogService)
    {
        _saveReportCommand = new(
            sessionState,
            carsFileWriter,
            dialogService,
            clipboardService,
            FilesConfiguration.GetDataFolderPath);
        _openReportSettingsPageCommand = new(navigationService, sessionState);
        _openReportPageCommand = new(navigationService, sessionState);
        _openReportCommand = new(
            navigationService,
            sessionState,
            carsFileReader,
            fileDialogService,
            dialogService);
        _copyToClipboardCommand = new(sessionState);
        _resetCarsCommand = new(carGroupsStore, sessionState);
        _openStartPageCommand = new(navigationService, sessionState);
        _openCarGroupsPageCommand = new(navigationService);
        _openDataFolderCommand = new();
        _openConfigurationFolderCommand = new();

        messenger.Register<MainWindowViewModel, ReportBuilderChangedMessage>(
            this,
            static (recipient, _) => recipient.RaiseCanExecuteChanged());
        messenger.Register<MainWindowViewModel, ActiveGroupChangedMessage>(
            this,
            static (recipient, _) => recipient.RaiseCanExecuteChanged());
    }

    public ICommand SaveReportCommand => _saveReportCommand;
    public ICommand OpenReportSettingsPageCommand => _openReportSettingsPageCommand;
    public ICommand OpenReportPageCommand => _openReportPageCommand;
    public ICommand OpenReportCommand => _openReportCommand;
    public ICommand CopyToClipboardCommand => _copyToClipboardCommand;
    public ICommand ResetCarsCommand => _resetCarsCommand;
    public ICommand OpenStartPageCommand => _openStartPageCommand;
    public ICommand OpenCarGroupsPageCommand => _openCarGroupsPageCommand;
    public ICommand OpenDataFolderCommand => _openDataFolderCommand;
    public ICommand OpenConfigurationFolderCommand => _openConfigurationFolderCommand;

    public void RaiseCanExecuteChanged()
    {
        _openReportSettingsPageCommand.RaiseCanExecuteChanged();
        _openReportPageCommand.RaiseCanExecuteChanged();
        _copyToClipboardCommand.RaiseCanExecuteChanged();
        _openStartPageCommand.RaiseCanExecuteChanged();
        _saveReportCommand.RaiseCanExecuteChanged();
        _resetCarsCommand.RaiseCanExecuteChanged();
    }
}
