# 05 — Миграция `StartPage` и точки входа

**What to build:** `MainWindow` и `StartPage` (включая `StartPageViewModel`, `MainWindowViewModel`) резолвят свои `ViewModel` через DI-контейнер как transient (пересоздаются при каждой навигации — см. ADR `docs/adr/0002-transient-viewmodels-and-report-session-state.md`), используют `INavigationService` вместо `PageNavigatorService`/ручного `new Page(mediator)`, и `IReportSessionState` вместо тех методов `ViewModelMediator`, которые им нужны (`SetReportBuilder`, `SetOpenReportStatus`, чтение `NeedToReadCar`). Запуск приложения и переход на `StartPage` полностью работают на новой архитектуре; остальные экраны (`ReportPage`, `FileManagementPage`, `CarNumberPage`) пока продолжают использовать старый `ViewModelMediator`, когда до них доходит навигация.

**Blocked by:** 04.

**Status:** done

- [x] `MainWindow` резолвит `MainWindowViewModel` и стартовую `Page` через DI/`INavigationService`, а не через ручной `new ViewModelMediator(...)`/`new PageNavigatorService(...)`
- [x] `StartPageViewModel` зависит от `IReportSessionState`/`INavigationService`, а не от `ViewModelMediator`/`PageNavigatorService`
- [x] Запуск приложения → отображение `StartPage` → нажатие кнопки запуска отчёта работает end-to-end на новых сервисах
- [x] `ReportPage`/`FileManagementPage`/`CarNumberPage` (ещё не мигрированные) продолжают открываться и работать как раньше — приложение остаётся полностью рабочим
- [x] Существующие тесты (`NavigationCommandTests` и т.п.) обновлены под новые зависимости и проходят

**Notes:** `MainWindowViewModel`, `StartPageViewModel` и `StartPage` зарегистрированы transient; `MainWindow` остаётся singleton, но получает `MainWindowViewModel` через DI. `StartPage` теперь принимает `StartPageViewModel` в конструкторе. `StartPageViewModel.StartReport` вызывает `IReportSessionState.SetReportBuilder(new ReportBuilder())`, затем `INavigationService.NavigateTo<ReportPage>()` и после навигации `SetOpenReportStatus(false)` — `ReportPage` зарегистрирован transient-фабрикой, которая передаёт текущий `NeedToReadCar` в старый конструктор `ReportPage(mediator, needToReadCars)`, чтобы сохранить прежнее поведение первого запуска/открытия файла. `OpenStartPageCommand` и `OpenReportCommand` переведены на `INavigationService`/`IReportSessionState` (навигация на `StartPage` больше не создаёт страницу вручную). Для сосуществования со старыми экранами `ViewModelMediator` оставлен singleton-мостом: его `Set*`-методы делегируют в `IReportSessionState`, а сам он слушает `ReportBuilderChangedMessage`/`CarsChangedMessage`/`ReportDateChangedMessage` и обновляет старые `ReportPageViewModel`/`FileManagementPageViewModel`; `MainWindow` по-прежнему инициализирует `PageNavigatorService` для ещё не мигрированных команд. `MainWindowViewModel` переподписывается на `ReportBuilderChangedMessage` через `WeakReferenceMessenger` для обновления `CanExecute`. Тесты: `ReporterApp.UnitTests/WindowApp/Pages/StartPage/StartPageViewModelTests.cs`.
