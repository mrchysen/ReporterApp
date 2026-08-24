# 02 — Схлопнуть виды отчёта в один

**What to build:** В домене остаётся один вид Отчёта (статус машин + заправки, см. `CONTEXT.md`). `DefaultReportBuilder` и `GasReportBuilder` перестают быть отдельными публичными классами — их логика инлайнится как приватные методы внутри единственной оставшейся реализации `IReportBuilder`. Публичная сигнатура интерфейса упрощается до чистой функции `string Build(List<Car> cars, DateTime date)` — без `addTitle` (заголовок теперь всегда добавляется) и без мутируемого состояния между вызовами. `StartPage` вместо трёх кнопок выбора типа отчёта показывает одну кнопку запуска отчёта. Неиспользуемый `ReportChooseCommand<T>` удаляется.

**Blocked by:** None — can start immediately.

**Status:** ready-for-agent

- [ ] `IReportBuilder` содержит единственный метод `string Build(List<Car> cars, DateTime date)`, реализация не хранит мутируемое состояние между вызовами
- [ ] Логика бывших `DefaultReportBuilder`/`GasReportBuilder` перенесена как приватные методы в единственную оставшуюся реализацию `IReportBuilder`; сами классы `DefaultReportBuilder`/`GasReportBuilder` удалены
- [ ] `ReportChooseCommand<T>` (`Pages/NewDesign/StartPage/Commands/ReportChooseCommand.cs`) удалён
- [ ] `StartPage.xaml`/`StartPageViewModel` — одна кнопка запуска отчёта вместо трёх (`DefaultReportCommand`/`GasReportCommand`/`GasAndDefaultReportCommand` заменены одной командой)
- [ ] `ReportPageViewModel.CreateReportText()` вызывает `Build(cars, date)` вместо `AddBodyReportText(...).GetReport()`
- [ ] Тесты `DefaultReportBuilderTests`/`GasReportBuilderTests` удалены; сценарии, которые они покрывали, перенесены как кейсы в тест единственного `IReportBuilder.Build(...)` (там, где ещё не покрыты)
- [ ] Итоговый текст отчёта для одинаковых входных данных не изменился по содержанию (статус + заправки), только путь получения этого текста
