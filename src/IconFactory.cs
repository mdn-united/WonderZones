using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace WonderZones
{
    // Zeichnet das "Disco"-Icon (Zonen, Glitzer, Mauszeiger) in beliebiger Größe.
    internal static class IconFactory
    {
        public static Bitmap Render(int size)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.ScaleTransform(size / 160f, size / 160f);

                using (GraphicsPath bg = RoundRect(0, 0, 160, 160, 30))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(38, 33, 92)))
                    g.FillPath(b, bg);

                using (GraphicsPath left = RoundRect(14, 19, 56, 122, 9))
                using (GraphicsPath right = RoundRect(80, 19, 66, 122, 9))
                using (SolidBrush pink = new SolidBrush(Color.FromArgb(237, 147, 177)))
                using (SolidBrush teal = new SolidBrush(Color.FromArgb(93, 202, 165)))
                {
                    g.FillPath(pink, left);
                    g.FillPath(teal, right);
                }

                using (SolidBrush white = new SolidBrush(Color.White))
                using (SolidBrush gold = new SolidBrush(Color.FromArgb(250, 199, 117)))
                {
                    Sparkle(g, white, 42, 42, 14);
                    Sparkle(g, white, 122, 46, 10);
                    Sparkle(g, gold, 105, 119, 8);
                    Sparkle(g, gold, 30, 118, 7);
                    g.FillEllipse(white, 49.5f, 85.5f, 5, 5);
                    g.FillEllipse(white, 114, 80, 4, 4);
                    g.FillEllipse(gold, 90, 38, 4, 4);
                }

                PointF[] cursor = {
                    new PointF(62, 62), new PointF(62, 112), new PointF(74, 101), new PointF(83, 124),
                    new PointF(94, 119), new PointF(85, 97), new PointF(103, 97) };
                using (SolidBrush white = new SolidBrush(Color.White))
                using (Pen outline = new Pen(Color.FromArgb(38, 33, 92), 5f) { LineJoin = LineJoin.Round })
                {
                    g.DrawPolygon(outline, cursor);
                    g.FillPolygon(white, cursor);
                }
            }
            return bmp;
        }

        public static Icon CreateIcon(int size)
        {
            using (Bitmap bmp = Render(size))
            {
                IntPtr h = bmp.GetHicon();
                Icon tmp = Icon.FromHandle(h);
                Icon copy = (Icon)tmp.Clone();
                tmp.Dispose();
                DestroyIcon(h);
                return copy;
            }
        }

        // Schreibt eine .ico-Datei mit mehreren Größen (PNG-komprimiert).
        public static void WriteIco(string path)
        {
            int[] sizes = { 16, 24, 32, 48, 64, 256 };
            byte[][] pngs = new byte[sizes.Length][];
            for (int i = 0; i < sizes.Length; i++)
                using (Bitmap bmp = Render(sizes[i]))
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    pngs[i] = ms.ToArray();
                }

            using (BinaryWriter w = new BinaryWriter(File.Create(path)))
            {
                w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
                int offset = 6 + 16 * sizes.Length;
                for (int i = 0; i < sizes.Length; i++)
                {
                    w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                    w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                    w.Write((byte)0); w.Write((byte)0);
                    w.Write((short)1); w.Write((short)32);
                    w.Write(pngs[i].Length);
                    w.Write(offset);
                    offset += pngs[i].Length;
                }
                foreach (byte[] p in pngs) w.Write(p);
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr h);

        private static GraphicsPath RoundRect(float x, float y, float w, float h, float r)
        {
            GraphicsPath p = new GraphicsPath();
            float d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static void Sparkle(Graphics g, Brush b, float cx, float cy, float r)
        {
            float k = r * 0.28f;
            PointF[] pts = {
                new PointF(cx, cy - r), new PointF(cx + k, cy - k), new PointF(cx + r, cy), new PointF(cx + k, cy + k),
                new PointF(cx, cy + r), new PointF(cx - k, cy + k), new PointF(cx - r, cy), new PointF(cx - k, cy - k) };
            g.FillPolygon(b, pts);
        }
    }
}
