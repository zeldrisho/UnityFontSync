# Repository Guidelines

## Project Structure

`UnityFontSync.slnx` contains the Unity Mono BepInEx plugin in `src/` and Unity-independent xUnit tests in `tests/`. `scripts/` contains the release packager and its Python tests; `docs/` contains the configuration, troubleshooting, development, and release guides.

## Build, Test, and Development

Run from the repository root with a stable .NET 10 SDK and Python 3. The packaging checks use only the Python standard library.

```bash
dotnet restore UnityFontSync.slnx --locked-mode
dotnet format whitespace UnityFontSync.slnx --no-restore --verify-no-changes
dotnet build UnityFontSync.slnx -c Release --no-restore --warnaserror
dotnet test tests/UnityFontSync.Tests.csproj -c Release --no-build --no-restore
python3 -m unittest discover -s scripts -p 'test_*.py'
```

These commands verify locked dependencies and formatting, build the Release DLL, and run unit and packaging tests. Update NuGet lock files when dependencies change and review Unity baseline upgrades for compatibility. For approved in-game checks, manually copy only `src/bin/Release/netstandard2.1/UnityFontSync.dll` into the game's BepInEx plugin directory.

## Runtime and Configuration

Edit plugin identity and version in `src/UnityFontSync.csproj`, not the generated `MyPluginInfo` constants. Probe runtime capabilities rather than checking game names or versions. Keep destructive Synchronize opt-in and leave unmatched fonts unchanged. Do not commit local game paths or mappings, game assemblies, or proprietary fonts.

## Coding Style

Follow `.editorconfig`: UTF-8, LF, four spaces for C# and project files, and two for YAML/JSON. Match existing C# naming: PascalCase for types and methods, camelCase for locals and parameters. Omit `--verify-no-changes` to apply whitespace fixes.

## Testing Guidelines

Name xUnit methods after the expected behavior (e.g., `DefaultsNeverMutateFonts`); use `test_*.py` files and `test_` methods for Python `unittest`. Add regression tests for changed behavior. Automated checks do not validate native rendering; follow `docs/development.md` for in-game checks before claiming runtime compatibility.

## Commits and Pull Requests

Do not deploy, publish, or commit unless asked. Use short, imperative commit subjects with prefixes used in history: `feat:`, `fix:`, `docs:`, or `chore:`. Keep user-facing changes under `Unreleased` in `CHANGELOG.md` until preparing a release.

Review the entire diff against the base branch. Open new PRs as drafts with a `<type>: <subject>` or `<type>(<scope>): <subject>` title; use `!` only for a breaking external contract.

Write the body as a short cover note for reviewers: lead with changed behavior and its effect, then explain migration, risk, or review focus when useful. Skip boilerplate sections and routine check logs. Link only verified issues. Mention the Unity/TMP environment or include before/after screenshots when rendering evidence helps review.
