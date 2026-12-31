# Change Log

## [9.0.12-beta] - Unreleased
- Use the launcher from Rhino.Inside. Test projects do not need any changes

## [9.0.11-beta] - 2026-12-30
- `RunGrasshopper` and `TestGrasshopper` report every message by default. Pass `reportLevel` to report only that level and above
- Fix the Grasshopper `reportLevel` filter, which worked backwards and left out errors when asked for warnings
- `MacLauncher` and `RhinoLauncher.EnsureStarted` are no longer public
- Show a clear error when `RhinoLauncher.Run` is called a second time
- Add descriptions to every public and protected member

## [9.0.10-beta] - 2026-12-29
- macOS: add a launcher that runs Rhino with its UI on the main thread and the tests beside it (set `UseRhinoTestingLauncher` to `false` to turn it off)
- Windows: add `WindowedRhino` to test with Rhino's main window, which stays hidden
- Paths in the config file can use environment variables, like `%ProgramFiles%`
- Use the same frameworks as Rhino.Inside: add .NET 10, drop .NET 8
- Add `InvokeOnUI` attribute to run a test on Rhino's main thread
- macOS: set up Eto for the current platform instead of always WPF
- Fix relative `RhinoSystemDirectory` paths, which are relative to the config file again
- Fix loading Grasshopper on .NET Framework 4.8

## [9.0.9-beta] - 2026-12-22
- macOS: fix loading Grasshopper, Grasshopper 2, and legacy IronPython plugins (they are pre-loaded during core startup, so `PlugIn.LoadPlugIn` returns Success with no plugin id; gate on the result instead of the id)
- Fix a random failure at startup, when garbage collection closed the document created for the tests (RH-101755)

## [9.0.8-beta] - 2026-04-13
- Allow Rhino.Inside to find Rhino when RhinoSystemDir is not set in the config file

## [9.0.7-beta] - 2026-04-10
- Fix broken GH Tests
- Find GH on Linux
- add net9.0 to csproj 

## [9.0.6-beta] - 2026-04-07
- Bump Rhino.Inside to 9.0.26084.13070-beta to better support Linux.

## [9.0.5-beta] - 2025-12-16
- Bump Rhino.Inside to 9.0.10-beta for experimental Mac support.
- Bump RhinoCommon and Grasshopper version to 9.0.25350.305-wip

## [9.0.4-beta] - 2025-05-13
- Added support for loading Grasshopper 2

## [9.0.3-beta] - 2025-05-12
- Resolver bug fixes

## [9.0.2-beta] - 2025-05-12
- Resolver bug fixes

## [9.0.1-beta] - 2025-05-09
- Strong-named package

## [9.0.0-beta] - 2025-05-08
- Initial release
