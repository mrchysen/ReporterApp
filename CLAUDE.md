# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

ReporterApp is a WPF (net10.0-windows) desktop app the author uses at work to track cars: fuel readings, parking, work status, and photos, and to generate text reports from that data. It's a 0.1 alpha, the author's first serious WPF project (previously WinForms-only). `ReporterApp.MonthlyFuelReport` is a separate console tool that aggregates a month of car JSON files into an Excel fuel report.

## Commands

```bash
# Build the whole solution
dotnet build ReporterApp.slnx

# Run the WPF app
dotnet run --project ReporterApp.WindowApp/ReporterApp.WindowApp.csproj

# Run the monthly fuel report CLI (reads %APPDATA%/ReporterApp/data/<year>/<month>/*.json, writes MonthlyFuelReport.xlsx)
dotnet run --project ReporterApp.MonthlyFuelReport/ReporterApp.MonthlyFuelReport.csproj

# Run all tests
dotnet test ReporterApp.UnitTests/ReporterApp.UnitTests.csproj

# Run a single test class / method
dotnet test --filter "FullyQualifiedName~CarsFileReaderTests"
dotnet test --filter "FullyQualifiedName~CarsFileReaderTests.ReadJson_FileDoesNotExist_ReturnsInfoResult"

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

Windows only (WPF). Tests target `net10.0-windows`.

## Solution structure

- **ReporterApp.Core** — domain model and business logic, no I/O. `Cars/Car.cs` (the `ObservableObject`-based car model), `Cars/CarUtils.cs` (e.g. `IsCarWasFueled` predicate), `Reports/` (`IReportBuilder` implementations: `DefaultReportBuilder`, `GasReportBuilder`, `GasAndDefaultReportBuilder` — build the plain-text report from a `List<Car>` + date).
- **ReporterApp.DAL** — file-based persistence: `FileAccess/CarsFileReader`/`CarsFileWriter` read/write car JSON and plain number lists, returning `CarsOperationInfo`/`FileOperationResult` rather than throwing. `FilesConfiguration` resolves the `%APPDATA%/ReporterApp/data` path layout (per year/month folders).
- **ReporterApp.MonthlyFuelReport** — standalone console exe (top-level `Program.cs`). Reads a month's car JSON files via DAL, groups fueled cars by number (`CarWithDate`, `CarMonthFuelInfo`), and renders an Excel workbook via `MonthlyFuelReportGenerator` (ClosedXML). Not wired into the WPF app; run independently.
- **ReporterApp.WindowApp** — the WPF app (entry point `App.xaml.cs`). MVVM via CommunityToolkit.Mvvm plus a legacy `Core.Utils.ObservableObject` base. `Pages/NewDesign/` holds the current page set (`StartPage`, `CarNumberPage`, `FileManagementPage`, `ReportPage`); `Windows/Main/` is the shell window; other `Windows/*.xaml` are modal dialogs (fuel, parking, add-info, picture). Each page/window has a `*ViewModel` plus a `Commands/` folder of `ICommand` classes (one class per action, several inheriting a page-local `Base*Command`). `Utils/PageNavigatorService` and `Utils/ViewModelMediator` handle cross-page/window navigation and state sharing. `window.config.json` persists window position/size/state across runs, loaded via `Configuration/MainWindowConfigurationService`. On startup the app auto-opens a configured web page (default `https://hosting.wln-hst.com/`).

## Testing conventions

Full detail in `ReporterApp.UnitTests/TESTING_GUIDE.md` (Russian); key points:

- One test class per class under test, mirroring the source folder layout (`Core/`, `DAL/`, `WindowApp/`) — no nested per-method test classes.
- Test names: `Method_Condition_ExpectedResult`.
- AAA structure (Arrange/Act/Assert); group test methods for the same method under `#region`.
- File-based tests use a temp directory created in the constructor and removed via `IDisposable.Dispose`.
- WindowApp tests are limited to logic that doesn't need an STA/UI thread (commands, simple view models) — don't instantiate WPF controls in tests.
- Mocking (Moq) only works on interfaces/virtual members; don't try to mock non-virtual ViewModel properties.
- Coverage priority: Core ~100%, DAL 80%+, WindowApp selective.

## Agent skills

### Issue tracker

Issues and specs live as local markdown files under `.scratch/`. See `docs/agents/issue-tracker.md`.

### Triage labels

Default five roles (`needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`). See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: `GLOSSARY.md` + `docs/adr/` at the repo root. See `docs/agents/domain.md`.
