from pathlib import Path
import tempfile
import unittest
from xml.etree.ElementTree import ParseError
import zipfile

from package import package, release_notes


class PackageTests(unittest.TestCase):
    def test_notes_require_dated_nonempty_release(self):
        """Verify dated release notes are extracted and missing, invalid, or empty entries are rejected."""
        self.assertEqual("### Added\n- Example.\n", release_notes(
            "## [1.0.0] - 2026-10-15\n\n### Added\n- Example.\n\n## [0.9.0] - 2026-09-01\n", "1.0.0"))
        for text in ("## [Unreleased]\n- Example.", "## [1.0.0] - 2026-99-99\n- Example.",
                     "## [1.0.0] - 2026-10-15\n"):
            with self.assertRaises(ValueError):
                release_notes(text, "1.0.0")

    def test_oldest_release_notes_exclude_changelog_navigation(self):
        changelog = ("## [Unreleased]\n\n## [1.0.0] - 2026-10-15\n\n### Added\n- Example.\n\n"
                     "[Unreleased]: https://example.com/compare/v1.0.0...HEAD\n"
                     "[1.0.0]: https://example.com/releases/tag/v1.0.0\n")
        self.assertEqual("### Added\n- Example.\n", release_notes(changelog, "1.0.0"))

    def test_rejects_malformed_project_before_creating_output(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            (root / "src").mkdir()
            project = root / "src/UnityFontSync.csproj"
            project.write_text("<Project>", encoding="utf-8")
            output = root / "out"
            with self.assertRaises(ParseError):
                package(root, "v1.0.0", root / "unused.dll", output)
            self.assertFalse(output.exists())

    def test_exact_layout_version_and_reproducibility(self):
        """Verify archive contents, reproducibility, guide links, and rejection of invalid or mismatched tags."""
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            (root / "src").mkdir()
            (root / "docs").mkdir()
            (root / "src/UnityFontSync.csproj").write_text(
                "<Project><PropertyGroup><Version>1.0.0</Version>"
                "<BepInExPluginGuid>zeldrisho.UnityFontSync</BepInExPluginGuid>"
                "</PropertyGroup></Project>")
            (root / "CHANGELOG.md").write_text("## [1.0.0] - 2026-10-15\n### Added\n- Example.\n")
            guides = ("configuration", "troubleshooting", "development", "releasing")
            for name in ("LICENSE", *(f"docs/{guide}.md" for guide in guides)):
                (root / name).write_text("example")
            # Exercise the shipped README, including every user-facing guide link.
            readme = (Path(__file__).resolve().parents[1] / "README.md").read_text(encoding="utf-8")
            for guide in guides:
                self.assertIn(f"](docs/{guide}.md)", readme)
            (root / "README.md").write_text(readme, encoding="utf-8")
            (root / "private.ttf").write_text("must not ship")
            dll = root / "UnityFontSync.dll"
            dll.write_bytes(b"test fixture")
            first = package(root, "v1.0.0", dll, root / "out1")
            second = package(root, "v1.0.0", dll, root / "out2")
            self.assertEqual(first.name, "UnityFontSync-1.0.0.zip")
            self.assertEqual(first.read_bytes(), second.read_bytes())
            prefix = "plugins/zeldrisho.UnityFontSync/"
            with zipfile.ZipFile(first) as bundle:
                self.assertEqual(set(bundle.namelist()), {
                    prefix + name for name in ("UnityFontSync.dll", "README.md", "CHANGELOG.md", "LICENSE")
                })
                bundled_readme = bundle.read(prefix + "README.md").decode("utf-8")
                for guide in guides:
                    self.assertNotIn(f"docs/{guide}.md", bundled_readme)
                self.assertIn("Configuration reference (see the project repository)", bundled_readme)
                self.assertIn("Troubleshooting guide (see the project repository)", bundled_readme)
                self.assertIn("Development guide (see the project repository)", bundled_readme)
                self.assertIn("release guide (see the project repository)", bundled_readme)
            self.assertEqual({file.name for file in first.parent.iterdir()}, {first.name, "notes.md"})
            hosted = package(root, "v1.0.0", dll, root / "hosted", "https://github.com/example/project")
            with zipfile.ZipFile(hosted) as bundle:
                bundled_readme = bundle.read(prefix + "README.md").decode("utf-8")
                for guide in guides:
                    self.assertIn(
                        f"](https://github.com/example/project/blob/v1.0.0/docs/{guide}.md)",
                        bundled_readme)
                    self.assertNotIn(f"](docs/{guide}.md)", bundled_readme)
            for tag in ("v1.0.1", "v1.0.0-beta", "../../evil", "v01.0.0"):
                with self.assertRaises(ValueError):
                    package(root, tag, dll, root / "bad")


if __name__ == "__main__":
    unittest.main()
