# Troubleshooting

Start with `BepInEx/LogOutput.log`. Enable `[General] Diagnostics = true` in the plugin config and restart if you need to see discovered TMP font names. Leave BepInEx logging enabled.

| Symptom | Check |
|---|---|
| Nothing changes | Check `Rules.Order`, exact asset names, `Enabled`, and the profile's `File`. Rules are empty by default. |
| Startup logs appear, but no later font discovery | See [BepInEx manager lifecycle](#bepinex-manager-lifecycle). |
| Profile disabled | Check warnings for missing files, unsupported TMP APIs, or missing `U+...` characters. Use a font that covers the reported characters, or try a larger atlas if it ran out of space. |
| Accents look wrong | Fallback cannot replace an existing incorrect glyph. Consider Synchronize with a narrow rule. |
| Mixed styles | Fallback preserves available original glyphs; Synchronize changes the whole matched font group. |
| Icons or original-language text disappear | Avoid broad Synchronize rules and verify coverage in the replacement and preserved fallbacks. |
| Combining marks fail | Add the marks to `CustomCharacters` and test the source font and TMP shaping in-game. |
| Translated text uses an unexpected font | Check for competing [XUnity.AutoTranslator font settings](configuration.md#with-xunityautotranslator). |

Matching outlines, shadows, spacing, and line breaks is not guaranteed. Verify visually after changing a rule or font.

## BepInEx manager lifecycle

If startup logs appear but font discovery stops before game assets load, the game may be removing or disabling BepInEx's manager object. Close the game and try this in `BepInEx/config/BepInEx.cfg`, not the UnityFontSync config:

```ini
[Chainloader]
HideManagerGameObject = true
```

Restart and check for font discovery and applied rules in the log. This setting hides BepInEx's manager object from scene discovery to help protect it from game cleanup. It affects all plugins on that manager and is not required in every game. Keep it enabled if it restores scanning.
