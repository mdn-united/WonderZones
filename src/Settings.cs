using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WonderZones
{
    public class Settings
    {
        public static readonly string FilePath =
            Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "WonderZones.ini");

        public class Layout
        {
            public string Name;
            public List<double> Zones;
        }

        public List<Layout> Layouts = new List<Layout> { new Layout { Name = "Default", Zones = new List<double> { 25, 50, 25 } } };
        public string Active = "Default";
        public string Language = "en";
        // Nur für diese Sitzung (Kommandozeile), wird nicht gespeichert.
        public List<double> TempZones;

        public Layout ActiveLayout
        {
            get
            {
                foreach (Layout l in Layouts) if (l.Name == Active) return l;
                return Layouts[0];
            }
        }

        public List<double> Zones { get { return TempZones ?? ActiveLayout.Zones; } }
        public Color ZoneColor = Color.FromArgb(0, 120, 215);
        public int Opacity = 40; // Prozent

        public static List<double> ParseZones(string text)
        {
            List<double> list = new List<double>();
            foreach (string part in text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                double v;
                if (!double.TryParse(part.Trim().Replace("%", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                    throw new FormatException(Strings.T("err_value", part));
                if (double.IsNaN(v) || v <= 0 || v > 100) throw new FormatException(Strings.T("err_range", part));
                list.Add(v);
            }
            if (list.Count == 0) throw new FormatException(Strings.T("err_none"));
            double sum = 0;
            foreach (double d in list) sum += d;
            if (sum > 100.0001) throw new FormatException(Strings.T("err_sum", sum.ToString("0.#", CultureInfo.InvariantCulture)));
            return list;
        }

        public static string ZonesText(List<double> zones)
        {
            List<string> s = new List<string>();
            foreach (double d in zones) s.Add(d.ToString("0.##", CultureInfo.InvariantCulture));
            return string.Join(",", s.ToArray());
        }

        public static Settings Load()
        {
            Settings s = new Settings();
            if (!File.Exists(FilePath)) { s.Save(); return s; }
            List<Layout> loaded = new List<Layout>();
            foreach (string line in File.ReadAllLines(FilePath))
            {
                int i = line.IndexOf('=');
                if (i < 0) continue;
                string key = line.Substring(0, i).Trim().ToLowerInvariant();
                string val = line.Substring(i + 1).Trim();
                try
                {
                    if (key == "zones") loaded.Add(new Layout { Name = "Default", Zones = ParseZones(val) });
                    else if (key.StartsWith("layout."))
                        loaded.Add(new Layout { Name = line.Substring(7, i - 7).Trim(), Zones = ParseZones(val) });
                    else if (key == "active") s.Active = val;
                    else if (key == "language") s.Language = (val.ToLowerInvariant() == "de") ? "de" : "en";
                    else if (key == "color") s.ZoneColor = ColorTranslator.FromHtml(val);
                    else if (key == "opacity") s.Opacity = Math.Max(5, Math.Min(90, int.Parse(val)));
                }
                catch { /* fehlerhafte Zeile: Standardwert behalten */ }
            }
            if (loaded.Count > 0) s.Layouts = loaded;
            Strings.Lang = s.Language;
            return s;
        }

        // Wendet ein Kommandozeilen-Argument an: Layout-Name oder Prozentliste (z. B. 30-40-30).
        // Gibt eine Fehlermeldung zurück oder null bei Erfolg.
        public string ApplyArgument(string arg)
        {
            arg = (arg ?? "").Trim();
            foreach (Layout l in Layouts)
                if (string.Equals(l.Name, arg, StringComparison.OrdinalIgnoreCase))
                {
                    Active = l.Name;
                    TempZones = null;
                    return null;
                }
            try
            {
                TempZones = ParseZones(arg.Replace('-', ','));
                return null;
            }
            catch (FormatException)
            {
                return Strings.T("err_cli", arg);
            }
        }

        // Gibt eine Fehlermeldung zurück oder null bei Erfolg.
        public string Save()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("; WonderZones settings");
            sb.AppendLine("; Layout.<Name> = zone widths in percent of the screen width (sum <= 100, remaining space stays free, zones are centered)");
            sb.AppendLine("Language=" + Language);
            sb.AppendLine("Active=" + Active);
            foreach (Layout l in Layouts) sb.AppendLine("Layout." + l.Name + "=" + ZonesText(l.Zones));
            sb.AppendLine("Color=" + ColorTranslator.ToHtml(ZoneColor));
            sb.AppendLine("Opacity=" + Opacity);
            try
            {
                File.WriteAllText(FilePath, sb.ToString());
                return null;
            }
            catch (Exception ex)
            {
                if (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
                    return Strings.T("err_save", ex.Message);
                throw;
            }
        }

        // Zonenrechtecke für einen Arbeitsbereich: volle Höhe, zentriert.
        public List<Rectangle> GetZoneRects(Rectangle area)
        {
            double sum = 0;
            foreach (double d in Zones) sum += d;
            double offset = (area.Width - area.Width * sum / 100.0) / 2.0;
            List<Rectangle> rects = new List<Rectangle>();
            double x = area.Left + offset;
            foreach (double d in Zones)
            {
                double w = area.Width * d / 100.0;
                int left = (int)Math.Round(x);
                int right = (int)Math.Round(x + w);
                rects.Add(new Rectangle(left, area.Top, right - left, area.Height));
                x += w;
            }
            return rects;
        }
    }
}
