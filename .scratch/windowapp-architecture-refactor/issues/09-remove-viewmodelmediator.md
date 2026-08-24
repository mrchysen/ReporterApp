# 09 — Contract: удалить `ViewModelMediator`

**What to build:** Финальный шаг expand-migrate-contract: `ViewModelMediator`, `IViewModelMediator` и старый `PageNavigatorService` удаляются из кодовой базы, так как больше не имеют потребителей. Рефакторинг архитектуры WindowApp из спеки полностью завершён.

**Blocked by:** 08.

**Status:** ready-for-agent

- [ ] `ViewModelMediator`, `IViewModelMediator`, старый `PageNavigatorService` удалены
- [ ] В решении нет ни одной ссылки на удалённые классы (проверка сборкой: `dotnet build ReporterApp.slnx` без ошибок)
- [ ] Полный прогон `dotnet test ReporterApp.UnitTests/ReporterApp.UnitTests.csproj` проходит
- [ ] Ручная проверка: приложение запускается, все экраны (`StartPage`, `ReportPage`, `FileManagementPage`, `CarNumberPage`) открываются и работают, сохранение/открытие отчёта работает
- [ ] Все 9 тикетов спеки `windowapp-architecture-refactor` закрыты — рефакторинг завершён
