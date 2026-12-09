<div align="center">

<img src="assets/icon.png" alt="WonderZones icon" width="128" height="128">

# WonderZones

**Portable window snapping for Windows. No installer. No admin rights.**

[![Release](https://img.shields.io/github/v/release/mdn-united/WonderZones?style=flat-square&color=5DCAA5)](https://github.com/mdn-united/WonderZones/releases/latest)
[![License: MIT](https://img.shields.io/badge/license-MIT-green?style=flat-square)](LICENSE)
![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D7?style=flat-square)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4?style=flat-square)

[Download](https://github.com/mdn-united/WonderZones/releases/latest) · [Usage](#usage) · [Configuration](#configuration) · [Build](#build-from-source)

</div>

---

## Overview

WonderZones lets you arrange windows quickly and consistently. Drag a window by its title bar, and your zones appear on the screen. Release the mouse button and the window snaps into the zone under the cursor, using the full height of the work area.

It is a single `.exe` that runs from any folder, including a USB stick or a network share, and needs neither installation nor administrator privileges.

## Features

| | |
|---|---|
| **Drag & snap** | Zones appear while you drag a window; release to snap it into place. |
| **Full-height zones** | Every zone uses the full height of the monitor's work area. |
| **Custom widths** | Define any number of zones as a percentage list, e.g. `25,50,25`. |
| **Multiple layouts** | Keep several named layouts and switch between them from the tray menu. |
| **Shift to skip** | Hold <kbd>Shift</kbd> while dragging to move a window without snapping. |
| **Multi-monitor** | Zones are shown on the monitor under the cursor. |
| **Command line** | Switch layouts from a shortcut or script: `WonderZones.exe 30-40-30`. |
| **English & German** | English by default, German selectable in the settings. |
| **Portable** | One executable, one `.ini` file next to it. Nothing is written elsewhere. |

## Getting started

1. Download `WonderZones.exe` from the [latest release](https://github.com/mdn-united/WonderZones/releases/latest).
2. Put it in any folder and run it. A tray icon appears.
3. Drag a window by its title bar and release it over a zone.

> Windows SmartScreen may warn about an unsigned executable. If you prefer, [build it yourself](#build-from-source) from source.

## Usage

| Action | Result |
|---|---|
| Drag a window by its title bar | Zones appear, the one under the cursor is highlighted |
| Release over a zone | The window snaps into that zone |
| Release outside all zones | The window stays where you dropped it |
| Hold <kbd>Shift</kbd> while dragging | Zones are hidden, no snapping |
| Left-click the tray icon | Choose the active layout (preset) |
| Right-click the tray icon → **Layout** | Switch the active layout |
| Right-click the tray icon → **Settings…** | Edit layouts, overlay color, opacity and language |
| Right-click the tray icon → **Pause** | Temporarily disable snapping |

### Command line

```powershell
WonderZones.exe Wide        # activate a saved layout by name
WonderZones.exe 30-40-30    # use zone widths directly (percent)
```

If WonderZones is already running, the layout is switched there and the call exits. Otherwise the app starts with that layout. Command-line layouts apply until the next restart and are not saved. A layout name takes precedence over a percentage list.

## Configuration

Settings are stored in `WonderZones.ini` next to the executable. It is created on first start and can be edited via the tray menu or by hand.

```ini
Language=en
Active=Default
Layout.Default=25,50,25
Layout.Wide=15,70,15
Layout.Split=50,50
Color=#0078D7
Opacity=40
```

| Key | Description |
|---|---|
| `Language` | `en` (default) or `de` |
| `Active` | Name of the layout currently in use |
| `Layout.<Name>` | Zone widths in percent, comma-separated. The sum must not exceed 100. Unused space stays free and the zones are centered. |
| `Color` | Overlay color as an HTML color code |
| `Opacity` | Overlay opacity in percent (5–90) |

## Build from source

WonderZones is written in C# and builds with the compiler that ships with Windows. No SDK or additional tools are required.

```powershell
git clone https://github.com/mdn-united/WonderZones.git
cd WonderZones
.\build.ps1
```

The script produces `WonderZones.exe` in the project folder.

## Requirements

- Windows 10 or Windows 11
- .NET Framework 4.x (included with Windows)

## Versioning

This project follows [Semantic Versioning](https://semver.org/). See [CHANGELOG.md](CHANGELOG.md) for the changelog.

## License

Released under the [MIT License](LICENSE). Copyright (c) 2026 M.D.Neumeister.
