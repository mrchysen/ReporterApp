# 03 — `ICarsFileReader`/`ICarsFileWriter` + `IDialogService`

**What to build:** Новые интерфейсы, зарегистрированные в DI-контейнере: `ICarsFileReader`/`ICarsFileWriter` — обёртки над существующими `CarsFileReader`/`CarsFileWriter` (ReporterApp.DAL); `IDialogService` — обёртка над `MessageBox.Show` с методами вида `Confirm(message, title) : bool` и `ShowMessage(message, title) : void`. Ничего в приложении пока их не использует — это добавление без изменения поведения, готовящее следующие тикеты (миграция команд).

**Blocked by:** 01 — нужен DI-контейнер, чтобы зарегистрировать новые интерфейсы.

**Status:** done

- [x] `ICarsFileReader`/`ICarsFileWriter` определены, `CarsFileReader`/`CarsFileWriter` их реализуют, зарегистрированы в DI
- [x] `IDialogService` определён с методами подтверждения/информационного сообщения, реализация оборачивает `MessageBox.Show`, зарегистрирован в DI
- [x] Кастомные модальные редакторы (`FuelDialog`, `ParkingDialog`, `AddInfoDialog`, `PictureDialog`) НЕ оборачиваются — остаются прямыми WPF-вызовами (сознательно вне объёма, см. спеку)
- [x] `CarsFileReaderTests`/`CarsFileWriterTests` продолжают проходить без изменения логики теста
- [x] Существующее поведение приложения не изменилось — интерфейсы существуют, но ещё нигде не подключены к командам

**Notes:** `ICarsFileReader` добавлен рядом с `CarsFileReader` (namespace `DAL.FileAccess`), существующий `ICarsFileWriter` — в `ReporterApp.DAL.FileAccess`; оба зарегистрированы singleton в `App.xaml.cs`. `IDialogService`/`DialogService` — в `ReporterApp.WindowApp/Utils/DialogService.cs`: `Confirm` показывает YesNo с `MessageBoxImage.Warning` и возвращает `true` при `Yes`, `ShowMessage` показывает OK с тем же значением иконки, что использовал `SaveReportCommand`. Тесты читателя/писателя типизированы через интерфейсы, логика тестов не менялась.
