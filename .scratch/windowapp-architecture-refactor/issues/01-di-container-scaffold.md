# 01 — DI-контейнер: скелет

**What to build:** Composition root приложения (`App.xaml.cs`) собирает зависимости через `Microsoft.Extensions.DependencyInjection` (`ServiceCollection` → `BuildServiceProvider()`), а не вручную через `new`. Поведение приложения не меняется — это чистое префакторинг-добавление, готовящее почву для остальных тикетов. См. ADR `docs/adr/0001-manual-service-collection-not-generic-host.md` — используем ручной `ServiceCollection`, не `Microsoft.Extensions.Hosting`.

**Blocked by:** None — can start immediately.

**Status:** done

- [x] `App.xaml.cs` создаёт `IServiceProvider` через `ServiceCollection`, без `Microsoft.Extensions.Hosting`
- [x] Существующие классы (`ViewModelMediator`, `PageNavigatorService`, `MainWindow`, `MainWindowViewModel` и т.д.) зарегистрированы в контейнере и резолвятся через него в composition root, вместо ручного `new` в `App.xaml.cs`/`MainWindow.xaml.cs`
- [x] Поведение приложения не изменилось: сборка, запуск, навигация по всем экранам работают как до тикета
- [x] `dotnet build ReporterApp.slnx` и `dotnet test ReporterApp.UnitTests/ReporterApp.UnitTests.csproj` проходят

**Notes:** `PageNavigatorService` больше не принимает `Frame` в конструкторе (он ещё не существует на момент регистрации в контейнере) — теперь это singleton с методом `Initialize(Frame)`, который `MainWindow` вызывает после `InitializeComponent()`. `MainWindowViewModel` продолжает создаваться внутри `ViewModelMediator` (не резолвится отдельно из контейнера) — его время жизни привязано к медиатору до тикета 04/05.
