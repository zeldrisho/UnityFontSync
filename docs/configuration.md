# Configuration

File: `BepInEx/config/zeldrisho.UnityFontSync.cfg`. Edit while the game is closed and restart after changes. Hot reload is not supported.

## Global settings

| Section | Key | Default | Behavior |
|---|---|---|---|
| General | Enabled | true | Enable plugin |
| General | Diagnostics | false | Log each live TMP font asset name once |
| General | ScanInterval | 2 | Discovery interval in seconds, 0–300; zero disables periodic scans, not startup/scene scans |
| General | RetryInterval | 30 | Delay before retrying a failed font mutation, 1–600 seconds |
| Fonts | Profiles | default | Comma-separated profile IDs |
| Fonts | CharacterPreset | AsciiAndVietnamese | Base required character set for every profile: `AsciiAndVietnamese`, `Ascii`, or `None` |
| Fonts | CustomCharacters | empty | Literal characters added to the selected preset for every profile |
| Rules | Order | empty | Comma-separated rule IDs in first-match order |
| Rules | Exclude | empty | Case-insensitive asset-name fragments excluded before all rules |

Enable `Diagnostics` during setup or troubleshooting to discover asset names, then set it to `false` and restart after verifying the relevant screens. This stops discovered-font-name logging. With at least one ready profile, scanning and font changes continue; otherwise, game-font enumeration is skipped while diagnostics are off. Normal status messages, warnings, and errors remain enabled. There is no separate plugin debug setting; leave BepInEx logging available for troubleshooting.

IDs contain letters, digits, underscores, or hyphens. Lists trim whitespace and remove exact duplicates. IDs/profile references are case-sensitive; asset matching is case-insensitive. Unlisted sections are inactive.

`AsciiAndVietnamese` preserves the original coverage: printable ASCII and uppercase/lowercase precomposed Vietnamese. `Ascii` requires only printable ASCII; `None` starts with an empty set so `CustomCharacters` can define all required characters. For example, use `CharacterPreset = None` and `CustomCharacters = 日本語` to preflight only those three characters. Add curly quotes, ellipsis, combining marks, and any other required characters explicitly. Game text is not normalized or rewritten. Invalid surrogate sequences are rejected.

## Profiles: `[Font.<ID>]`

| Key | Default | Allowed values |
|---|---|---|
| File | empty | Font filename, relative path, or absolute path; empty disables profile |
| FallbackFiles | empty | Ordered comma-separated font files covering glyphs missing from File; same path resolution as File |
| SamplingSize | 36 | 8–128 |
| Padding | 4 | 1–32 |
| AtlasSize | 2048 | 256, 512, 1024, 2048, 4096 |
| MultiAtlas | true | Allow additional dynamic atlas pages |

Relative paths search `<plugin DLL directory>/Fonts/` first, then the OS Fonts directory. Absolute paths are used directly. Paths must be valid on the machine running the game; a Linux `/mnt/c/...` path is not a Windows runtime path.

Profiles must successfully add the entire preset plus custom characters across `File` and `FallbackFiles` combined. Each fallback file is preloaded with only the characters still missing from earlier files. Later files are not loaded once coverage is complete. If the required set is empty, only the primary dynamic font is created, with no glyph preflight. All generated files use the profile's atlas settings; the primary asset links to the generated fallback assets in order. No links back to game fonts are added.

For a profile needing secondary-file coverage:

```ini
[Fonts]
Profiles = menu

[Font.menu]
File = PrimaryFont.ttf
FallbackFiles = CoverageFont.ttf
```

Put both licensed files in the plugin's `Fonts/` directory, or use valid absolute paths. This keeps the primary style wherever available and uses the second font for missing characters. A character supplied by another font may look different. Leave `FallbackFiles` empty when the primary file covers the whole preset. This does not guarantee combining-mark shaping; matching rules are still required to apply the profile.

If coverage remains incomplete, a needed file is missing, or TMP cannot report which characters failed, the entire profile is disabled and mapped game fonts are left alone. Missing Unicode values are logged where TMP supplies them. Files are loaded once when TMP becomes available; restart to retry after fixing a file.

## Rules: `[Rule.<ID>]`

| Key | Default | Behavior |
|---|---|---|
| Profile | default | An ID in `Fonts.Profiles` |
| Match | Exact | `Exact`, `Contains`, or `All` |
| Pattern | empty | Required for Exact/Contains; ignored for All |
| Mode | Fallback | `Fallback` or `Synchronize` |

- First match wins. An unavailable target profile does not fall through to another rule.
- `All` explicitly matches every non-excluded game font. `*` is not a wildcard in Exact/Contains.
- Fallback appends the profile after existing fallbacks; original glyphs remain unchanged.
- Synchronize inserts the profile first, freezes the original atlas, clears its whole character table, and rebuilds lookup data. Existing fallbacks remain afterward.
- Synchronize can break symbols and non-Latin text absent from the replacement and preserved fallbacks. There is no automatic icon detection or serif/sans classification.
- Keep Synchronize for narrow rules intended to replace incorrect existing glyphs or unify accented/unaccented styling. Fallback cannot replace glyphs already present in the original font.

## With XUnity.AutoTranslator

If [XUnity.AutoTranslator](https://github.com/bbepis/XUnity.AutoTranslator)'s `FallbackFontTextMeshPro` already renders your translation with acceptable styling, you don't need UnityFontSync. Use UnityFontSync when you need targeted replacement, consistent styling across glyphs, or different replacement fonts for different text groups.

If you switch TMP font handling to UnityFontSync, clear the competing settings in XUnity.AutoTranslator's config:

```ini
[Behaviour]
OverrideFontTextMeshPro=
FallbackFontTextMeshPro=
```

Keep translation enabled. UnityFontSync neither edits XUnity's configuration nor rewrites translated strings. Avoid `RemoveAllDiacritics` in translation postprocessing.

## Multiple-profile example

```ini
[Fonts]
Profiles = body, menu
CustomCharacters = …“”

[Font.body]
File = BodyFont.ttf

[Font.menu]
File = MenuFont.ttf
SamplingSize = 40

[Rules]
Order = body, menu
Exclude = Icons, Symbols

[Rule.body]
Profile = body
Match = Contains
Pattern = BodyText
Mode = Fallback

[Rule.menu]
Profile = menu
Match = Exact
Pattern = MenuText SDF
Mode = Synchronize
```

Names are illustrative, not built-in game mappings. Start with exact Fallback rules; inspect coverage and appearance before enabling Synchronize.

## Replacing a manual UnityExplorer script

Manual C# font changes affect the current process; they are not plugin configuration. Disable any saved/startup font script, close the game completely, and start with this plugin to generate its configuration. Recreate the intended font-to-asset mappings as profiles and rules; there are no existing plugin settings to migrate.

Create a separate profile and narrow matching rule for each font group that needs a different style. Avoid a catch-all rule that sends every other font to one replacement; icon, symbol, and non-Latin assets may need their original glyphs. Verify the font files exist and pass glyph preflight on the target machine.

Use Fallback when only missing-character coverage is needed. Use Synchronize when the whole matched font group should use the selected profile, for example when a font already has Vietnamese glyphs but accented and unaccented letters look inconsistent.

## Recovery

Invalid IDs, atlas sizes, unknown profile references, and empty matching patterns disable initialization. BepInEx may use defaults for malformed typed values; check logs and generated comments. No disk game assets are modified. Restarting without the plugin or manual font scripts returns to the game's original loaded assets. See the [troubleshooting guide](troubleshooting.md) for discovery and rendering issues.
