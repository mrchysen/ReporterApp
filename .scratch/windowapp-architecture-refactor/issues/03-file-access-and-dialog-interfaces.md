# 03 — `ICarsFileReader`/`ICarsFileWriter` + `IDialogService`

**What to build:** Новые интерфейсы, зарегистрированные в DI-контейнере: `ICarsFileReader`/`ICarsFileWriter` — обёртки над существующими `CarsFileReader`/`CarsFileWriter` (ReporterApp.DAL); `IDialogService` — обёртка над `MessageBox.Show` с методами вида `Confirm(message, title) : bool` и `ShowMessage(message, title) : void`. Ничего в приложении пока их не использует — это добавление без изменения поведения, готовящее следующие тикеты (миграция команд).

**Blocked by:** 01 — нужен DI-контейнер, чтобы зарегистрировать новые интерфейсы.

**Status:** ready-for-agent

- [ ] `ICarsFileReader`/`ICarsFileWriter` определены, `CarsFileReader`/`CarsFileWriter` их реализуют, зарегистрированы в DI
- [ ] `IDialogService` определён с методами подтверждения/информационного сообщения, реализация оборачивает `MessageBox.Show`, зарегистрирован в DI
- [ ] Кастомные модальные редакторы (`FuelDialog`, `ParkingDialog`, `AddInfoDialog`, `PictureDialog`) НЕ оборачиваются — остаются прямыми WPF-вызовами (сознательно вне объёма, см. спеку)
- [ ] `CarsFileReaderTests`/`CarsFileWriterTests` продолжают проходить без изменения логики теста
- [ ] Существующее поведение приложения не изменилось — интерфейсы существуют, но ещё нигде не подключены к командам
