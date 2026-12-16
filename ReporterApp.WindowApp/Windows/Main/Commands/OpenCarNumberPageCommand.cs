using ReporterApp.WindowApp.Pages.NewDesign.CarNumberPage;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;

namespace ReporterApp.WindowApp.Windows.Main.Commands;

public class OpenCarNumberPageCommand : BaseMainWindowCommand
{
    private readonly INavigationService _navigationService;

    public OpenCarNumberPageCommand(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    public override void Execute(object? parameter)
        => _navigationService.NavigateTo<CarNumberPage>();
}
