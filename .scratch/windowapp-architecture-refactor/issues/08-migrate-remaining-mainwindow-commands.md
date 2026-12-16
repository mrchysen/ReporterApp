# 08 — Миграция оставшихся команд `MainWindow`

**What to build:** Все ещё не мигрированные команды в `Windows/Main/Commands/` (`OpenReportCommand`, `SaveReportCommand`, `ResetCarsCommand`, `CopyToClipboardCommand`, `OpenDataFolderCommand`, `OpenConfigurationFolderCommand`) переведены на `IReportSessionState`/`INavigationService`/`ICarsFileReader`/`ICarsFileWriter`/`IDialogService`. `SaveReportCommand` и `OpenReportCommand` перестают напрямую создавать `new CarsFileWriter()`/`new CarsFileReader()` и вызывать `MessageBox.Show` — подтверждения и сообщения идут через `IDialogService`.

**Blocked by:** 06, 07 (все экраны и их состояние уже должны быть на новой архитектуре, так как эти команды читают/пишут через `IReportSessionState`).

**Status:** done

- [x] `SaveReportCommand` использует `ICarsFileWriter` и `IDialogService` вместо `new CarsFileWriter()` и `MessageBox.Show`
- [x] `OpenReportCommand` использует `ICarsFileReader` и `IReportSessionState` вместо `new CarsFileReader()` и `ViewModelMediator`
- [x] `ResetCarsCommand`, `CopyToClipboardCommand`, `OpenDataFolderCommand`, `OpenConfigurationFolderCommand` переведены на новые сервисы там, где они зависели от `ViewModelMediator`
- [x] End-to-end: сохранение отчёта в файл (с диалогом подтверждения перезаписи), открытие ранее сохранённого файла отчёта, сброс машин, копирование в буфер — всё работает как раньше, но через новые сервисы
- [x] `ViewModelMediator` после этого тикета больше нигде не используется ни одной командой/ViewModel (проверяется перед тикетом 09)

**Notes:** `SaveReportCommand` получает `IReportSessionState`/`ICarsFileWriter`/`IDialogService`, читает дату, машины и билдер из состояния, а текст отчёта для буфера обмена вычисляет через `IReportBuilder.Build`. `OpenReportCommand` получает `ICarsFileReader`; `ResetCarsCommand` — `ICarsFileReader` и `IReportSessionState`; `CopyToClipboardCommand` — `IReportSessionState` и строит текст отчёта через `IReportBuilder`. `OpenDataFolderCommand`/`OpenConfigurationFolderCommand` не зависели от `ViewModelMediator` и остались без изменений. `MainWindowViewModel` больше не зависит от `ViewModelMediator` и `PageNavigatorService` и собирает команды на новых сервисах. Тесты: добавлены `SaveReportCommandTests` и `ResetCarsCommandTests`.
