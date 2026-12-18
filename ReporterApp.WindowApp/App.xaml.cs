using CommunityToolkit.Mvvm.Messaging;
using DAL.FileAccess;
using Microsoft.Extensions.DependencyInjection;
using Reporter.Logic.Configuration;
using ReporterApp.DAL;
using ReporterApp.DAL.FileAccess;
using ReporterApp.WindowApp.Configuration;
using ReporterApp.WindowApp.Pages.NewDesign.CarGroupsPage;
using ReporterApp.WindowApp.Pages.NewDesign.FileManagementPage;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage;
using ReporterApp.WindowApp.Pages.NewDesign.StartPage;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace ReporterApp.WindowApp;

public partial class App : Application
{
    private IServiceProvider _serviceProvider = null!;
    private MainWindowConfigurationService _mainWindowConfigurationService = null!;
    private MainWindow _mainWindow = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ConfigureApplicationFileSystem();

        _serviceProvider = BuildServiceProvider();

        _mainWindowConfigurationService = _serviceProvider.GetRequiredService<MainWindowConfigurationService>();
        _mainWindow = _serviceProvider.GetRequiredService<MainWindow>();

        var windowConfig = _mainWindowConfigurationService.ConfigureWindow(_mainWindow);

        LaunchWeb(windowConfig);

        MainWindow = _mainWindow;

        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _mainWindowConfigurationService.SaveWindowConfiguration(_mainWindow);
    }

    private static IServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddSingleton<MainWindowConfigurationService>();
        services.AddSingleton<MainWindow>();
        services.AddSingleton<ICarsFileReader, CarsFileReader>();
        services.AddSingleton<ICarsFileWriter, CarsFileWriter>();
        services.AddSingleton<ICarGroupsStore, CarGroupsStore>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IClipboardService, ClipboardService>();
        services.AddSingleton<IFileDialogService, FileDialogService>();
        services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
        services.AddSingleton<IReportSessionState, ReportSessionState>();
        services.AddSingleton<INavigationService, NavigationService>();

        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<StartPageViewModel>();
        services.AddTransient<StartPage>();
        services.AddTransient<ReportPageViewModel>();
        services.AddTransient<ReportPage>();
        services.AddTransient<FileManagementPageViewModel>();
        services.AddTransient<FileManagementPage>();
        services.AddTransient<CarGroupsViewModel>();
        services.AddTransient<CarGroupsPage>();

        return services.BuildServiceProvider();
    }

    private void LaunchWeb(WindowConfiguration windowConfig)
    {
        Process.Start(new ProcessStartInfo { FileName = windowConfig.UrlOfWebToLaunch, UseShellExecute = true });
    }

    private void ConfigureApplicationFileSystem()
    {
        Directory.CreateDirectory(FilesConfiguration.GetDataFolderPath);

        Debug.WriteLine($"Created directory:{FilesConfiguration.GetDataFolderPath}");

        if (!File.Exists(FilesConfiguration.GetCarsNumbersFilePath))
        {
            File.Create(FilesConfiguration.GetCarsNumbersFilePath);

            Debug.WriteLine($"Created file:{FilesConfiguration.GetCarsNumbersFilePath}");
        }
    }
}
