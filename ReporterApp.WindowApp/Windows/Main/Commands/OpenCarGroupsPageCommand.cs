using ReporterApp.WindowApp.Pages.NewDesign.CarGroupsPage;
using ReporterApp.WindowApp.Utils;
using ReporterApp.WindowApp.Windows.Main.Comands;

namespace ReporterApp.WindowApp.Windows.Main.Commands;

public class OpenCarGroupsPageCommand : BaseMainWindowCommand
{
    private readonly INavigationService _navigationService;

    public OpenCarGroupsPageCommand(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    public override void Execute(object? parameter)
        => _navigationService.NavigateTo<CarGroupsPage>();
}
