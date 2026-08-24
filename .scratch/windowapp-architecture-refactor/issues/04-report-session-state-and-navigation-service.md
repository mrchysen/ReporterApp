# 04 — `IReportSessionState` + `INavigationService` (expand)

**What to build:** Два новых сервиса появляются рядом со старым `ViewModelMediator`, который продолжает управлять всем экраном приложения как раньше (expand-шаг, ничего не переключено). `IReportSessionState` хранит текущий список машин, дату отчёта, единственный `IReportBuilder`, флаг `NeedToReadCar`, и уведомляет об изменениях через `WeakReferenceMessenger` (`CommunityToolkit.Mvvm.Messaging`) — см. ADR `docs/adr/0002-transient-viewmodels-and-report-session-state.md`. `INavigationService` резолвит запрошенный тип `Page` (и его `ViewModel`) через DI-контейнер и устанавливает его в `Frame.Content`, вместо приёма уже сконструированного `Page` с ручным `new`.

**Blocked by:** 01 (DI-контейнер), 02 (нужен уже схлопнутый единственный `IReportBuilder`, чтобы не проектировать состояние под несуществующий больше выбор типа отчёта).

**Status:** ready-for-agent

- [ ] `IReportSessionState` реализован: `SetCars`/`SetDate`/`SetReportBuilder`/`SetOpenReportStatus` меняют состояние и рассылают уведомление через `WeakReferenceMessenger`
- [ ] Юнит-тесты на `IReportSessionState`: изменение состояния → подписчик получает ожидаемое сообщение (новый тестовый сид для WindowApp)
- [ ] `INavigationService` реализован: резолвит `Page` через DI по запрошенному типу, устанавливает во `Frame.Content`
- [ ] Оба сервиса зарегистрированы в DI-контейнере
- [ ] Ни один существующий экран/команда ещё не переключены на новые сервисы — `ViewModelMediator` и `PageNavigatorService` продолжают работать как раньше, приложение ведёт себя идентично состоянию до тикета
