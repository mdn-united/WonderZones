# WonderZones

A tiny, portable window snapper for Windows. Drag a window by its title bar, the zones appear, release the mouse and the window snaps into the zone under the cursor – full height, with the width you configured.

- No installer, no admin rights: a single `.exe`
- Zone widths as a percentage list, e.g. `25,50,25` (sum up to 100, remaining space stays free, zones are centered)
- Multiple named layouts, switchable from the tray menu
- Hold **Shift** while dragging to move a window without snapping
- Works per monitor; configurable overlay color and opacity
- Settings live in `WonderZones.ini` next to the exe

## Build

Uses the C# compiler that ships with Windows (.NET Framework 4.x) – nothing to install:

```powershell
.\build.ps1
```

This produces `WonderZones.exe`. Run it; it lives in the system tray.

## Settings

Open **Settings…** from the tray icon, or edit `WonderZones.ini`:

```ini
Active=Standard
Layout.Standard=25,50,25
Layout.Two=50,50
Color=#0078D7
Opacity=40
```
