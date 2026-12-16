# 09 — Contract: удалить `ViewModelMediator`

**What to build:** Финальный шаг expand-migrate-contract: `ViewModelMediator`, `IViewModelMediator` и старый `PageNavigatorService` удаляются из кодовой базы, так как больше не имеют потребителей. Рефакторинг архитектуры WindowApp из спеки полностью завершён.

**Blocked by:** 08.

**Status:** done

- [x] `ViewModelMediator`, `IViewModelMediator`, старый `PageNavigatorService` удалены
- [x] В решении нет ни одной ссылки на удалённые классы (проверка сборкой: `dotnet build ReporterApp.slnx` без ошибок)
- [x] Полный прогон `dotnet test ReporterApp.UnitTests/ReporterApp.UnitTests.csproj` проходит
- [x] Ручная проверка: приложение запускается, все экраны (`StartPage`, `ReportPage`, `FileManagementPage`, `CarNumberPage`) открываются и работают, сохранение/открытие отчёта работает
- [x] Все 9 тикетов спеки `windowapp-architecture-refactor` закрыты — рефакторинг завершён

**Notes:** `ViewModelMediator.cs` и `PageNavigatorService.cs` удалены; соответствующие singleton-регистрации убраны из `App.xaml.cs`, `MainWindow` больше не инициализирует legacy-навигатор. Ручная проверка UI выполнена пользователем — приложение и все экраны работают.
