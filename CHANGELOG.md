# Changelog

All notable changes to this repository are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [1.0.0] - 2025-07-15

First public release of the six lab projects as one Visual Studio solution.

### Added

- `VbNetWinFormsLabs.sln` with all six projects, retargeted to .NET Framework 4.8.
- Automated UI tests in `tests/ui` (68 checks across all six forms) and a runner, `Run-UiTests.ps1`.
- `docs/TEST-CASES.md` and form screenshots in `docs/screenshots`.

### Fixed

- `GpaCalculator`: marks from 45 to 49.9 got D instead of D+. Clear now resets the GPA, the standing and the stored totals.
- `LoanCalculator`: empty input divided by zero. A loan term that is not a whole number of years is now rejected (0.4 showed an infinite payment; 2.5 and 3.5 became 2 and 4 years).
- `StationeryStore`: Buy Item crashed with no item selected or a non-numeric quantity. Fractional quantities such as 2.7 are now rejected instead of rounded.
- `StudentSalesArrays`: repeated Display or Calculate clicks duplicated rows; closing the sales form left the app running.
- `WeatherFileIO` and `SalesReport`: file paths were hard-coded to one PC. Activity 2's Clear button did nothing; saving twice wrote rows twice; `SalesReport` left its file open and mislabelled the average.
- Solution: three x86-only projects failed to build under the solution's Any CPU platform.

### Changed

- The GPA form's logo and the loan form's footer label now use generic content, and the loan project's assembly information no longer names an organisation.
- Duplicated grading and loan code merged into `GradeFor` and `CalculateAndShow`.
