# 08 — Миграция оставшихся команд `MainWindow`

**What to build:** Все ещё не мигрированные команды в `Windows/Main/Commands/` (`OpenReportCommand`, `SaveReportCommand`, `ResetCarsCommand`, `CopyToClipboardCommand`, `OpenDataFolderCommand`, `OpenConfigurationFolderCommand`) переведены на `IReportSessionState`/`INavigationService`/`ICarsFileReader`/`ICarsFileWriter`/`IDialogService`. `SaveReportCommand` и `OpenReportCommand` перестают напрямую создавать `new CarsFileWriter()`/`new CarsFileReader()` и вызывать `MessageBox.Show` — подтверждения и сообщения идут через `IDialogService`.

**Blocked by:** 06, 07 (все экраны и их состояние уже должны быть на новой архитектуре, так как эти команды читают/пишут через `IReportSessionState`).

**Status:** ready-for-agent

- [ ] `SaveReportCommand` использует `ICarsFileWriter` и `IDialogService` вместо `new CarsFileWriter()` и `MessageBox.Show`
- [ ] `OpenReportCommand` использует `ICarsFileReader` и `IReportSessionState` вместо `new CarsFileReader()` и `ViewModelMediator`
- [ ] `ResetCarsCommand`, `CopyToClipboardCommand`, `OpenDataFolderCommand`, `OpenConfigurationFolderCommand` переведены на новые сервисы там, где они зависели от `ViewModelMediator`
- [ ] End-to-end: сохранение отчёта в файл (с диалогом подтверждения перезаписи), открытие ранее сохранённого файла отчёта, сброс машин, копирование в буфер — всё работает как раньше, но через новые сервисы
- [ ] `ViewModelMediator` после этого тикета больше нигде не используется ни одной командой/ViewModel (проверяется перед тикетом 09)
