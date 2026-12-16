# 02 — Схлопнуть виды отчёта в один

**What to build:** В домене остаётся один вид Отчёта (статус машин + заправки, см. `CONTEXT.md`). `DefaultReportBuilder` и `GasReportBuilder` перестают быть отдельными публичными классами — их логика инлайнится как приватные методы внутри единственной оставшейся реализации `IReportBuilder`. Публичная сигнатура интерфейса упрощается до чистой функции `string Build(List<Car> cars, DateTime date)` — без `addTitle` (заголовок теперь всегда добавляется) и без мутируемого состояния между вызовами. `StartPage` вместо трёх кнопок выбора типа отчёта показывает одну кнопку запуска отчёта. Неиспользуемый `ReportChooseCommand<T>` удаляется.

**Blocked by:** None — can start immediately.

**Status:** done

- [x] `IReportBuilder` содержит единственный метод `string Build(List<Car> cars, DateTime date)`, реализация не хранит мутируемое состояние между вызовами
- [x] Логика бывших `DefaultReportBuilder`/`GasReportBuilder` перенесена как приватные методы в единственную оставшуюся реализацию `IReportBuilder`; сами классы `DefaultReportBuilder`/`GasReportBuilder` удалены
- [x] `ReportChooseCommand<T>` (`Pages/NewDesign/StartPage/Commands/ReportChooseCommand.cs`) удалён
- [x] `StartPage.xaml`/`StartPageViewModel` — одна кнопка запуска отчёта вместо трёх (`DefaultReportCommand`/`GasReportCommand`/`GasAndDefaultReportCommand` заменены одной командой)
- [x] `ReportPageViewModel.CreateReportText()` вызывает `Build(cars, date)` вместо `AddBodyReportText(...).GetReport()`
- [x] Тесты `DefaultReportBuilderTests`/`GasReportBuilderTests` удалены; сценарии, которые они покрывали, перенесены как кейсы в тест единственного `IReportBuilder.Build(...)` (там, где ещё не покрыты)
- [x] Итоговый текст отчёта для одинаковых входных данных не изменился по содержанию (статус + заправки), только путь получения этого текста

**Notes:** Единственная реализация переименована в `ReportBuilder` (`Reports/ReportBuilder.cs`), тесты — в `ReportBuilderTests`. Заголовок сохранён прежним (`Топливный + стандартный отчёт за <дата> (<день>).`), так как по тикету содержание итогового текста меняться не должно. Команда запуска на `StartPage` — `StartReportCommand`.
