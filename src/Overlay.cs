using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WonderZones
{
    // Durchsichtiges, klick-durchlässiges Fenster, das die Zonen anzeigt.
    public class Overlay : Form
    {
        private List<Rectangle> zones = new List<Rectangle>();   // in Bildschirmkoordinaten
        private int highlight = -1;
        private Color zoneColor = Color.DodgerBlue;

        public Overlay()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.Magenta;
            TransparencyKey = Color.Magenta;
            DoubleBuffered = true;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // TOOLWINDOW | NOACTIVATE | TRANSPARENT (Klicks gehen durch) | LAYERED
                cp.ExStyle |= 0x80 | 0x08000000 | 0x20 | 0x80000;
                return cp;
            }
        }

        public void Configure(Rectangle area, List<Rectangle> screenZones, Color color, int opacityPercent)
        {
            Bounds = area;
            zones = screenZones;
            zoneColor = color;
            Opacity = opacityPercent / 100.0;
            Invalidate();
        }

        public void SetHighlight(int index)
        {
            if (index == highlight) return;
            highlight = index;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            for (int i = 0; i < zones.Count; i++)
            {
                Rectangle r = zones[i];
                r.Offset(-Left, -Top);
                r.Inflate(-4, -4);
                Color fill = (i == highlight) ? zoneColor : Color.FromArgb(Math.Max(0, zoneColor.R / 3 + 100), Math.Max(0, zoneColor.G / 3 + 100), Math.Max(0, zoneColor.B / 3 + 100));
                using (SolidBrush b = new SolidBrush(fill)) e.Graphics.FillRectangle(b, r);
                using (Pen p = new Pen(zoneColor, 3)) e.Graphics.DrawRectangle(p, r);
            }
        }
    }
}
