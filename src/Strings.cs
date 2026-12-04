using System.Collections.Generic;

namespace WonderZones
{
    // Einfache Lokalisierung: Englisch (Standard) und Deutsch.
    internal static class Strings
    {
        public static string Lang = "en";

        private static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "tip_active", "active" }, { "tip_paused", "paused" },
            { "menu_layout", "Layout" }, { "menu_settings", "Settings…" },
            { "menu_pause", "Pause" }, { "menu_resume", "Resume" }, { "menu_exit", "Exit" },
            { "menu_custom", "Custom" },
            { "form_title", "WonderZones – Settings" },
            { "lbl_layouts", "Layouts:" }, { "btn_new", "New" }, { "btn_delete", "Delete" },
            { "lbl_name", "Name:" }, { "lbl_zones", "Zone widths in % (comma-separated, sum ≤ 100):" },
            { "lbl_opacity", "Overlay opacity (%):" }, { "lbl_color", "Color:" }, { "lbl_language", "Language:" },
            { "btn_save", "Save" }, { "btn_cancel", "Cancel" },
            { "err_title", "Invalid input" }, { "err_unique", "Layout names must be unique: {0}" },
            { "new_layout", "Layout {0}" },
            { "err_value", "Invalid value: {0}" }, { "err_range", "Value must be between 1 and 100: {0}" },
            { "err_none", "At least one zone is required." },
            { "err_sum", "The sum must not exceed 100 % (currently {0})." },
            { "err_cli", "Unknown layout or invalid percentages: {0}" },
            { "err_save", "Settings could not be saved:\n{0}" },
            { "help_title", "WonderZones – Command line" },
            { "help_text", "WonderZones.exe [layout | percentages]\n\nExamples:\n  WonderZones.exe Wide\n  WonderZones.exe 30-40-30\n\nIf WonderZones is already running, the layout is switched there.\nThe change applies until the next restart and is not saved." }
        };

        private static readonly Dictionary<string, string> De = new Dictionary<string, string>
        {
            { "tip_active", "aktiv" }, { "tip_paused", "pausiert" },
            { "menu_layout", "Layout" }, { "menu_settings", "Einstellungen…" },
            { "menu_pause", "Pausieren" }, { "menu_resume", "Fortsetzen" }, { "menu_exit", "Beenden" },
            { "menu_custom", "Benutzerdefiniert" },
            { "form_title", "WonderZones – Einstellungen" },
            { "lbl_layouts", "Layouts:" }, { "btn_new", "Neu" }, { "btn_delete", "Löschen" },
            { "lbl_name", "Name:" }, { "lbl_zones", "Zonen-Breiten in % (kommagetrennt, Summe ≤ 100):" },
            { "lbl_opacity", "Deckkraft Overlay (%):" }, { "lbl_color", "Farbe:" }, { "lbl_language", "Sprache:" },
            { "btn_save", "Speichern" }, { "btn_cancel", "Abbrechen" },
            { "err_title", "Ungültige Eingabe" }, { "err_unique", "Layout-Namen müssen eindeutig sein: {0}" },
            { "new_layout", "Layout {0}" },
            { "err_value", "Ungültiger Wert: {0}" }, { "err_range", "Wert muss zwischen 1 und 100 liegen: {0}" },
            { "err_none", "Mindestens eine Zone nötig." },
            { "err_sum", "Summe darf 100 % nicht überschreiten (aktuell {0})." },
            { "err_cli", "Unbekanntes Layout oder ungültige Prozentwerte: {0}" },
            { "err_save", "Einstellungen konnten nicht gespeichert werden:\n{0}" },
            { "help_title", "WonderZones – Kommandozeile" },
            { "help_text", "WonderZones.exe [Layout | Prozentwerte]\n\nBeispiele:\n  WonderZones.exe Wide\n  WonderZones.exe 30-40-30\n\nLäuft WonderZones bereits, wird das Layout dort umgestellt.\nDie Änderung gilt bis zum nächsten Neustart und wird nicht gespeichert." }
        };

        public static string T(string key, params object[] args)
        {
            Dictionary<string, string> d = (Lang == "de") ? De : En;
            string s;
            if (!d.TryGetValue(key, out s) && !En.TryGetValue(key, out s)) s = key;
            return args.Length > 0 ? string.Format(s, args) : s;
        }
    }
}
