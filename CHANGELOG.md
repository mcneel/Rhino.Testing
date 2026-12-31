# Change Log

## [8.0.31-beta] - Unreleased
- Update Rhino.Inside to 8.0.26365.1310-beta, which adds .NET 10

## [8.0.30-beta] - Unreleased
- Add `WindowedRhino` to test with Rhino's main window, which stays hidden
- Paths in the config file can use environment variables, like `%ProgramFiles%`

## [8.0.29-beta] - Unreleased
- Add .NET 10, the default in Rhino 8.36 and later
- Find the installed Rhino when `RhinoSystemDirectory` is not set in the config file
- Fix a random failure at startup, when garbage collection closed the document created for the tests (RH-101755)
- Fix loading Grasshopper on .NET Framework 4.8

## [8.0.28-beta] - 2025-05-12
- Resolver bug fixes

## [8.0.27-beta] - 2025-05-10
- Resolver bug fixes

## [8.0.26-beta] - 2025-05-09
- Strong-named package

## [8.0.25-beta] - 2025-05-08
- Using Rhino.Inside v8
- Removed net9 builds

## [8.0.24-beta] - 2025-05-08
- Strong-named package
- Added net9 builds

## [8.0.0-beta] - 2024-02-12
- Initial release
