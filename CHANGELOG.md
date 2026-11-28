# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/2.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.0.0] - 2026-11-29

### Changed

- Renamed the project and plugin to UnityFontSync, with the new GUID `zeldrisho.UnityFontSync`. Remove the old DLL when upgrading; the plugin warns if it still finds it, skips font changes if the old plugin is loaded, and copies the old config if the new one does not exist.
- Made required glyph coverage configurable while keeping printable ASCII and precomposed Vietnamese as the default.

## [1.0.0] - 2026-10-15

### Added

- Vietnamese glyph fallback for supported Unity Mono games using TextMeshPro.
- Optional font synchronization to keep accented and unaccented letters visually consistent.
- Multiple font profiles, ordered matching rules, and exclusions for fonts such as icons and symbols.
- Ordered fallback font files within a profile, with required glyph coverage checked across the complete chain.
- Configurable font files, atlas settings, and support for late-loaded game fonts.
- Warnings for missing font files, unsupported TMP APIs, and characters the selected font cannot provide.

[Unreleased]: https://github.com/zeldrisho/UnityFontSync/compare/v2.0.0...HEAD
[2.0.0]: https://github.com/zeldrisho/UnityFontSync/compare/v1.0.0...v2.0.0
[1.0.0]: https://github.com/zeldrisho/UnityFontSync/releases/tag/v1.0.0
