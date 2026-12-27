# Syscalculator 2.0 Beta 2

**English** · [Nederlands](README.nl.md)

Syscalculator is the C#/.NET successor to the original Syscalculator/NOD software. This repository includes the NOD engine, the WinForms app, Tiedragon graph libraries, the language package toolchain, Help and HTML tools, the updater, and the classic Syscalculator 1.8 line.

Beta is the tested prerelease channel between the Daily development channel and Production. This branch contains Beta 2 and the changes since Beta 1.

## Release of May 25, 2026

Beta 2 focuses on Graph3D and Help fixes, signed language packages, and the updater. The older Beta 1 release assets have been cleaned up.

- **Graph3D** improves camera and viewpoint values, grid and line toggles, the Z-axis line, and dragging and rotation.
- **Help and ToolEditor** add a verified-language slot in Help, language selection, and NOD and ToolEditor help.
- **Themes** improve dark and light mode in Help, previews, the editor, media views, and About dialogs.
- **Language packages** include nine signed `.lngpdk` files. Beta 2 uses `tiedragon-language-beta-2026`. Daily uses `tiedragon-language-dev-2026`.
- **Builds and installers** for Daily, Beta, and Production fail when package signing is missing.

The updater uses the [Tiedragon update manifest](https://tiedragon.nl/api/syscalculator-updates/syscalculator.json). The May 25 assets are available as a [GitHub prerelease](https://github.com/edwtie/Syscalculator/releases) and are intended for publication under `tiedragon.nl/downloads/syscalculator/...` for the updater.

Syscalculator's history goes back to Tiedos/Nodelistomzetter, Nodomzet, and Hong technology from 1997. Data conversion is the common thread. The [project history](docs/SYSCALCULATOR_HISTORY.md) includes an archived source and traces the relationship with MoneyCalculator, the classic Syscalculator 1.74 and 1.8, and Syscalculator 2.0.

## Features

- NOD 1.0 compatibility for existing converters, including `chg`, `trans`, and `math ans + - * /`.
- NOD 2.0 math with `ans`, `e`, `pi`, `ln`, `log`, `abs`, `sqrt`, `pow`, trigonometry, modulo, and numerical calculus.
- Basic equation and solver support with `given`, `equation`, `solve`, and `constraint`.
- NOD Data with `table`, `field`, `phoneformat`, `output`, `preview`, `backup`, and `lookup`.
- Graph2D and Graph3D through the Tiedragon graph libraries. The 3D geometry tools include X/Y/Z coordinates, 2D and 3D modes, grids, axes, labels, a point table, red points, vector arrows, camera controls, a navigator, zoom, rotation, and a compass.
- Language Package 1.0 with `.lngpdk` files, SHA-256 verification, quality checks, ToolEditor, and tools for Help HTML and media.
- Interface text, Help, NOD Help, and formula cards loaded from bundled language packages, with fallback to built-in files.
- A WinForms app for the Daily, Beta, and Production channels, plus build and test scripts for those channels and the classic 1.8 line.

## Development and release channels

| Line | Purpose |
| --- | --- |
| Syscalculator 1.8 | Classic VB6 version for NOD 1.0; the updated successor to 1.74 |
| Syscalculator 2.0 Daily | Active C#/.NET development |
| Syscalculator 2.0 Beta 2 | Tested prerelease with Graph3D geometry and Language Package 1.0 |

Syscalculator 1.8 only receives maintenance. New features go into Syscalculator 2.0.

Versions before 1.74 were programmed by hand in VB6. Versions 1.74 and 1.8 were updated partly with AI. Syscalculator 2.0 was written from scratch in C#/.NET, entirely with AI, based on the ideas, NOD language, and design choices of Edward Tie.

See the [classic 1.8 maintenance guide](docs/SYSCALCULATOR_1_74_MAINTENANCE.md) and the [release plan](docs/RELEASE_PLAN.md) for all channels, including Production.

## Repository layout

| Path | Purpose |
| --- | --- |
| `src/syscalculator` | Syscalculator 2.0 WinForms app |
| `src/Tiedragon.NodSystem.Core` | NOD parser, engine, math, equations, and data |
| `src/Tiedragon.Graph` | Shared graph primitives, formatting, arrows, and overlay styling |
| `src/Tiedragon.Graph.2D` | Graph2D API and WinForms rendering in `Tiedragon.Graph.G2D` |
| `src/Tiedragon.Graph.3D` | Graph3D API, projection, grid, camera, and compass in `Tiedragon.Graph.G3D` |
| `src/Tiedragon.Help` | Shared Help and HTML utilities |
| `src/Tiedragon.LanguagePackage` | Standalone compiler and validator for `.lngpdk` packages |
| `src/Tiedragon.ToolEditor` | Standalone editor for language packages, Help HTML, and media |
| `src/Tiedragon.ClipboardConvert` | Clipboard and data conversion utilities |
| `src/Syscalculator.Updater` | Updater helper |
| `src/NodSystem.Demo` | Console demo |
| `src/NodSystem.Tests` | Console test runner without an external NuGet test framework |
| `src/Syscalculator.UI.Uwp` | Experimental UWP placeholder |

The [architecture index](docs/ARCHITECTURE_INDEX.md) links to the main design documents. See also the [technical details](docs/TECHNICAL_DETAILS.md), [graph architecture diagram](docs/TIEDRAGON_GRAPH_ARCHITECTURE.svg), [language package design](docs/LANGUAGE_PACKAGE_DESIGN.md), [LNGPDK package model](docs/LNGPDK_PACKAGE_MODEL.md), and [language package tool](docs/LANGUAGE_PACKAGE_TOOL.md).

## Graph2D and Graph3D

Graph Preview is the 2D graph workflow. Graph3D reuses its controls where applicable, including range, step size, lines, grids, tables, points, and the enlarged preview.

| Namespace | Purpose |
| --- | --- |
| `Tiedragon.Graph` | Shared graph primitives |
| `Tiedragon.Graph.G2D` | Graph2D public API and renderer |
| `Tiedragon.Graph.G3D` | Graph3D public API, projection, camera, grid, and compass |

Graph3D is available in Daily as a foundation for 3D geometry. Surface plots such as `z = f(x,y)` are tracked in [issue #8](https://github.com/edwtie/Syscalculator/issues/8).

## Language Package 1.0

| Format | Purpose |
| --- | --- |
| `.lng` | Plain-text `key=value` translations for menus, buttons, and short interface text. Useful for quick edits and legacy compatibility. |
| `.objpdk` | Editable source package for ToolEditor, generators, and AI agents. Holds templates, HTML sources, media, and drafts. |
| `.lngpdk` | Compiled distribution package with `language/<code>.lng`, Help, NOD Help, formula cards, allowed media, a manifest, SHA-256 checks, and optional signing. |

Compiled packages require a build step and must pass validation. Grouping Help and media into the package keeps these files together. Daily ships the compiled packages under `LanguagePackages`. ToolEditor can edit translations, Help, NOD Help, formula cards, and media.

The toolchain checks encoding, allowed package files, internal links, and whether images exist and can be previewed. It rejects draft text in release Help, verifies SHA-256 checksums for the package and payload, and allows only `basis.js`, `main-help.js`, `nod.js`, `nod-popup.js`, and `formula.js`.

The nine generated packages in `web/packages/languages` are `deu`, `eng`, `fra`, `ind`, `ita`, `ned`, `por`, `spa`, and `zho`.

`language.cfg` can select both the legacy language file and the compiled package.

~~~ini
language=ned.lng
languagePackage=ned
~~~

If a package is missing or fails validation, Syscalculator falls back to the standalone `.lng` file and built-in Help files.

## Build, run, and test

Build the WinForms app, language package compiler, and ToolEditor.

~~~bash
dotnet build src/syscalculator/Syscalculator.UI.WinForms.csproj
dotnet build src/Tiedragon.LanguagePackage/Tiedragon.LanguagePackage.csproj
dotnet build src/Tiedragon.ToolEditor/Tiedragon.ToolEditor.csproj
~~~

On Windows, run Syscalculator, the console demo, or the test runner.

~~~bash
dotnet run --project src/syscalculator
dotnet run --project src/NodSystem.Demo
dotnet run --project src/NodSystem.Tests
~~~

The expected test output is `All tests passed.`

## Generate and validate packages

Use PowerShell 7 or later. The scripts reject Windows PowerShell 5.1 to avoid encoding errors in `.lng`, HTML, and JSON files.

~~~powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File tools/Generate-LanguagePackages.ps1
~~~

Validate a generated package.

~~~bash
dotnet run --project src/Tiedragon.LanguagePackage -- validate web/packages/languages/Syscalculator.Language.ned.lngpdk
~~~

The [public package index](web/packages/languages/language-packages.json) lists the available packages.

## Installers

Syscalculator 2.0 uses Inno Setup 6 through `installer/Syscalculator.iss`. The PowerShell 7 build regenerates the language packages, puts them under `LanguagePackages`, and writes `languagePackage=...` to `language.cfg`.

~~~bat
BUILD_INSTALLER.bat daily
BUILD_INSTALLER.bat beta
BUILD_INSTALLER.bat production
~~~

Output is written to `artifacts\installer`. In VS Code, use **Terminal > Run Task** and select `build installer daily`, `build installer beta`, or `build installer production`.

The legacy VB6 line has a separate installer script under `installer/Syscalculator174.iss`.

~~~bat
BUILD_SYSCALCULATOR174_INSTALLER.bat -Channel rc2
~~~

Output is written to `artifacts\legacy\installer`. See the [Inno Setup installer guide](docs/INNO_SETUP_INSTALLER.md) for details.

## NOD examples

~~~nod
math sin(ans)
math sind(ans)
math log(ans,2)
math mod(ans,2)
math ans % 2
diff ans^2
integral 0,1 ans^2
limit 0 sin(ans)/ans
~~~

Calculation Trace can record intermediate steps and use them for reverse calculations.

~~~csharp
NodEngine.ConvertForwardWithTrace(...)
NodEngine.ConvertReverseFromTrace(...)
~~~

Complex formulas still require explicit `reverse` rules when automatic reversal cannot safely recover the input.

## Dependencies and changelog

NuGet package versions are centralized in `Directory.Packages.props`. The WinForms app uses `Microsoft.Web.WebView2` for HTML, Help, and formula previews. Most dependencies are internal project references.

See the [changelog](CHANGELOG.md) for the transition from Syscalculator 1.72 to the 2.0 line.
