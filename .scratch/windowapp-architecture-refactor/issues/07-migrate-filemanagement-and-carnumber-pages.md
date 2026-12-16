# 07 — Миграция `FileManagementPage` и `CarNumberPage`

**What to build:** `FileManagementPageViewModel` и `CarNumberViewModel` (и их команды, включая `SaveCommand` в `CarNumberPage/Commands/`) переведены на `IReportSessionState`/`INavigationService`/`ICarsFileReader`/`ICarsFileWriter` вместо `ViewModelMediator`. Дата отчёта и список номеров машин читаются и пишутся через новые сервисы.

**Blocked by:** 05, 06 (порядок миграции экранов зафиксирован — сначала `ReportPage`, затем эти два), 03.

**Status:** done

- [x] `FileManagementPageViewModel` — transient, зависит от `IReportSessionState`/`INavigationService`, не от `ViewModelMediator`
- [x] `CarNumberViewModel` — transient, зависит от `IReportSessionState`/`INavigationService`/`ICarsFileReader`/`ICarsFileWriter`, не от `ViewModelMediator`
- [x] Изменение даты отчёта на `FileManagementPage` корректно отражается в `ReportPage` (через `IReportSessionState`, как замена прежней прямой подписке)
- [x] Редактирование номеров машин на `CarNumberPage` и сохранение (`SaveCommand`) работает end-to-end на новых сервисах
- [x] Существующие тесты (`SaveCommandTests` и т.п.) обновлены под новые зависимости и проходят

**Notes:** `FileManagementPageViewModel` и `CarNumberViewModel` зарегистрированы transient в `App.xaml.cs`; обе страницы получают ViewModel через DI. `FileManagementPageViewModel` читает начальную дату из `IReportSessionState`, при изменении `ReportDate` вызывает `SetDate`, а внешние изменения даты получает через `ReportDateChangedMessage` (`WeakReferenceMessenger`). `CarNumberViewModel` получает `ICarsFileReader`/`ICarsFileWriter` через конструктор и работает с машинами через `IReportSessionState.Cars`/`SetCars`. `OpenReportSettingsPageCommand` и `OpenCarNumberPageCommand` переведены на `INavigationService`/`IReportSessionState` (использование `ViewModelMediator`/`PageNavigatorService` убрано из `MainWindowViewModel` для этих команд). `ViewModelMediator` пока остаётся для команд из тикета 08. Тесты: обновлён `SaveCommandTests`, добавлен `FileManagementPageViewModelTests`.
