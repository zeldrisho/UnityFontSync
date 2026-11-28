# Repository Guidelines

## Project Structure

`UnityFontSync.slnx` contains a BepInEx plugin for Unity Mono and a Unity-independent xUnit test project. In `src/`, `FontRules.cs` and `PluginSettings.cs` handle matching and configuration, `TmpRuntime.cs` probes TextMesh Pro (TMP) capabilities, and `UnityFontSyncPlugin.cs` applies font changes and handles rollback. `tests/` covers configuration and the TMP adapter; `scripts/` contains the release packager and its Python tests. See `docs/` for development, configuration, and release guides. Users supply fonts; never commit proprietary fonts, game assemblies, or local game configuration.

## Build, Test, and Development

Run from the repository root with a stable .NET 10 SDK and Python 3. The packaging checks use only the Python standard library.

```bash
dotnet restore UnityFontSync.slnx --locked-mode
dotnet format whitespace UnityFontSync.slnx --no-restore --verify-no-changes
dotnet build UnityFontSync.slnx -c Release --no-restore --warnaserror
dotnet test tests/UnityFontSync.Tests.csproj -c Release --no-build --no-restore
python3 -m unittest discover -s scripts -p 'test_*.py'
```

These commands verify locked dependencies and formatting, build the Release DLL, and run unit and packaging tests. For in-game checks, manually copy only `src/bin/Release/netstandard2.1/UnityFontSync.dll` into the game's BepInEx plugin directory.

## Coding Style

Follow `.editorconfig`: UTF-8, LF, four spaces for C# and project files, and two for YAML/JSON. Match existing C# naming: PascalCase for types and methods, camelCase for locals and parameters. Omit `--verify-no-changes` to apply whitespace fixes.

## Testing Guidelines

Name xUnit methods after the expected behavior (e.g., `DefaultsNeverMutateFonts`); use `test_*.py` files and `test_` methods for Python `unittest`. Add regression tests for changed behavior. Automated checks do not validate native rendering; follow `docs/development.md` for in-game checks before claiming runtime compatibility.

## Commits and Pull Requests

Use short, imperative commit subjects with prefixes used in history: `feat:`, `fix:`, `docs:`, or `chore:`. Keep user-facing changes under `Unreleased` in `CHANGELOG.md` until release.

Review the entire diff against the base branch. Open new PRs as drafts with a `<type>: <subject>` or `<type>(<scope>): <subject>` title; use `!` only for a breaking external contract.

Write the body as a short cover note for reviewers: lead with changed behavior and its effect, then explain migration, risk, or review focus when useful. Skip boilerplate sections and routine check logs. Link only verified issues. Mention the Unity/TMP environment or include before/after screenshots when rendering evidence helps review.
