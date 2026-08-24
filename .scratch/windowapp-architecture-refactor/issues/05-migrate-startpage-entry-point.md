# 05 — Миграция `StartPage` и точки входа

**What to build:** `MainWindow` и `StartPage` (включая `StartPageViewModel`, `MainWindowViewModel`) резолвят свои `ViewModel` через DI-контейнер как transient (пересоздаются при каждой навигации — см. ADR `docs/adr/0002-transient-viewmodels-and-report-session-state.md`), используют `INavigationService` вместо `PageNavigatorService`/ручного `new Page(mediator)`, и `IReportSessionState` вместо тех методов `ViewModelMediator`, которые им нужны (`SetReportBuilder`, `SetOpenReportStatus`, чтение `NeedToReadCar`). Запуск приложения и переход на `StartPage` полностью работают на новой архитектуре; остальные экраны (`ReportPage`, `FileManagementPage`, `CarNumberPage`) пока продолжают использовать старый `ViewModelMediator`, когда до них доходит навигация.

**Blocked by:** 04.

**Status:** ready-for-agent

- [ ] `MainWindow` резолвит `MainWindowViewModel` и стартовую `Page` через DI/`INavigationService`, а не через ручной `new ViewModelMediator(...)`/`new PageNavigatorService(...)`
- [ ] `StartPageViewModel` зависит от `IReportSessionState`/`INavigationService`, а не от `ViewModelMediator`/`PageNavigatorService`
- [ ] Запуск приложения → отображение `StartPage` → нажатие кнопки запуска отчёта работает end-to-end на новых сервисах
- [ ] `ReportPage`/`FileManagementPage`/`CarNumberPage` (ещё не мигрированные) продолжают открываться и работать как раньше — приложение остаётся полностью рабочим
- [ ] Существующие тесты (`NavigationCommandTests` и т.п.) обновлены под новые зависимости и проходят
