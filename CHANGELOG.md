# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/), and this project follows [Semantic Versioning](https://semver.org/).

## 1.2.1 - 2026-12-09

### Changed
- Left-clicking the tray icon now shows the layout (preset) selection; right-click opens the full menu. Double-click no longer opens the settings.

## 1.2.0 - 2026-12-04

### Fixed
- The **Cancel** button and the Esc key now close the settings window.
- `NaN` is no longer accepted as a zone width (in the settings and on the command line).
- WonderZones no longer crashes when the settings file cannot be written (e.g. read-only folder or file locked by a sync client). A warning is shown instead, and the settings window stays open.
- The zone overlay no longer stays visible if a window is closed while it is being dragged.
- Cancelling a drag with Esc no longer snaps the window into a zone.
- Passing a layout to an already running instance from the command line no longer fails (pipe messages are now handled on the UI thread).

## 1.1.0 - 2026-12-04

### Added
- English and German user interface.
- Switch layouts from the command line (layout name or percentages, e.g. `30-40-30`), also for an already running instance.

## 1.0.0 - 2026-12-04

### Added
- First release: snap windows into configurable zones while dragging, with multiple layouts, overlay color and opacity settings.
- MIT license.
