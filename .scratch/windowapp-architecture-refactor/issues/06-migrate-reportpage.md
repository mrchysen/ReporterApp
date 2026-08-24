# 06 — Миграция `ReportPage` и её команд

**What to build:** `ReportPage`/`ReportPageViewModel` и все команды в `Pages/NewDesign/ReportPage/Commands/` (`NextCarCommand`, `PrevCarCommand`, `WorkStatusChangeCommand`, `ChangeFuelCommand`, `PhotoAddedCommand`, `Change24ETStatusCommand`, `ChangeParkingCommand`, `ChangeAddedInfoCommand`) переведены на `IReportSessionState`/`INavigationService` вместо `ViewModelMediator`. `ReportPageViewModel` подписывается на изменения даты через `IReportSessionState` (`WeakReferenceMessenger`), а не напрямую на `PropertyChanged` у `FileManagementPageViewModel`. Формирование и редактирование Отчёта полностью работает на новой архитектуре.

**Blocked by:** 05 (нужна рабочая навигация/DI-вход через `StartPage`), 03 (команды могут понадобиться `ICarsFileReader`/`ICarsFileWriter` для операций с текущим списком машин).

**Status:** ready-for-agent

- [ ] `ReportPageViewModel` — transient, резолвится через DI, зависит от `IReportSessionState`, не от `ViewModelMediator`
- [ ] `ReportPageViewModel` больше не подписывается напрямую на `FileManagementPageViewModel.PropertyChanged` — вместо этого реагирует на уведомление от `IReportSessionState` через `WeakReferenceMessenger`
- [ ] Все команды в `ReportPage/Commands/` переведены на новые зависимости (там, где им нужен доступ к состоянию сессии/файлам)
- [ ] End-to-end: запуск отчёта → просмотр и редактирование каждой машины (статус, заправка, стоянка, доп. информация, фото, 20км ЕТ) → текст отчёта обновляется корректно
- [ ] `FileManagementPage`/`CarNumberPage` (ещё не мигрированные) продолжают работать как раньше
- [ ] Существующие тесты команд `ReportPage` (если есть) обновлены под новые зависимости и проходят
