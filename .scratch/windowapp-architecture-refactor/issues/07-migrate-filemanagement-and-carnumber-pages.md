# 07 — Миграция `FileManagementPage` и `CarNumberPage`

**What to build:** `FileManagementPageViewModel` и `CarNumberViewModel` (и их команды, включая `SaveCommand` в `CarNumberPage/Commands/`) переведены на `IReportSessionState`/`INavigationService`/`ICarsFileReader`/`ICarsFileWriter` вместо `ViewModelMediator`. Дата отчёта и список номеров машин читаются и пишутся через новые сервисы.

**Blocked by:** 05, 06 (порядок миграции экранов зафиксирован — сначала `ReportPage`, затем эти два), 03.

**Status:** ready-for-agent

- [ ] `FileManagementPageViewModel` — transient, зависит от `IReportSessionState`/`INavigationService`, не от `ViewModelMediator`
- [ ] `CarNumberViewModel` — transient, зависит от `IReportSessionState`/`INavigationService`/`ICarsFileReader`/`ICarsFileWriter`, не от `ViewModelMediator`
- [ ] Изменение даты отчёта на `FileManagementPage` корректно отражается в `ReportPage` (через `IReportSessionState`, как замена прежней прямой подписке)
- [ ] Редактирование номеров машин на `CarNumberPage` и сохранение (`SaveCommand`) работает end-to-end на новых сервисах
- [ ] Существующие тесты (`SaveCommandTests` и т.п.) обновлены под новые зависимости и проходят
